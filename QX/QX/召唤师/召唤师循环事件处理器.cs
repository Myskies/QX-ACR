using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.CombatRoutine.Module.AILoop;
using AEAssist.Define;
using AEAssist.Extension;
using AEAssist.Helper;
using AEAssist.JobApi;
using AEAssist.MemoryApi;
using Dalamud.Game.ClientState.Objects.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using QX.召唤师.设置;


namespace QX.召唤师;

/// <summary>
/// 召唤师循环事件处理器
/// 实现IRotationEventHandler接口，处理战斗中的各种事件和状态变化
/// 包括战斗前准备、技能施放处理、状态更新等核心逻辑
/// </summary>
public class 召唤师循环事件处理器 : IRotationEventHandler
{
    /// <summary>
    /// 存储死亡队友的角色名称
    /// 用于复活时发送提示消息
    /// </summary>
    private string 死者名字;
    
    /// <summary>
    /// 记录最后一次发送系统消息的时间
    /// 用于限制消息发送频率，避免刷屏
    /// </summary>
    private static DateTime 最后一条消息的时间 = DateTime.MinValue;
    
    /// <summary>
    /// 记录角色死亡的时间
    /// 预留用于死亡相关逻辑处理
    /// </summary>
    private static DateTime 死亡时间 = DateTime.MinValue;

    /// <summary>
    /// 战斗前的准备工作
    /// 在进入战斗前执行初始化操作，如召唤宠物、准备复活技能等
    /// </summary>
    public async Task OnPreCombat()
    {
        // 召唤宝石兽的条件判断：
        // 1. 没有宠物存在
        // 2. 不在施法状态
        // 3. 最近2秒内未使用过宝石兽召唤(技能ID:25798)
        // 4. 魔力值大于400
        // 5. 已开启"保持宝石兽"设置
        if (!Core.Resolve<JobApi_Summoner>().HasPet 
            && !((IBattleChara)Core.Me).IsCasting 
            && !SpellExtension.RecentlyUsed(召唤师技能.宝石兽召唤, 2000) 
            && ((ICharacter)Core.Me).CurrentMp > 400U 
            && QT开关工具.获取开关状态("保持宝石兽"))
        {
            // 尝试召唤宝石兽，记录召唤结果(1表示成功，0表示失败)
            int 召唤结果 = await SpellHelper.Cast(SpellHelper.GetSpell(召唤师技能.宝石兽召唤)) ? 1 : 0;
        }

        // 创建技能插槽(优先级2500)，用于存放待执行的技能
        Slot 技能插槽 = new Slot(2500);
        
        // 尝试在野外复活队友，如果复活逻辑未执行则直接返回
        if (!this.野外拉人(技能插槽))
            return;

        // 执行技能插槽中的技能，记录执行结果(1表示成功，0表示失败)
        int 技能执行结果 = await PVE_RunSlotHelper.Run(技能插槽, AI.Instance.BattleData, false) ? 1 : 0;
    }

    /// <summary>
    /// 重置战斗状态数据
    /// 在战斗结束或需要重新开始时调用，初始化战斗数据
    /// </summary>
    public void OnResetBattle() => 召唤师战斗数据.Instance = new 召唤师战斗数据();

    /// <summary>
    /// 无目标状态下的处理逻辑
    /// 当玩家没有选中任何目标时执行
    /// </summary>
    public async Task OnNoTarget() => await Task.CompletedTask;

    /// <summary>
    /// 技能施法成功时的处理逻辑
    /// 预留用于技能成功施放后的回调处理
    /// </summary>
    public void OnSpellCastSuccess(Slot slot, Spell spell)
    {
        // 可在此添加技能成功施放后的逻辑
    }

    /// <summary>
    /// 技能施放后的处理逻辑
    /// 处理技能释放后的状态更新、计数器重置等操作
    /// </summary>
    public void AfterSpell(Slot slot, Spell spell)
    {
        // 测试模式下，输出技能施放信息（时间、技能名称、ID和剩余GCD）
        if (召唤师设置.单例实例.测试模式)
            LogHelper.Print($"{AI.Instance.BattleData.CurrBattleTimeInSec},已经释放：{spell.Name}:{spell.Id.ToString()}，剩余GCD:{GCDHelper.GetGCDCooldown().ToString()}");

        // 当释放龙神召唤(7427)、不死鸟召唤(25831)或凤凰召唤(36992)时
        // 重置元素召唤次数计数器
        if (spell.Id == 召唤师技能.龙神召唤 || spell.Id == 召唤师技能.不死鸟召唤 || spell.Id == 召唤师技能.烈日龙神召唤)
        {
            召唤师设置.单例实例.火神技能使用次数 = -1;
            召唤师设置.单例实例.土神技能使用次数 = -1;
            召唤师设置.单例实例.风神技能使用次数 = -1;
            
            // 测试模式下输出重置信息
            if (召唤师设置.单例实例.测试模式)
                LogHelper.Print(AI.Instance.BattleData.CurrBattleTimeInSec + "重置次数");
        }

        // 记录当前技能ID，预留用于后续扩展
        int 技能ID = (int)spell.Id;
    }

    /// <summary>
    /// 战斗状态更新时的处理逻辑
    /// 每秒多次调用，用于处理实时战斗状态变化
    /// </summary>
    /// <param name="当前时间_以毫秒为单位">当前时间（毫秒）</param>
    public async void OnBattleUpdate(int 当前时间_以毫秒为单位) => 辅助类.停手等待();

    /// <summary>
    /// 进入战斗循环时的处理逻辑
    /// 在开始战斗循环时调用，用于初始化战斗相关设置
    /// </summary>
    public void OnEnterRotation()
    {
        // 可在此添加进入战斗循环的初始化逻辑
    }

    /// <summary>
    /// 退出战斗循环时的处理逻辑
    /// 在退出战斗循环时调用，用于清理战斗相关资源
    /// </summary>
    public void OnExitRotation()
    {
        // 可在此添加退出战斗循环的清理逻辑
    }

    /// <summary>
    /// 区域切换时的处理逻辑
    /// 在玩家切换地图或区域时调用
    /// </summary>
    public void OnTerritoryChanged()
    {
        // 可在此添加区域切换时的处理逻辑
    }

    /// <summary>
    /// 野外环境下复活队友的逻辑
    /// 查找可复活的队友并添加复活技能到技能插槽
    /// </summary>
    /// <param name="slot">技能插槽，用于添加复活技能</param>
    /// <returns>是否成功添加复活技能到插槽</returns>
    private bool 野外拉人(Slot slot)
    {
        // 定义不可进行复活操作的区域ID列表
        List<uint> 不可复活区域ID列表 = new List<uint>();
        不可复活区域ID列表.Add(129U);
        不可复活区域ID列表.Add(128U /*0x80*/);
        不可复活区域ID列表.Add(641U);
        不可复活区域ID列表.Add(132U);
        不可复活区域ID列表.Add(133U);
        不可复活区域ID列表.Add(130U);
        不可复活区域ID列表.Add(131U);
        不可复活区域ID列表.Add(340U);
        不可复活区域ID列表.Add(418U);
        不可复活区域ID列表.Add(419U);
        不可复活区域ID列表.Add(478U);
        不可复活区域ID列表.Add(635U);
        不可复活区域ID列表.Add(628U);
        不可复活区域ID列表.Add(963U);
        不可复活区域ID列表.Add(819U);
        不可复活区域ID列表.Add(820U);
        不可复活区域ID列表.Add(156U);
        不可复活区域ID列表.Add(962U);
        不可复活区域ID列表.Add(1185U);
        不可复活区域ID列表.Add(1186U);

        // 获取当前所在区域的ID
        ushort 当前区域ID = Core.Resolve<MemApiMap>().GetCurrTerrId();
        
        // 检查当前区域是否在不可复活区域列表中
        IEnumerable<uint> 匹配的不可复活区域 = 不可复活区域ID列表.Where(a => (int)a == (int)当前区域ID);

        // 无法复活的条件判断：
        // 1. 当前目标是自己
        // 2. 魔力值不足2400
        // 3. 玩家等级小于12级（复活技能解锁等级）
        if (GameObjectExtension.IsMe((IGameObject)GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me)) 
            || ((ICharacter)Core.Me).CurrentMp < 2400U 
            || ((ICharacter)Core.Me).Level < (byte)12)
            return false;

        // 查找24码范围内的所有战斗角色
        Dictionary<uint, IBattleChara> 范围内的战斗角色 = new Dictionary<uint, IBattleChara>();
        foreach (IBattleChara 战斗角色 in ((IEnumerable)ECHelper.Objects).OfType<IBattleChara>())
        {
            // 过滤有效战斗角色（DataId为0表示有效目标）
            if (((IGameObject)战斗角色).DataId == 0U)
            {
                // 计算包含玩家和目标碰撞体积的总半径
                float 总碰撞半径 = ((IGameObject)Core.Me).HitboxRadius + ((IGameObject)战斗角色).HitboxRadius;
                
                // 检查目标是否在24码范围内（包含碰撞体积）
                if ((double)GameObjectExtension.Distance(
                    (IGameObject)Core.Me, 
                    (IGameObject)战斗角色, 
                    (DistanceMode)7) < 24.0 + (double)总碰撞半径)
                {
                    范围内的战斗角色[((IGameObject)战斗角色).EntityId] = 战斗角色;
                }
            }
        }

        // 查找第一个符合条件的复活目标：
        // 1. 没有复活冷却debuff（148U为复活冷却debuff ID）
        // 2. 处于死亡状态
        // 3. 不是玩家自己
        KeyValuePair<uint, IBattleChara> 符合条件的复活目标 = 范围内的战斗角色
            .FirstOrDefault(r => !GameObjectExtension.HasAura(r.Value, 全职业Buffs定义.通用Buffs.复活, 0) 
                               && ((IGameObject)r.Value).IsDead 
                               && ((IGameObject)r.Value).Name != ((IGameObject)Core.Me).Name);

        // 检查是否可以执行复活操作
        bool 可以复活 = false;
        if (QT开关工具.获取开关状态(nameof(野外拉人)) && !匹配的不可复活区域.Any())
            可以复活 = 符合条件的复活目标.Value != null && ((IGameObject)符合条件的复活目标.Value).IsValid();

        // 不可执行复活的条件：
        // 1. 不满足复活条件
        // 2. 目标处于剧情中（无法复活）
        // 3. 未开启野外拉人功能
        // 4. 玩家正在施法中
        if (!可以复活 
            || (符合条件的复活目标.Value != null && Core.Resolve<MemApiTarget>().Instoryline(符合条件的复活目标.Value)) 
            || !QT开关工具.获取开关状态(nameof(野外拉人)) 
            || ((IBattleChara)Core.Me).IsCasting)
            return false;

        // 限制消息发送频率（1秒内最多发送一次）
        if (DateTime.Now.Subtract(召唤师循环事件处理器.最后一条消息的时间).TotalSeconds >= 1.0)
        {
            // 记录死者名字并发送复活提示消息（带音效）
            this.死者名字 = ((IGameObject)符合条件的复活目标.Value).Name.ToString();
            ChatHelper.SendMessage($"/e {this.死者名字}这里不让睡觉<se.9>");
            
            // 将复活技能（173U为复活技能ID）添加到技能插槽
            slot.Add(new Spell(173U, 符合条件的复活目标.Value));
            
            // 更新最后一条消息发送时间
            召唤师循环事件处理器.最后一条消息的时间 = DateTime.Now;
        }

        return true;
    }
}
    