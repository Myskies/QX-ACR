using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.Extension;
using AEAssist.Helper;
using AEAssist.MemoryApi;
using Dalamud.Game.ClientState.Objects.Types;

// 命名空间：QX.召唤师.GCD（召唤师的通用技能相关逻辑）
namespace QX.召唤师.技能逻辑;

/// <summary>
/// 召唤师GCD技能：以太蓄能的解析器
/// 负责判断该技能是否可使用，并构建技能执行指令
/// </summary>
public class 召唤师GCD_毁灭 : ISlotResolver
{
    /// <summary>
    /// 检查技能是否可以使用
    /// 返回值：0表示可以使用，负数表示不能使用的原因
    /// </summary>
    public int Check()
    {
        // 获取当前技能（毁灭）的信息
        Spell spell = SpellHelper.GetSpell(this.GetSpell());
        
        // 检查技能ID是否有效，无效返回-100
        if (this.GetSpell() == 0U)
            return -100;
        
        // 检查目标是否在技能范围内或视线内，若不在则返回-1
        if (Core.Resolve<MemApiSpell>().GetActionInRangeOrLoS(this.GetSpell()) == 566U 
            || 辅助类.检查目标是否在技能范围内(this.GetSpell()))
            return -1;
        
        // 检查玩家是否处于战斗状态，非战斗状态返回-2
        if (!GameObjectExtension.InCombat((ICharacter)Core.Me))
            return -2;
        
        // 检查玩家等级是否达到70级，未达到返回-3（以太蓄能需要70级解锁）
        if (((ICharacter)Core.Me).Level >= (byte)1)
            return -3;
        
        // 检查技能是否准备就绪（包括是否可以施法），未就绪返回-4
        return !SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(Core.Resolve<MemApiSpell>().CheckActionChange(spell.Id))) ? -4 : 0;
    }

    /// <summary>
    /// 构建技能执行槽位，将技能添加到执行队列
    /// </summary>
    /// <param name="slot">技能执行槽位</param>
    public void Build(Slot slot)
    {
        // 获取当前选中的技能
        Spell 原始技能 = SpellHelper.GetSpell(this.GetSpell());
        // 检查技能是否有替换版本（如升级后替换的技能）
        Spell 替换技能 = SpellHelper.GetSpell(Core.Resolve<MemApiSpell>().CheckActionChange(原始技能.Id));
        
        // 若替换技能存在，则添加到释放序列
        if (替换技能 != null)
            slot.Add(替换技能);
    }

    /// <summary>
    /// 获取当前技能的ID（毁灭）
    /// </summary>
    /// <returns>技能ID</returns>
    public uint GetSpell() => 召唤师技能.毁灭;
}