using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.Helper;
using AEAssist.MemoryApi;


namespace QX.召唤师.技能逻辑;

/// <summary>
/// 召唤师的AOE（范围伤害）GCD处理类
/// 实现ISlotResolver接口，用于解析和处理技能释放逻辑
/// </summary>
public class 召唤师GCD_AOE : ISlotResolver
{
    /// <summary>
    /// 技能槽模式
    /// 这里设置为(SlotMode)1，表示这是一个AOE技能模式
    /// </summary>
    public SlotMode SlotMode { get; } = (SlotMode)1;

    /// <summary>
    /// 检查是否可以执行该技能
    /// </summary>
    /// <returns>返回1表示可以执行（具体数值可能代表优先级或条件满足程度）</returns>
    public int Check() => 1;

    /// <summary>
    /// 构建技能释放序列，将技能添加到技能槽中
    /// </summary>
    /// <param name="slot">技能槽对象，用于存储要释放的技能</param>
    public void Build(Slot slot)
    {
        // 获取ID为25833的技能（可能是召唤师的某个AOE技能）
        Spell spell = SpellHelper.GetSpell(召唤师技能.红宝石灾变);
        
        // 检查技能是否有变化，并获取最新的技能信息
        // Core.Resolve<MemApiSpell>()用于获取内存中的技能API
        // CheckActionChange方法检查技能是否有变更，返回变更后的技能ID
        SpellHelper.GetSpell(Core.Resolve<MemApiSpell>().CheckActionChange(spell.Id));
    }
}