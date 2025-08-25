using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.Extension;
using AEAssist.Helper;
using AEAssist.JobApi;
using AEAssist.MemoryApi;
using Dalamud.Game.ClientState.Objects.Types;
using System;
using System.Linq;
using QX.召唤师.设置;


namespace QX.召唤师.技能逻辑;

/// <summary>
/// 召唤师基础技能解析器
/// 核心功能：根据当前战斗状态、玩家状态和目标状态，自动选择最优的基础技能
/// 实现ISlotResolver接口，用于战斗流程中的技能决策
/// </summary>
public class 召唤师能力技_释放逻辑 : ISlotResolver
{
    /// <summary>
    /// 技能插槽模式
    /// 取值为offgcd，表示该解析器用于处理攻击模式下的技能选择
    /// </summary>
    public SlotMode SlotMode { get; } = SlotMode.OffGcd;

    /// <summary>
    /// 检查技能是否可用
    /// 用于判断当前最优技能是否满足施放条件
    /// </summary>
    /// <returns>
    /// 0：技能可用
    /// -4：无可用技能
    /// -5：技能未就绪
    /// -6：技能未解锁
    /// -7：GCD未就绪
    /// </returns>
    public int Check()
    {
        // 获取当前最优技能ID
        uint 获取技能 = 召唤师能力技_释放逻辑.GetSpell();
        
        // 无可用技能
        if (获取技能 == 0)
            return -4;
        
        // 检查技能实际可执行性（考虑动作替换机制）
        var 实际技能 = SpellHelper.GetSpell(Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(获取技能).Id));
        if (!SpellExtension.IsReadyWithCanCast(实际技能))
            return -5; // 技能未就绪
        
        // 检查技能是否已解锁
        if (!SpellExtension.IsUnlock(获取技能))
            return -6; // 技能未解锁
        
        // 检查GCD冷却状态（600毫秒为阈值）
        return GCDHelper.GetGCDCooldown() < 600 ? -7 : 0;
    }

    /// <summary>
    /// 构建技能插槽内容
    /// 将选中的技能添加到技能插槽中，准备执行
    /// </summary>
    /// <param name="slot">技能插槽对象，用于存储待执行的技能</param>
    public void Build(Slot slot)
    {
        // 获取原始技能和经过动作替换后的实际技能
        Spell 原始技能 = SpellHelper.GetSpell(召唤师能力技_释放逻辑.GetSpell());
        Spell 实际技能 = SpellHelper.GetSpell(Core.Resolve<MemApiSpell>().CheckActionChange(原始技能.Id));
        
        // 实际技能为空时直接返回
        if (实际技能 == null)
            return;
        
        // 苏生之炎需要特殊处理目标（复活队友）
        if (召唤师能力技_释放逻辑.GetSpell() == 召唤师技能.苏生之炎)
            slot.Add(new Spell(召唤师技能.苏生之炎, 召唤师辅助类.苏生目标()));
        else
            slot.Add(实际技能);
    }

    /// <summary>
    /// 获取当前最优技能ID
    /// 根据多种战斗条件和状态，按照优先级顺序判断应使用的技能
    /// </summary>
    /// <returns>最优技能的ID，0表示无可用技能</returns>
    public static uint GetSpell()
    {
        // 召唤兽剩余在场时间（毫秒）
        int 召唤状态剩余时间 = Core.Resolve<JobApi_Summoner>().SummonTimerRemaining;
        
        // 溃烂爆发技能可用条件：技能就绪，且未在最近2秒内使用过溃烂爆发或溃烂新星
        bool 溃烂爆发可用 = SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.溃烂爆发)) 
            && (!SpellExtension.RecentlyUsed(召唤师技能.坏死爆发, 2000) 
                || !SpellExtension.RecentlyUsed(召唤师技能.痛苦核爆, 2000) && QT开关工具.获取开关状态("溃烂爆发"));
        
        // 判断是否处于龙神/日神/凤凰等召唤兽爆发状态
        bool 处于召唤兽爆发状态 = 召唤师辅助类.龙神状态 || 召唤师辅助类.日神状态 || 召唤师辅助类.凤凰状态;
        
        // 获取当前攻击目标
        IBattleChara currTarget = GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me);
        
        // 目标是否带有溃烂类debuff（1203和1988为两种溃烂效果的ID）
        bool 目标有溃烂效果 = GameObjectExtension.HasAura(currTarget, 1203U, 0) 
            || GameObjectExtension.HasAura(currTarget, 1988U, 0);
        
        // 目标是否带有痛苦类debuff（3224和2702为两种痛苦效果的ID）
        bool 目标有痛苦效果 = GameObjectExtension.HasAura(currTarget, 3224U, 0) 
            || GameObjectExtension.HasAura(currTarget, 2702U, 0);
        
        // 判断是否处于AOE战斗场景：多目标或BOSS正在施放AOE技能
        bool 处于AOE场景 = AOE辅助类.TargerastingIsAOE(currTarget, 4) 
            || TargetHelper.targetCastingIsBossAOE(currTarget, 4000);
        
        // 玩家当前是否处于满血状态
        bool 玩家生命值满 = (double)GameObjectExtension.CurrentHpPercent((ICharacter)Core.Me) == 1.0;
        
        // 玩家是否正在移动中（影响部分技能的施放）
        bool 玩家正在移动中 = LocalPlayerExtension.IsMoving(Core.Me);
        
        // 获取当前以太调和值（影响技能效果和可用技能）
        byte 调和值 = Core.Resolve<JobApi_Summoner>().Attunement;
        
        // 醒梦技能的蓝量触发阈值（将百分比设置转换为小数）
        float 醒梦蓝量阈值 = (float)召唤师设置.单例实例.醒梦技能蓝量阈值 / 100f;

        // 检查是否需要使用醒梦技能
        // 条件：蓝量低于阈值，技能就绪，且不在召唤兽爆发状态
        if ((double)GameObjectExtension.CurrentMpPercent((ICharacter)Core.Me) <= (double)醒梦蓝量阈值 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(远程魔法职业通用技能.醒梦)) 
            && !处于召唤兽爆发状态)
            return 远程魔法职业通用技能.醒梦;

        // 检查是否需要使用昏乱技能
        // 条件：AOE场景，自动昏乱开关开启，技能就绪，目标无溃烂效果
        if (处于AOE场景 && QT开关工具.获取开关状态("自动昏乱") 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(远程魔法职业通用技能.昏乱)) 
            && !目标有溃烂效果)
            return 远程魔法职业通用技能.昏乱;

        // 检查是否需要使用守护之光技能
        // 条件：非满血，AOE场景，自动昏乱开关开启，技能就绪，未在最近1.2秒内使用过，目标无痛苦效果
        if (!玩家生命值满 && 处于AOE场景 && QT开关工具.获取开关状态("自动昏乱") 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.守护之光)) 
            && !SpellExtension.RecentlyUsed(召唤师技能.守护之光, 1200) 
            && !目标有痛苦效果)
            return 召唤师技能.守护之光;

        // 检查是否需要使用溃烂爆发（以太超流状态下）
        // 条件：有以太超流，溃烂爆发可用，能量吸收冷却小于5秒，玩家无灼热之光buff
        if (召唤师辅助类.有以太超流 && 溃烂爆发可用 
            && SpellHelper.GetSpell(召唤师技能.能量吸收).Cooldown.TotalMilliseconds < 5000.0 
            && !GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.灼热之光, 0))
            return 召唤师技能.溃烂爆发;

        // 检查是否需要使用能量吸收技能
        // 条件：无以太超流，技能就绪，战斗已进行5秒以上，能量吸收开关开启
        if (!召唤师辅助类.有以太超流 && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.能量吸收)) 
            && AI.Instance.BattleData.CurrBattleTimeInMs > 5000L 
            && QT开关工具.获取开关状态("能量吸收"))
            return 召唤师技能.能量吸收;

        // 检查是否需要使用灼热之光技能
        // 条件：技能就绪，无灼热之光buff，灼热之光开关开启，且满足灼热龙鸟相关条件
        if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.灼热之光)) 
            && !GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.灼热之光, 0) 
            && QT开关工具.获取开关状态("灼热之光") 
            && (QT开关工具.获取开关状态("灼热龙鸟") 
                && ((SpellHelper.GetSpell(召唤师技能.龙神召唤).Cooldown.TotalMilliseconds < 2500.0 ? 1 
                        : (SpellHelper.GetSpell(召唤师技能.不死鸟召唤).Cooldown.TotalMilliseconds < 2500.0 ? 1 : 0)) 
                    | (处于召唤兽爆发状态 ? 1 : 0)) != 0 
                || !QT开关工具.获取开关状态("灼热龙鸟")))
            return 召唤师技能.灼热之光;

        // 检查是否需要使用灼热光辉（低于100级时）
        // 条件：技能就绪，有灼热光辉预备buff，玩家等级低于100级
        if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.灼热之闪)) 
            && GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.灼热光辉预备, 0) 
            && ((ICharacter)Core.Me).Level < (byte)100)
            return 召唤师技能.灼热之闪;

        // 获取25码范围内的敌人数量（用于判断AOE技能使用时机）
        int 周围敌人数量 = TargetHelper.GetNearbyEnemyCount(currTarget, 25, 5);

        // 检查是否需要使用能量抽取（AOE场景）
        // 条件：周围敌人>=2，能量抽取开关开启，技能就绪，无以太超流，AOE开关开启
        if (周围敌人数量 >= 2 && QT开关工具.获取开关状态("能量抽取") 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.能量抽取)) 
            && !召唤师辅助类.有以太超流 
            && QT开关工具.获取开关状态("AOE"))
            return 召唤师技能.能量抽取;

        // 检查是否需要使用痛苦核爆（AOE场景且有以太超流）
        // 条件：周围敌人>=3，痛苦核爆开关开启，技能就绪，有以太超流，AOE开关开启
        if (周围敌人数量 >= 3 && QT开关工具.获取开关状态("痛苦核爆") 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.痛苦核爆)) 
            && 召唤师辅助类.有以太超流 
            && QT开关工具.获取开关状态("AOE"))
            return 召唤师技能.痛苦核爆;

        // 检查是否需要使用山崩技能
        // 条件：有山崩预备buff，技能就绪
        if (GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.山崩预备, 0) 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.山崩)))
            return 召唤师技能.山崩;

        // 检查是否需要使用溃烂爆发（其他条件判断）
        // 多条件组合判断，考虑以太超流状态、玩家等级和爆发状态
        if (((!召唤师辅助类.有以太超流 ? 0 : (((ICharacter)Core.Me).Level < (byte)66 ? 1 : 0)) & (溃烂爆发可用 ? 1 : 0)) != 0 
            || ((!召唤师辅助类.有以太超流 || !GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.灼热之光, 0) 
                || ((ICharacter)Core.Me).Level < (byte)66 ? 0 : (((ICharacter)Core.Me).Level < (byte)70 ? 1 : 0)) 
                & (溃烂爆发可用 ? 1 : 0)) != 0 
            || ((!召唤师辅助类.有以太超流 || !GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.灼热之光, 0) ? 0 
                : (((ICharacter)Core.Me).Level >= (byte)70 ? 1 : 0)) 
                & (溃烂爆发可用 ? 1 : 0) & (处于召唤兽爆发状态 ? 1 : 0)) != 0)
            return 召唤师技能.溃烂爆发;

        // 智能即刻咏唱的触发条件组合
        bool 智能即刻条件满足 = 玩家正在移动中 && 调和值 > (byte)0 
            && !GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.毁绝预备, 0) 
            && QT开关工具.获取开关状态("智能即刻") 
            && ((ICharacter)Core.Me).Level >= (byte)72;

        // 获取上一个连击技能的ID（用于判断连击状态）
        uint 上一个连击技能ID = Core.Resolve<MemApiSpell>().GetLastComboSpellId();

        // 检查是否需要使用即刻咏唱技能
        // 多种场景判断：火神状态、风神状态、复活需求等
        if (召唤师辅助类.火神状态 && 智能即刻条件满足 && 上一个连击技能ID != 召唤师技能.绿宝石灾变 
            || 召唤师辅助类.风神状态 && 玩家正在移动中 && 召唤师辅助类.各种预备() 
            && 调和值 == (byte)0 && !GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.毁绝预备, 0) 
            && QT开关工具.获取开关状态("智能即刻") && ((ICharacter)Core.Me).Level >= (byte)85 
            || 召唤师辅助类.火神状态 && QT开关工具.获取开关状态("火神即刻") 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(远程魔法职业通用技能.即刻咏唱)) 
            && ((ICharacter)Core.Me).Level >= (byte)72 
            || 召唤师辅助类.风神状态 && QT开关工具.获取开关状态("风神即刻") 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(远程魔法职业通用技能.即刻咏唱)) 
            && ((ICharacter)Core.Me).Level >= (byte)85 
            || PartyHelper.CastableAlliesWithin25.Count<IBattleChara>((Func<IBattleChara, bool>)(r => 
                ((IGameObject)r).IsDead && GameObjectExtension.IsInParty((ICharacter)r) 
                && !GameObjectExtension.HasAura(r, 全职业Buffs定义.通用Buffs.复活, 0))) >= 1 
            && QT开关工具.获取开关状态("复活即刻") 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(远程魔法职业通用技能.即刻咏唱)))
            return 远程魔法职业通用技能.即刻咏唱;

        // 获取当前GCD的持续时间（毫秒）
        int GCD持续时间 = Core.Resolve<MemApiSpell>().GetGCDDuration(false);

        // 龙神迸发的触发条件：召唤兽剩余时间 <= 2个GCD，且开关开启
        bool 龙神迸发条件满足 = 召唤状态剩余时间 <= GCD持续时间 * 2 
            && QT开关工具.获取开关状态("龙神迸发");

        // 死星核爆的触发条件：召唤兽剩余时间 <= 2个GCD，且开关开启
        bool 死星核爆条件满足 = 召唤状态剩余时间 <= GCD持续时间 * 2 
            && QT开关工具.获取开关状态("死星核爆");

        // 灼热光辉的触发条件（100级时）：有灼热光辉预备buff，技能就绪，玩家等级为66级
        bool 灼热光辉条件满足 = GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.灼热光辉预备, 0) 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.灼热之光)) 
            && ((ICharacter)Core.Me).Level >= (byte)66;

        // 龙神状态下的技能选择优先级
        if (召唤师辅助类.龙神状态)
        {
            if (灼热光辉条件满足 && 召唤状态剩余时间 <= GCD持续时间 * 3)
                return 召唤师技能.灼热之光;
            if (龙神迸发条件满足 && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.龙神迸发)))
                return 召唤师技能.龙神迸发;
            if (死星核爆条件满足 && !SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.龙神迸发)))
                return 召唤师技能.死星核爆;
        }

        // 凤凰状态下的技能选择优先级
        if (召唤师辅助类.凤凰状态)
        {
            if (灼热光辉条件满足 && 召唤状态剩余时间 <= GCD持续时间 * 3)
                return 召唤师技能.灼热之光;
            if (龙神迸发条件满足 && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.不死鸟迸发)))
                return 召唤师技能.不死鸟迸发;
            if (死星核爆条件满足 && !SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.不死鸟迸发)))
                return 召唤师技能.苏生之炎;
        }

        // 日神状态下的技能选择优先级
        if (召唤师辅助类.日神状态)
        {
            if (灼热光辉条件满足 && 召唤状态剩余时间 <= GCD持续时间 * 3)
                return 召唤师技能.灼热之光;
            if (龙神迸发条件满足 && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.烈日龙神迸发)))
                return 召唤师技能.烈日龙神迸发;
            if (死星核爆条件满足 && !SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.死星核爆)))
                return 召唤师技能.死星核爆;
        }

        // 无符合条件的技能
        return 0;
    }
}
    