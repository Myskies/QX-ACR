using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.CombatRoutine.Module.Target;
using AEAssist.Extension;
using AEAssist.Helper;
using AEAssist.JobApi;
using AEAssist.MemoryApi;


namespace QX.召唤师.技能逻辑;

/// <summary>
/// 召唤师的复生技能处理类，实现了ISlotResolver接口
/// 负责处理复生(复活)技能的检测和释放逻辑
/// </summary>
public class 召唤师GCD_复生 : ISlotResolver
{
        
    /// <summary>
    /// 检测是否满足释放复生技能的条件
    /// </summary>
    /// <returns>返回值 >= 0 表示检测通过，即将调用Build方法；返回负值表示不满足条件</returns>
    public int Check()
    {
        // 查找25码内第一个已死亡、没有复活增益且有效的目标
        var 目标 = TargetMgr.Instance.EnemysIn25.FirstOrDefault(r => 
            r.Value.IsDead && 
            !r.Value.HasAura(全职业Buffs定义.通用Buffs.复活) && 
            r.Value.IsValid()
        ).Value;
        
        // 如果获取不到有效的技能ID，返回-100
        if (GetSpell() == 0)
            return -100;
        
        // 检查技能距离，如果超过距离返回-1（566表示超过距离）
        if (Core.Resolve<MemApiSpell>().GetActionInRangeOrLoS(GetSpell()) == 566)
            return -1;
        
        // 如果不在战斗中，返回-2
        if (!Core.Me.InCombat())
            return -2;
        
        // 如果魔力值不足2400，返回-3
        if (Core.Me.CurrentMp < 2400)
            return -3;
        
        // 检查技能是否准备就绪
        var spell = GetSpell().GetSpell();
        if (!Core.Resolve<MemApiSpell>().CheckActionChange(spell.Id).IsReady()) 
            return -4;
        
        // 如果没有有效的复活目标，返回-6
        if (目标 == null) 
            return -6;
        
        return -1;
    }

    /// <summary>
    /// 将复生技能加入技能队列
    /// </summary>
    /// <param name="slot">技能槽，用于添加技能</param>
    public void Build(Slot slot)
    {
        // 获取要释放的技能
        var spell = GetSpell().GetSpell();
        
        // 重新获取复活目标
        var 目标 = TargetMgr.Instance.EnemysIn25.FirstOrDefault(r => 
            r.Value.IsDead && 
            !r.Value.HasAura(全职业Buffs定义.通用Buffs.复活) && 
            r.Value.IsValid()
        ).Value;
        
        // 检查技能变化并更新技能
        spell = Core.Resolve<MemApiSpell>().CheckActionChange(spell.Id).GetSpell();
        
        // 如果技能为空则返回
        if (spell == null)
            return;
        
        // 如果是即刻咏唱技能，添加到技能槽
        if (GetSpell() == 远程魔法职业通用技能.即刻咏唱)
            slot.Add(spell);
        
        // 如果是复生技能，添加到技能槽并指定目标
        if (GetSpell() == 召唤师技能.复生)
            slot.Add(new Spell(召唤师技能.复生, 目标));
    }
    
    /// <summary>
    /// 确定当前应该使用的技能
    /// </summary>
    /// <returns>返回技能ID，0表示不需要使用任何技能</returns>
    public uint GetSpell()
    {
        // 计算小队中已死亡、未被复活且有效的目标数量
        var 小队死亡人数 = TargetMgr.Instance.EnemysIn25.Count(r => 
            r.Value.IsDead && 
            r.Value.IsInParty() && 
            !r.Value.HasAura(全职业Buffs定义.通用Buffs.复活) && 
            r.Value.IsValid()
        );
        
        // 如果有死亡队员，且启用了复活即刻设置，且自身没有即刻咏唱 buff，则返回即刻咏唱技能
        if (小队死亡人数 >= 1 && QT开关工具.获取开关状态(QTKey.复活即刻) && !Core.Me.HasAura(全职业Buffs定义.通用Buffs.即刻咏唱)) 
            return 远程魔法职业通用技能.即刻咏唱;
        
        // 如果有死亡队员，且启用了复活即刻设置，且自身有即刻咏唱 buff，则返回复生技能
        if (小队死亡人数 >= 1 && QT开关工具.获取开关状态(QTKey.复活即刻) && Core.Me.HasAura(全职业Buffs定义.通用Buffs.即刻咏唱)) 
            return 召唤师技能.复生;
        
        // 如果有死亡队员，且启用了拉人设置，则返回复生技能
        if (小队死亡人数 >= 1 && QT开关工具.获取开关状态(QTKey.拉人)) 
            return 召唤师技能.复生;
        
        // 不满足任何条件，返回0
        return 0;
    }
}