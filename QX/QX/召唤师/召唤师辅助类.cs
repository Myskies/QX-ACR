using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.Extension;
using AEAssist.Helper;
using AEAssist.JobApi;
using AEAssist.MemoryApi;
using Dalamud.Game.ClientState.Objects.Types;
using System;
using System.Linq;
using QX.召唤师.设置;


namespace QX.召唤师;

/// <summary>
/// 召唤师辅助工具类
/// 提供召唤师职业相关的状态判断、目标选择、设置管理等辅助功能
/// 采用静态类设计，方便在各处直接调用
/// </summary>
public static class 召唤师辅助类
{
    /// <summary>
    /// 获取自身指定buff的剩余持续时间
    /// </summary>
    /// <param name="buffId">buff的ID</param>
    /// <returns>buff剩余时间（TimeSpan类型），如果没有该buff则返回Zero</returns>
    public static TimeSpan 自身buff剩余时间(uint buffId)
    {
        TimeSpan 时间区间 = TimeSpan.Zero;
        Core.Resolve<MemApiBuff>().GetTimeSpanLeft((IBattleChara)Core.Me, buffId, out 时间区间);
        return 时间区间;
    }

    /// <summary>
    /// 判断是否处于龙神状态
    /// 通过检查技能替换ID是否为龙神状态对应的25820U来确定
    /// </summary>
    public static bool 龙神状态
    {
        get => Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.毁灭).Id) == 召唤师技能.星极脉冲;
    }

    /// <summary>
    /// 判断是否处于凤凰状态
    /// 通过检查技能替换ID是否为凤凰状态对应的16514U来确定
    /// </summary>
    public static bool 凤凰状态
    {
        get => Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.毁荡).Id) == 召唤师技能.灵泉之炎;
    }

    /// <summary>
    /// 判断是否处于火神状态
    /// 多种条件组合判断：包括火神冲设置、相关buff存在或技能替换ID匹配
    /// </summary>
    public static bool 火神状态
    {
        get
        {
            return QT开关工具.获取开关状态("火神冲") && GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.深红旋风预备, 0) 
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石耀).Id) == 召唤师技能.红宝石之仪 
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.星极超流).Id) == 召唤师技能.深红旋风 
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.深红旋风).Id) == 召唤师技能.深红强袭 
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石辉).Id) == 召唤师技能.红宝石灾变
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石耀).Id) == 召唤师技能.红宝石毁灭
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石辉).Id) == 召唤师技能.红宝石迸裂;
        }
    }

    /// <summary>
    /// 判断是否处于土神状态
    /// 通过检查多个技能替换ID是否匹配土神状态来确定
    /// </summary>
    public static bool 土神状态
    {
        get
        {
            return Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石耀).Id) == 召唤师技能.黄宝石之仪
                   || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石辉).Id) == 召唤师技能.黄宝石灾变
                   || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石耀).Id) == 召唤师技能.黄宝石毁灭
                   || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石辉).Id) == 召唤师技能.黄宝石迸裂
                   || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.星极超流).Id) == 召唤师技能.山崩;

        }
    }

    /// <summary>
    /// 判断是否处于风神状态
    /// 通过检查多个技能替换ID是否匹配风神状态来确定
    /// </summary>
    public static bool 风神状态
    {
        get
        {
            return Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石耀).Id) == 召唤师技能.绿宝石之仪 
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石辉).Id) == 召唤师技能.绿宝石灾变
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石耀).Id) == 召唤师技能.绿宝石毁灭
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.宝石辉).Id) == 召唤师技能.绿宝石迸裂
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.星极超流).Id) == 召唤师技能.螺旋气流;
            
                
        }
    }

    /// <summary>
    /// 判断是否处于日神状态
    /// 通过检查技能替换ID是否为日神状态对应的36994U来确定
    /// </summary>
    public static bool 日神状态
    {
        get => Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.毁荡).Id) == 召唤师技能.灵极脉冲;
    }

    /// <summary>
    /// 获取当前属性以太的层数
    /// 对应召唤师职业的以太调和值
    /// </summary>
    public static int 属性以太层数 => (int)Core.Resolve<JobApi_Summoner>().Attunement;

    /// <summary>
    /// 获取当前以太超流的层数
    /// 用于判断可以使用的以太超流技能次数
    /// </summary>
    public static int 以太超流层数 => Core.Resolve<JobApi_Summoner>().AetherflowStacks;

    /// <summary>
    /// 判断是否拥有以太超流层数
    /// 用于快速检查是否可以使用消耗以太超流的技能
    /// </summary>
    public static bool 有以太超流 => Core.Resolve<JobApi_Summoner>().HasAetherflowStacks;

    /// <summary>
    /// 判断烈日龙神是否就绪
    /// 检查宠物就绪状态或技能替换ID是否匹配烈日龙神召唤
    /// </summary>
    public static bool 烈日龙神就绪
    {
        get
        {
            return Core.Resolve<JobApi_Summoner>().IsPetReady((ActivePetType)6) 
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.龙神召唤).Id) == 召唤师技能.烈日龙神召唤;
        }
    }
    /// <summary>
    /// 判断龙神是否就绪
    /// 检查宠物就绪状态（ActivePetType=5对应龙神）
    /// </summary>
    public static bool 龙神就绪
    {
        get
        {
            return Core.Resolve<JobApi_Summoner>().IsPetReady((ActivePetType)5);
        }
    }

    /// <summary>
    /// 判断凤凰是否就绪
    /// 检查宠物就绪状态或技能替换ID是否匹配凤凰召唤
    /// </summary>
    public static bool 凤凰就绪
    {
        get
        {
            return Core.Resolve<JobApi_Summoner>().IsPetReady((ActivePetType)4) 
                || Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.龙神召唤).Id) == 召唤师技能.不死鸟召唤;
        }
    }

    /// <summary>
    /// 判断火神是否就绪
    /// 检查宠物就绪状态（ActivePetType=2对应火神）
    /// </summary>
    public static bool 火神就绪 => Core.Resolve<JobApi_Summoner>().IsPetReady((ActivePetType)2);

    /// <summary>
    /// 判断土神是否就绪
    /// 检查宠物就绪状态（ActivePetType=3对应土神）
    /// </summary>
    public static bool 土神就绪 => Core.Resolve<JobApi_Summoner>().IsPetReady((ActivePetType)3);

    /// <summary>
    /// 判断风神是否就绪
    /// 检查宠物就绪状态（ActivePetType=1对应风神）
    /// </summary>
    public static bool 风神就绪 => Core.Resolve<JobApi_Summoner>().IsPetReady((ActivePetType)1);

    /// <summary>
    /// 检查目标是否在指定技能的攻击距离内
    /// </summary>
    /// <param name="spell">技能ID</param>
    /// <returns>true表示在攻击距离内，false表示不在</returns>
    public static bool 攻击距离内(uint spell)
    {
        // 566U表示超出距离或视野的返回值
        return Core.Resolve<MemApiSpell>().GetActionInRangeOrLoS(spell) != 566U;
    }

    /// <summary>
    /// 检查是否拥有任何元素预备状态
    /// 包括火神预备(2724U)、土神预备(2725U)、风神预备(2853U)
    /// </summary>
    public static bool 各种预备()
    {
        return GameObjectExtension.HasAura((IBattleChara)Core.Me, 2724U, 0) 
            || GameObjectExtension.HasAura((IBattleChara)Core.Me, 2725U, 0) 
            || GameObjectExtension.HasAura((IBattleChara)Core.Me, 2853U, 0);
    }

    /// <summary>
    /// 确定苏生之炎（复活技能）的目标
    /// 根据设置中的苏生目标选项选择合适的复活目标
    /// </summary>
    /// <returns>最合适的复活目标，如果没有则返回默认目标</returns>
    public static IBattleChara 苏生目标()
    {
        // 默认优先选择存活的坦克队友
        IBattleChara 复活目标 = PartyHelper.CastableDps.FirstOrDefault(
            r => (double)GameObjectExtension.CurrentHpPercent((ICharacter)r) > 0.0 
                && !GameObjectExtension.IsMe((IGameObject)r) 
                && GameObjectExtension.IsTank((ICharacter)r));

        // 根据设置选择不同的复活目标
        if (召唤师设置.单例实例.苏生目标设置 == "默认")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)1);
        if (召唤师设置.单例实例.苏生目标设置 == "PM1")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)3);
        if (召唤师设置.单例实例.苏生目标设置 == "PM2")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)4);
        if (召唤师设置.单例实例.苏生目标设置 == "PM3")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)5);
        if (召唤师设置.单例实例.苏生目标设置 == "PM4")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)6);
        if (召唤师设置.单例实例.苏生目标设置 == "PM5")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)7);
        if (召唤师设置.单例实例.苏生目标设置 == "PM6")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)8);
        if (召唤师设置.单例实例.苏生目标设置 == "PM7")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)9);
        if (召唤师设置.单例实例.苏生目标设置 == "PM8")
            复活目标 = SpellHelper.GetTarget((SpellTargetType)10);

        // 如果未找到目标，使用默认目标类型
        if (复活目标 == null)
            复活目标 = SpellHelper.GetTarget((SpellTargetType)1);

        return 复活目标;
    }

    /// <summary>
    /// 土风火设置的互斥处理
    /// 当启用当前设置时，自动禁用冲突的其他设置
    /// </summary>
    /// <param name="isSet">当前设置是否启用</param>
    public static void 互斥土风火(bool isSet)
    {
        if (!isSet)
            return;
        QT开关工具.设置开关状态("土火风", false);
        QT开关工具.设置开关状态("火土风", false);
    }

    /// <summary>
    /// 土火风设置的互斥处理
    /// 当启用当前设置时，自动禁用冲突的其他设置
    /// </summary>
    /// <param name="isSet">当前设置是否启用</param>
    public static void 互斥土火风(bool isSet)
    {
        if (!isSet)
            return;
        QT开关工具.设置开关状态("土风火", false);
        QT开关工具.设置开关状态("火土风", false);
    }

    /// <summary>
    /// 火土风设置的互斥处理
    /// 当启用当前设置时，自动禁用冲突的其他设置
    /// </summary>
    /// <param name="isSet">当前设置是否启用</param>
    public static void 互斥火土风(bool isSet)
    {
        if (!isSet)
            return;
        QT开关工具.设置开关状态("土风火", false);
        QT开关工具.设置开关状态("土火风", false);
    }

    /// <summary>
    /// 先读条设置的互斥处理
    /// 当启用当前设置时，自动禁用冲突的其他设置
    /// </summary>
    /// <param name="isSet">当前设置是否启用</param>
    public static void 互斥先读条(bool isSet)
    {
        if (!isSet)
            return;
        QT开关工具.设置开关状态("读冲读", false);
        QT开关工具.设置开关状态("冲读读", false);
    }

    /// <summary>
    /// 读冲读设置的互斥处理
    /// 当启用当前设置时，自动禁用冲突的其他设置
    /// </summary>
    /// <param name="isSet">当前设置是否启用</param>
    public static void 互斥读冲读(bool isSet)
    {
        if (!isSet)
            return;
        QT开关工具.设置开关状态("先读条", false);
        QT开关工具.设置开关状态("冲读读", false);
    }

    /// <summary>
    /// 冲读读设置的互斥处理
    /// 当启用当前设置时，自动禁用冲突的其他设置
    /// </summary>
    /// <param name="isSet">当前设置是否启用</param>
    public static void 互斥冲读读(bool isSet)
    {
        if (!isSet)
            return;
        QT开关工具.设置开关状态("先读条", false);
        QT开关工具.设置开关状态("读冲读", false);
    }

    /// <summary>
    /// 检测元素技能的使用次数是否符合设定
    /// 根据当前以太层数判断是否允许继续使用对应元素技能
    /// </summary>
    /// <returns>true表示可以继续使用，false表示已达到次数限制</returns>
    public static bool 次数检测()
    {
        int 当前计数 = 0;
        int 限制次数 = -1;

        // 根据当前以太层数确定对应的元素限制次数
        if (召唤师辅助类.属性以太层数 == 9 || 召唤师辅助类.属性以太层数 == 5)
            限制次数 = 召唤师设置.单例实例.风神技能使用次数;
        if (召唤师辅助类.属性以太层数 == 18 || 召唤师辅助类.属性以太层数 == 14 || 
            召唤师辅助类.属性以太层数 == 10 || 召唤师辅助类.属性以太层数 == 6)
            限制次数 = 召唤师设置.单例实例.土神技能使用次数;
        if (召唤师辅助类.属性以太层数 == 19 || 召唤师辅助类.属性以太层数 == 15 || 
            召唤师辅助类.属性以太层数 == 11 || 召唤师辅助类.属性以太层数 == 7)
            限制次数 = 召唤师设置.单例实例.风神技能使用次数;

        // 未设置限制次数时默认允许使用
        if (限制次数 == -1)
            return true;

        // 根据当前以太层数确定当前计数
        if (召唤师辅助类.属性以太层数 == 9)
            当前计数 = 0;
        if (召唤师辅助类.属性以太层数 == 5)
            当前计数 = 1;
        if (召唤师辅助类.属性以太层数 == 18)
            当前计数 = 0;
        if (召唤师辅助类.属性以太层数 == 14)
            当前计数 = 1;
        if (召唤师辅助类.属性以太层数 == 10)
            当前计数 = 2;
        if (召唤师辅助类.属性以太层数 == 6)
            当前计数 = 3;
        if (召唤师辅助类.属性以太层数 == 19)
            当前计数 = 0;
        if (召唤师辅助类.属性以太层数 == 15)
            当前计数 = 1;
        if (召唤师辅助类.属性以太层数 == 11)
            当前计数 = 2;
        if (召唤师辅助类.属性以太层数 == 7)
            当前计数 = 3;
        if (召唤师辅助类.属性以太层数 == 0 && 召唤师辅助类.火神状态)
            当前计数 = 2;
        if (召唤师辅助类.属性以太层数 == 0 && 召唤师辅助类.土神状态)
            当前计数 = 4;
        if (召唤师辅助类.属性以太层数 == 0 && 召唤师辅助类.风神状态)
            当前计数 = 4;

        // 判断当前计数是否小于限制次数
        return 当前计数 < 限制次数;
    }

    /// <summary>
    /// 切换到精简模式
    /// 隐藏大部分设置选项，只保留核心功能
    /// </summary>
    public static void 精简模式()
    {
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Clear();
        // 添加需要隐藏的设置项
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
        
        // 保存设置
        召唤师设置.单例实例.保存配置();
    }

    /// <summary>
    /// 切换到展开模式
    /// 显示更多设置选项，适合进阶用户
    /// </summary>
    public static void 展开模式()
    {
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Clear();
        // 只隐藏少数设置项
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("三神毁绝");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("能量抽取");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("痛苦核爆");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("两G起手");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("宝石耀");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("死星核爆");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("龙神迸发");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("爆发药");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("溃烂爆发");
        召唤师设置.单例实例.作业视图配置.QtUnVisibleList.Add("能量吸收");
        
        // 保存设置
        召唤师设置.单例实例.保存配置();
    }
}
    