using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.CombatRoutine.Module.Opener;
using AEAssist.CombatRoutine.Trigger;
using AEAssist.CombatRoutine.View.JobView;
using AEAssist.CombatRoutine.View.JobView.HotkeyResolver;
using AEAssist.Define;
using AEAssist.Extension;
using AEAssist.Helper;
using AEAssist.JobApi;
using AEAssist.MemoryApi;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Game.ClientState.Objects.Types;
using ImGuiNET;
using System;
using System.Collections.Generic;
using PatchouliTC.Common;
using QX.召唤师.技能逻辑;
using QX.召唤师.触发器;
using QX.召唤师.设置;
using QX.召唤师.起手;


namespace QX.召唤师;

/// <summary>
/// 召唤师职业战斗逻辑入口类
/// 实现IRotationEntry接口定义战斗流程，IDisposable接口处理资源释放
/// </summary>
public class 召唤师入口 : IRotationEntry, IDisposable
{
    /// <summary>
    /// 技能槽位解析器列表
    /// 用于管理不同类型技能的解析优先级和执行逻辑
    /// SlotMode: 1表示GCD(公共冷却时间)技能，2表示能力技
    /// </summary>
    private List<SlotResolverData> 技能槽解析器列表 = new List<SlotResolverData>()
    {
        new SlotResolverData((ISlotResolver) new 召唤师GCD_复生(), SlotMode.Gcd),    // 复生技能解析器(GCD类型)
        new SlotResolverData((ISlotResolver) new 召唤师GCD_以太蓄能(), SlotMode.Gcd),// 以太蓄能技能解析器GCD类型)
        new SlotResolverData((ISlotResolver) new 召唤师GCD技能_释放逻辑(), SlotMode.Gcd),     // 基础GCD技能解析器
        new SlotResolverData((ISlotResolver) new 召唤师能力技_释放逻辑(), SlotMode.OffGcd),   // 基础能力技解析器
        
    };
    
    /// <summary>
    /// 作者名称
    /// </summary>
    public string AuthorName { get; set; } = "QX";
    
    /// <summary>
    /// 构建召唤师的战斗旋转逻辑
    /// </summary>
    /// <param name="配置文件夹路径">配置文件存放路径</param>
    /// <returns>构建完成的战斗旋转对象</returns>
    public Rotation Build(string 配置文件夹路径)
    {
        // 初始化召唤师配置
        召唤师设置.初始化(配置文件夹路径);
        // 构建功能开关界面
        this.构建功能开关窗口();

        // 创建战斗循环对象并配置基本属性
        Rotation 战斗循环 = new Rotation(this.技能槽解析器列表)
        {
            TargetJob = Jobs.Summoner,       // 目标职业为召唤师
            AcrType = AcrType.Normal,        // 常规战斗类型
            MinLevel = 1,                    // 支持的最低等级
            MaxLevel = 100,                  // 支持的最高等级
            Description = "日随"
        };

        // 添加战斗暂停检查（如特殊状态下停止输出）
        战斗循环.AddCanPauseACRCheck(new Func<int>(辅助类.检查是否需要停手));
        // 绑定起手序列获取方法
        战斗循环.AddOpener(new Func<uint, IOpener>(this.获取起手序列));
        // 设置循环事件处理器
        战斗循环.SetRotationEventHandler((IRotationEventHandler) new 召唤师循环事件处理器());
        // 添加触发动作（状态变化时的响应逻辑）
        战斗循环.AddTriggerAction(new ITriggerAction[5]
        {
            (ITriggerAction) new QT开关显示_设置(),
            (ITriggerAction) new 三神技能触发动作_数量(),
            (ITriggerAction) new 召唤时间轴设置_新QT(),
            (ITriggerAction) new QT开关触发界面_设置(),
            (ITriggerAction) new QT三神开关_设置()
        });
        // 添加触发条件（如召唤兽在场时间检测）
        战斗循环.AddTriggerCondition(new ITriggerCond[1]
        {
            (ITriggerCond) new 召唤兽剩余时间触发_设置()
        });
        
        return 战斗循环;
    }

    
    /// <summary>
    /// 根据玩家等级和配置获取对应的起手序列
    /// </summary>
    /// <param name="玩家等级">当前玩家等级</param>
    /// <returns>匹配的起手序列对象，无匹配时返回null</returns>
    private IOpener? 获取起手序列(uint 玩家等级)
    {
        // 100级玩家的起手序列
        if (玩家等级 == 100U && 召唤师设置.单例实例.起手技能组合 == "0G")
            return (IOpener) new 召唤师_100级起手();
        if (玩家等级 == 100U && 召唤师设置.单例实例.起手技能组合 == "2G")
            return (IOpener) new 召唤师_100级2G起手();

        // 80级玩家的起手序列
        if (玩家等级 == 80U && 召唤师设置.单例实例.起手技能组合 == "0G")
            return (IOpener) new 召唤师_80级起手();
        if (玩家等级 == 80U && 召唤师设置.单例实例.起手技能组合 == "2G")
            return (IOpener) new 召唤师_80级2G起手();

        // 无匹配的起手序列
        return null;
    }
    
    /// <summary>
    /// 全局功能开关窗口
    /// QT是Quick Toggle的缩写，代表快速切换的功能开关
    /// </summary>
    public static JobViewWindow 功能开关窗口 { get; private set; }
    
    /// <summary>
    /// 获取战斗循环逻辑对应的UI界面
    /// </summary>
    /// <returns>循环逻辑的UI对象</returns>
    public IRotationUI GetRotationUI() => (IRotationUI) 召唤师入口.功能开关窗口;
    
    /// <summary>
    /// 构建功能开关界面，初始化所有开关和标签页
    /// </summary>
    public void 构建功能开关窗口()
    {
        // 初始化功能开关窗口，绑定配置保存方法
        召唤师入口.功能开关窗口 = new JobViewWindow(
            召唤师设置.单例实例.作业视图配置, 
            new Action(召唤师设置.单例实例.保存配置), 
            "QX"
        );
        
        // 设置UI更新回调方法
        召唤师入口.功能开关窗口.SetUpdateAction(new Action(this.界面更新回调));
        
        // 添加界面标签页
        召唤师入口.功能开关窗口.AddTab("通用", new Action<JobViewWindow>(this.绘制通用标签页));
        召唤师入口.功能开关窗口.AddTab("qt开关信息", new Action<JobViewWindow>(this.绘制开关信息标签页));

        // 添加功能开关按钮（QT）
        召唤师入口.功能开关窗口.AddQt("爆发", true, "控制龙神，日神和凤凰的召唤时机");
        召唤师入口.功能开关窗口.AddQt("AOE", true, "启用AOE技能模式");
        召唤师入口.功能开关窗口.AddQt("火神冲", true, "启用火神冲技能；若仅希望在BOSS圈内使用，关闭此开关并开启智能火神冲");
        召唤师入口.功能开关窗口.AddQt("土火风", true, new Action<bool>(召唤师辅助类.互斥土火风));
        召唤师入口.功能开关窗口.AddQt("火土风", false, new Action<bool>(召唤师辅助类.互斥火土风));
        召唤师入口.功能开关窗口.AddQt("土风火", false, new Action<bool>(召唤师辅助类.互斥土风火));
        召唤师入口.功能开关窗口.AddQt("先读条", false, new Action<bool>(召唤师辅助类.互斥先读条));
        召唤师入口.功能开关窗口.AddQt("读冲读", true, new Action<bool>(召唤师辅助类.互斥读冲读));
        召唤师入口.功能开关窗口.AddQt("冲读读", false, new Action<bool>(召唤师辅助类.互斥冲读读));
        召唤师入口.功能开关窗口.AddQt("火神即刻", false, "火神状态下使用即刻咏唱");
        召唤师入口.功能开关窗口.AddQt("风神即刻", true, "风神状态下使用即刻咏唱");
        召唤师入口.功能开关窗口.AddQt("智能即刻", true, "自动判断何时使用即刻咏唱");
        召唤师入口.功能开关窗口.AddQt("复活即刻", 召唤师设置.单例实例.复活即刻模式, "复活技能使用即刻咏唱");
        召唤师入口.功能开关窗口.AddQt("起手序列", false, "启用预设的起手技能序列");
        召唤师入口.功能开关窗口.AddQt("两G起手", false, "使用两GCD的起手方式");
        召唤师入口.功能开关窗口.AddQt("三神毁绝", false, "允许在三神状态下释放毁绝技能");
        召唤师入口.功能开关窗口.AddQt("灼热之光", true, "启用灼热之光技能");
        召唤师入口.功能开关窗口.AddQt("拉人", false, "启用拉人技能（复活队友）");
        召唤师入口.功能开关窗口.AddQt("能量抽取", true, "启用能量抽取技能");
        召唤师入口.功能开关窗口.AddQt("痛苦核爆", true, "启用痛苦核爆技能");
        召唤师入口.功能开关窗口.AddQt("宝石耀", true, "启用宝石耀技能");
        召唤师入口.功能开关窗口.AddQt("死星核爆", true, "启用死星核爆技能");
        召唤师入口.功能开关窗口.AddQt("龙神迸发", true, "启用龙神迸发技能");
        召唤师入口.功能开关窗口.AddQt("灼热龙鸟", true, "将灼热之光与龙神/不死鸟绑定使用");
        召唤师入口.功能开关窗口.AddQt("保持宝石兽", true, "保持宝石兽始终在场");
        召唤师入口.功能开关窗口.AddQt("能量吸收", true, "启用能量吸收技能");
        召唤师入口.功能开关窗口.AddQt("溃烂爆发", true, "启用溃烂爆发技能");
        召唤师入口.功能开关窗口.AddQt("三神召唤", true, "关闭后不召唤三神，改为使用毁荡技能");
        召唤师入口.功能开关窗口.AddQt("爆发药", true, "自动使用爆发药");
        召唤师入口.功能开关窗口.AddQt("野外拉人", false, "允许在野外使用拉人技能");
        召唤师入口.功能开关窗口.AddQt("移动输出", true, "移动中允许输出；关闭后移动时停止所有输出");
        召唤师入口.功能开关窗口.AddQt("自动昏乱", 召唤师设置.单例实例.自动昏乱技能, "自动使用昏乱技能");
        召唤师入口.功能开关窗口.AddQt("智能火神冲", true, "移动时仅在BOSS目标圈内使用火神冲");
        召唤师入口.功能开关窗口.AddQt("小停一下", false, "暂时停止输出");
        召唤师入口.功能开关窗口.AddQt("自动停手", true, "轴控建议关闭；日随适用：变身青蛙、带热病/加速炸弹时自动停手");

        // 添加快捷键解析器
        召唤师入口.功能开关窗口.AddHotkey("LB", (IHotkeyResolver) new HotKeyResolver_法系LB());
        召唤师入口.功能开关窗口.AddHotkey("爆发药", (IHotkeyResolver) new HotKeyResolver_Potion());
        召唤师入口.功能开关窗口.AddHotkey("沉稳咏唱", (IHotkeyResolver) new HotKeyResolver_NormalSpell(7559U, (SpellTargetType) 1, false));
        召唤师入口.功能开关窗口.AddHotkey("昏乱", (IHotkeyResolver) new HotKeyResolver_NormalSpell(7560U, (SpellTargetType) 0, false));
        召唤师入口.功能开关窗口.AddHotkey("疾跑", (IHotkeyResolver) new HotKeyResolver_疾跑());
        召唤师入口.功能开关窗口.AddHotkey("复活", (IHotkeyResolver) new HotKeyResolver_NormalSpell(173, (SpellTargetType) 0, false));

        // 初始化隐藏的开关列表（首次启动时）
        if (召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Count != 0)
            return;

        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Clear();
        // 添加默认隐藏的开关
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("土火风");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("火土风");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("土风火");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("风土火");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("先读条");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("读冲读");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("冲读读");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("火神即刻");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("风神即刻");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("起手序列");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("三神毁绝");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("灼热之光");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("能量抽取");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("痛苦核爆");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("两G起手");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("拉人");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("宝石耀");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("死星核爆");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("龙神迸发");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("灼热龙鸟");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("三神召唤");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("火风土");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("风火土");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("爆发药");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("溃烂爆发");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("能量吸收");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("移动输出");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("小停一下");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("自动停手");
        
        // 保存配置
        召唤师设置.单例实例.保存配置();
    }
    
    /// <summary>
    /// 绘制设置界面的回调方法
    /// </summary>
    public void OnDrawSetting() => 召唤师设置用户界面.单例实例.绘制界面();
    
    /// <summary>
    /// UI界面更新回调方法
    /// 目前为空实现，可根据需要添加实时更新逻辑
    /// </summary>
    public void 界面更新回调()
    {
    }
    
    /// <summary>
    /// 绘制通用标签页内容
    /// </summary>
    /// <param name="功能窗口对象">功能开关窗口对象</param>
    public void 绘制通用标签页(JobViewWindow 功能窗口对象)
    {
        // 获取当前目标信息
        ObjectKind? 目标类型 = ((IGameObject) GameObjectExtension.GetCurrTarget((IBattleChara) Core.Me))?.ObjectKind;
        bool? 目标是否死亡 = ((IGameObject) GameObjectExtension.GetCurrTarget((IBattleChara) Core.Me))?.IsDead;
        bool 目标是否可见或在技能范围内 = 辅助类.检查目标是否在技能范围内(召唤师技能.毁灭);
        
        // 显示目标状态信息
        ImGui.Text($"当前目标:{目标类型.ToString()},是否死亡：{目标是否死亡.ToString()},是否可见：{目标是否可见或在技能范围内.ToString()}");
        
        // 诊断模式开关
        ImGui.Checkbox("诊断模式", ref 召唤师设置.单例实例.测试模式);
        ImGui.SameLine();
        
        // 蓝量与醒梦阈值显示
        float 醒梦阈值百分比 = (float) 召唤师设置.单例实例.醒梦技能蓝量阈值 / 100f;
        ImGui.Text($"当前蓝量:{GameObjectExtension.CurrentMpPercent((ICharacter) Core.Me).ToString()}，醒梦阈值:{醒梦阈值百分比.ToString()}");
        
        // 醒梦蓝量设置
        ImGui.Text("醒梦设置:");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(160f);
        float 当前醒梦蓝量设置 = (float) 召唤师设置.单例实例.醒梦技能蓝量阈值;
        ImGui.SliderInt("蓝量百分比", ref 召唤师设置.单例实例.醒梦技能蓝量阈值, 20, 90, "%.0f");
        if ((double) 召唤师设置.单例实例.醒梦技能蓝量阈值 != (double) 当前醒梦蓝量设置)
            召唤师设置.单例实例.保存配置();
        
        // QT排布方案切换
        ImGui.Text("QT排布方案:");
        ImGui.SameLine();
        if (ImGui.Button("精简模式"))
            召唤师辅助类.精简模式();
        ImGui.SameLine();
        if (ImGui.Button("展开模式"))
            召唤师辅助类.展开模式();
        
        // 苏生目标选择
        ImGui.Text("苏生目标:");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(160f);
        if (ImGui.BeginCombo("###苏生目标：", 召唤师设置.单例实例.苏生目标设置))
        {
            if (ImGui.Selectable("默认"))
            {
                召唤师设置.单例实例.苏生目标设置 = "默认";
                召唤师设置.单例实例.保存配置();
            }
            for (int 索引 = 1; 索引 <= 8; ++索引)
            {
                if (ImGui.Selectable("PM" + 索引.ToString()))
                {
                    召唤师设置.单例实例.苏生目标设置 = "PM" + 索引.ToString();
                    召唤师设置.单例实例.保存配置();
                }
            }
            ImGui.EndCombo();
        }
        
        // 起手设置选择
        ImGui.Text("起手设置:");
        ImGui.SameLine();
        ImGui.SetNextItemWidth(160f);
        if (ImGui.BeginCombo("###起手设置：", 召唤师设置.单例实例.起手技能组合))
        {
            if (ImGui.Selectable("0G"))
            {
                召唤师设置.单例实例.起手技能组合 = "0G";
                召唤师设置.单例实例.保存配置();
            }
            if (ImGui.Selectable("2G"))
            {
                召唤师设置.单例实例.起手技能组合 = "2G";
                召唤师设置.单例实例.保存配置();
            }
            ImGui.EndCombo();
        }
        
        // 调试信息折叠面板
        if (ImGui.CollapsingHeader("DEBUG"))
        {
            // 目标距离信息
            IBattleChara 当前目标1 = GameObjectExtension.GetCurrTarget((IBattleChara) Core.Me);
            float? 距离值 = 当前目标1 != null ? new float?(GameObjectExtension.Distance((IGameObject) 当前目标1, (IGameObject) Core.Me, (DistanceMode) 7)) : new float?();
            float 自身碰撞半径 = ((IGameObject) Core.Me).HitboxRadius;
            距离值 = 距离值.HasValue ? new float?(距离值.GetValueOrDefault() + 自身碰撞半径) : new float?();
            ImGui.Text("与目标的距离：" + 距离值.ToString());
            
            // 到目标圈的距离
            IBattleChara 当前目标2 = GameObjectExtension.GetCurrTarget((IBattleChara) Core.Me);
            距离值 = 当前目标2 != null ? new float?(GameObjectExtension.DistanceToPlayer((IGameObject) 当前目标2)) : new float?();
            距离值 = 距离值.HasValue ? new float?(距离值.GetValueOrDefault() - 自身碰撞半径) : new float?();
            ImGui.Text("到目标圈的距离：" + 距离值.ToString());
            
            // 召唤兽与技能状态信息
            ImGui.Text($"召唤兽在场时间：{Core.Resolve<JobApi_Summoner>().SummonTimerRemaining}");
            ImGui.Text($"技能数量：火：{召唤师设置.单例实例.火神技能使用次数}，土：{召唤师设置.单例实例.土神技能使用次数}，风：{召唤师设置.单例实例.风神技能使用次数}");
            ImGui.Text($"数量检测：火：{召唤师辅助类.次数检测()}，土：{召唤师辅助类.次数检测()}，风：{召唤师辅助类.次数检测()}");
            ImGui.Text($"属性以太层数：{Core.Resolve<JobApi_Summoner>().Attunement},各种预备：{召唤师辅助类.各种预备()},星极超流：{SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(25822U))}");
            ImGui.Text($"四神状态：龙神：{召唤师辅助类.龙神状态}，凤凰：{召唤师辅助类.凤凰状态}，火神：{召唤师辅助类.火神状态}，风神：{召唤师辅助类.风神状态}，土神：{召唤师辅助类.土神状态},日神：{召唤师辅助类.日神状态}");
            ImGui.Text($"四神就绪：龙神：{召唤师辅助类.烈日龙神就绪}，凤凰：{召唤师辅助类.凤凰就绪}，火神：{召唤师辅助类.火神就绪}，风神：{召唤师辅助类.风神就绪}，土神：{召唤师辅助类.土神就绪},日神：{召唤师辅助类.烈日龙神就绪}");
        }
        
        // 更新日志折叠面板
        if (!ImGui.CollapsingHeader("更新日志"))
            return;
        
        ImGui.Text($"龙神召唤剩余时间:{SpellHelper.GetSpell(7427U).Cooldown.TotalMilliseconds.ToString()}id:{Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(7427U).Id).ToString()}");
        ImGui.Text("2025.5.10, 创建ACR");
        ImGui.Text("2025.6.16，偷窥隔壁老王媳妇");
        ImGui.Text("2025.7.9，优化代码");
        ImGui.Text("2025.8.10，添加中文注释");
    }
    
    
    
    /// <summary>
    /// 显示QT开关信息及状态
    /// </summary>
    /// <param name="功能窗口对象">功能开关窗口对象</param>
    public void 绘制开关信息标签页(JobViewWindow 功能窗口对象)
    {
        // 添加最外层空引用保护（重置时窗口对象可能为null）
        if (功能窗口对象 == null)
        {
            ImGui.TextColored(ImGui.ColorConvertU32ToFloat4(0xFFFF6B6B), "错误：功能窗口对象未初始化");
            return;
        }
    
        ImGui.Text("QT信息");
        ImGui.Separator();
        
        // 显示QT开关及状态
        ImGui.Text("QT开关列表及状态:");
        
        // 缓存开关列表，避免多次调用引发的状态不一致（重置时可能正在更新列表）
        string[] 开关列表 = 功能窗口对象.GetQtArray();
        // 处理列表为null的情况（重置过程中可能临时为null）
        if (开关列表 == null)
        {
            ImGui.TextColored(ImGui.ColorConvertU32ToFloat4(0xFFFFDD57), "开关列表加载中...");
        }
        else
        {
            foreach (string 开关名称 in 开关列表)
            {
                // 跳过空名称，避免无效处理
                if (string.IsNullOrEmpty(开关名称)) continue;
    
                // 核心修复3：获取状态前检查开关名称有效性（重置可能导致临时无效名称）
                bool 开关是否启用;
                try
                {
                    开关是否启用 = 功能窗口对象.GetQt(开关名称);
                }
                catch
                {
                    // 重置过程中状态可能临时不可用，显示过渡状态
                    ImGui.Text($"Qt按钮: {开关名称} (状态更新中)");
                    continue;
                }
    
                // 先显示开关名称
                ImGui.Text($"Qt按钮: {开关名称}");
                
                // 在同一行显示状态，并用颜色区分
                ImGui.SameLine();
                
                // 修复样式栈不平衡（原代码缺少Push却有Pop，导致崩溃）
                uint 状态颜色 = 开关是否启用 ? 0xFF00FF00 : 0xFF4444FF;
                ImGuiNative.igPushStyleColor_U32((int)ImGuiCol.Text, 状态颜色);
                ImGui.Text(开关是否启用 ? "已启用" : "已禁用");
                ImGuiNative.igPopStyleColor(1); // 确保Push和Pop配对
            }
        }
        
        ImGui.Spacing();
        ImGui.Separator();
        
        // 显示快捷键信息（同样处理空列表问题）
        string[] 快捷键列表 = 功能窗口对象.GetHotkeyArray();
        if (快捷键列表 != null)
        {
            foreach (string 快捷键名称 in 快捷键列表)
            {
                if (!string.IsNullOrEmpty(快捷键名称))
                    ImGui.Text($"Hotkey按钮: {快捷键名称}");
            }
        }
        else
        {
            ImGui.TextColored(ImGui.ColorConvertU32ToFloat4(0xFFFFDD57), "快捷键列表加载中...");
        }
        
        // 状态统计信息
        ImGui.Spacing();
        ImGui.Separator();
        
        // 统计时使用缓存的列表，避免重复调用引发的null异常
        int 开关总数 = 开关列表?.Length ?? 0;
        int 已启用开关数量 = 0;
        
        if (开关列表 != null)
        {
            // 遍历缓存列表，减少对GetQt的调用（重置时该方法可能不稳定）
            foreach (var 开关名称 in 开关列表)
            {
                if (!string.IsNullOrEmpty(开关名称) && 功能窗口对象.GetQt(开关名称))
                    已启用开关数量++;
            }
        }
        
        ImGui.Text($"QT开关总数: {开关总数}, 已启用: {已启用开关数量}, 已禁用: {开关总数 - 已启用开关数量}");
        ImGui.Text("test:");
    }

   
    /// <summary>
    /// 释放资源
    /// 目前为空实现，可根据需要添加资源释放逻辑
    /// </summary>
    public void Dispose()
    {
    }
}
    