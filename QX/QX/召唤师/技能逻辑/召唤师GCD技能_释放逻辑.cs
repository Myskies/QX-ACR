using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.Define;
using AEAssist.Extension;
using AEAssist.Helper;
using AEAssist.JobApi;
using AEAssist.MemoryApi;
using Dalamud.Game.ClientState.Objects.Types;



namespace QX.召唤师.技能逻辑;

/// 召唤师的基础GCD（公共冷却时间）技能解析器
/// 负责根据战斗状态判断并选择最合适的GCD技能释放
public class 召唤师GCD技能_释放逻辑 : ISlotResolver
{
    /// 检查技能释放条件并返回优先级
    /// 数值越高，技能优先级越高；负值表示无法释放
    /// <returns>技能优先级数值</returns>
    public int Check()
    {
        // 无可用技能时返回低优先级
        if (this.GetSpell() == 0U)
            return -100;
        
        // 未开启移动输出且正在移动时，禁止释放技能
        if (!QT开关工具.获取开关状态("移动输出") && LocalPlayerExtension.IsMoving(Core.Me))
            return -101;
        
        // 目标不可见或不在技能范围内，禁止释放
        if (辅助类.检查目标是否在技能范围内(this.GetSpell()))
            return -102;
        
        // 技能不在射程内或无视野，禁止释放
        if (Core.Resolve<MemApiSpell>().GetActionInRangeOrLoS(this.GetSpell()) == 566U)
            return -1;
        
        // 检查技能是否就绪（包括技能替换后的状态）
        Spell 技能 = SpellHelper.GetSpell(this.GetSpell());
        if (!SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(Core.Resolve<MemApiSpell>().CheckActionChange(技能.Id))))
            return -4;
        
        // 满足AOE条件（敌人≥3且开启AOE）时返回较高优先级（1），否则返回基础优先级（0）
        return TargetHelper.GetNearbyEnemyCount(GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me), 25, 5) >= 3 
            && Core.Me.Level >=26 && QT开关工具.获取开关状态("AOE") ? 1 : 0;
    }
    
    /// 构建技能释放序列，将选中的技能添加到技能存储容器中
    /// <param name="slot">用于存储待释放技能的容器</param>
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

    
    /// 根据当前战斗状态选择最合适的技能
    /// 包含召唤兽状态、目标数量、玩家状态等多维度判断
    /// <returns>选中的技能ID，0表示无可用技能</returns>
    public uint GetSpell()
    {
        // 获取上一个连击技能的ID
        int 上一个连击技能ID = (int)Core.Resolve<MemApiSpell>().GetLastComboSpellId();
        
        // 检查星极超流是否已替换为深红强袭，且在攻击距离内
        if (Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.星极超流).Id) == 召唤师技能.深红强袭
            && 召唤师辅助类.攻击距离内(召唤师技能.深红强袭))
            return 召唤师技能.深红强袭;
        
        // 召唤兽状态与次数检测相关变量
        int 火神状态次数 = !召唤师辅助类.火神状态 ? 0 : (召唤师辅助类.次数检测() ? 1 : 0);
        bool 土神状态且次数满足 = 召唤师辅助类.土神状态 && 召唤师辅助类.次数检测();
        bool 风神状态且次数满足 = 召唤师辅助类.风神状态 && 召唤师辅助类.次数检测();
        int 土神状态次数 = 土神状态且次数满足 ? 1 : 0;
        bool 三神状态次数均不满足 = (火神状态次数 | 土神状态次数 | (风神状态且次数满足 ? 1 : 0)) == 0;
        bool 龙神或凤凰可召唤 = SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.龙神召唤)) 
            || SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.不死鸟召唤));
        bool 处于龙神日神凤凰状态 = 召唤师辅助类.龙神状态 || 召唤师辅助类.日神状态 || 召唤师辅助类.凤凰状态;
        bool 玩家正在移动 = LocalPlayerExtension.IsMoving(Core.Me);
        byte 元素调和值 = Core.Resolve<JobApi_Summoner>().Attunement;
        bool 拥有即刻咏唱Buff = GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.即刻咏唱, 0);
        
        // 召唤兽计时器结束，且三神状态次数不满足或龙神/凤凰可召唤时的处理
        if (Core.Resolve<JobApi_Summoner>().SummonTimerRemaining <= 0 && 三神状态次数均不满足 | 龙神或凤凰可召唤)
        {
            // 无召唤兽、有目标、开启"保持宝石兽"且不移动时，召唤宝石兽
            if (!Core.Resolve<JobApi_Summoner>().HasPet 
                && GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me) != null 
                && QT开关工具.获取开关状态("保持宝石兽") 
                && !玩家正在移动)
                return 召唤师技能.宝石兽召唤;
            
            // 龙神召唤就绪且开启爆发时，召唤烈日龙神
            if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.烈日龙神召唤)) 
                && 召唤师辅助类.烈日龙神就绪 
                && QT开关工具.获取开关状态("爆发"))
                return 召唤师技能.烈日龙神召唤;
            
            // 凤凰召唤就绪且开启爆发时，召唤凤凰
            if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.不死鸟召唤)) 
                && 召唤师辅助类.凤凰就绪 
                && QT开关工具.获取开关状态("爆发"))
                return 召唤师技能.不死鸟召唤;
            
            // 龙神召唤就绪且开启爆发时，召唤龙神
            if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.龙神召唤)) 
                && 召唤师辅助类.龙神就绪 
                && QT开关工具.获取开关状态("爆发"))
                return 召唤师技能.龙神召唤;
            
            // 未开启三神召唤时，使用基础技能毁灭
            if (!QT开关工具.获取开关状态("三神召唤"))
                return 召唤师技能.毁灭;
            
            // 按"土火风"顺序召唤三神
            if (QT开关工具.获取开关状态("土火风"))
            {
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.黄宝石召唤)) && 召唤师辅助类.土神就绪)
                    return 召唤师技能.黄宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.红宝石召唤)) && 召唤师辅助类.火神就绪)
                    return 召唤师技能.红宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.绿宝石召唤)) && 召唤师辅助类.风神就绪)
                    return 召唤师技能.绿宝石召唤;
            }
            
            // 按"火土风"顺序召唤三神
            if (QT开关工具.获取开关状态("火土风"))
            {
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.红宝石召唤)) && 召唤师辅助类.火神就绪)
                    return 召唤师技能.红宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.黄宝石召唤)) && 召唤师辅助类.土神就绪)
                    return 召唤师技能.黄宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.绿宝石召唤)) && 召唤师辅助类.风神就绪)
                    return 召唤师技能.绿宝石召唤;
            }
            
            // 按"土风火"顺序召唤三神
            if (QT开关工具.获取开关状态("土风火"))
            {
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.黄宝石召唤)) && 召唤师辅助类.土神就绪)
                    return 召唤师技能.黄宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.绿宝石召唤)) && 召唤师辅助类.风神就绪)
                    return 召唤师技能.绿宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.红宝石召唤)) && 召唤师辅助类.火神就绪)
                    return 召唤师技能.红宝石召唤;
            }
            
            // 按"火风土"顺序召唤三神
            if (QT开关工具.获取开关状态("火风土"))
            {
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.红宝石召唤)) && 召唤师辅助类.火神就绪)
                    return 召唤师技能.红宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.绿宝石召唤)) && 召唤师辅助类.风神就绪)
                    return 召唤师技能.绿宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.黄宝石召唤)) && 召唤师辅助类.土神就绪)
                    return 召唤师技能.黄宝石召唤;
            }
            
            // 按"风火土"顺序召唤三神
            if (QT开关工具.获取开关状态("风火土"))
            {
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.绿宝石召唤)) && 召唤师辅助类.风神就绪)
                    return 召唤师技能.绿宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.红宝石召唤)) && 召唤师辅助类.火神就绪)
                    return 召唤师技能.红宝石召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.黄宝石召唤)) && 召唤师辅助类.土神就绪)
                    return 召唤师技能.黄宝石召唤;
            }
            
            // 按"风土火"顺序召唤三神
            if (QT开关工具.获取开关状态("风土火"))
            {
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.绿宝石召唤)) && 召唤师辅助类.风神就绪)
                    return 召唤师技能.风神召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.黄宝石召唤)) && 召唤师辅助类.土神就绪)
                    return 召唤师技能.土神召唤;
                if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.红宝石召唤)) && 召唤师辅助类.火神就绪)
                    return 召唤师技能.火神召唤;
            }
        }
        
        // 获取附近敌人数量（用于判断是否使用AOE技能）
        int 附近敌人数量 = TargetHelper.GetNearbyEnemyCount(GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me), 25, 5);
        bool 处于土神或风神状态 = 召唤师辅助类.土神状态 || 召唤师辅助类.风神状态;
        bool 处于三神状态 = 召唤师辅助类.土神状态 || 召唤师辅助类.风神状态 || 召唤师辅助类.火神状态;
        // AOE技能选择逻辑（敌人≥3且开启AOE模式且自身等级大于26
        if (附近敌人数量 >= 3 && QT开关工具.获取开关状态("AOE") && Core.Me.Level >= 26)
        {
            // 龙神/日神/凤凰状态下使用三重灾祸
            if (处于龙神日神凤凰状态)
                return 召唤师技能.三重灾祸;
            
            // 土神/风神状态（有调和值）或火神状态（有调和值且不移动）时使用宝石辉
            if (处于土神或风神状态 && Core.Resolve<JobApi_Summoner>().HasPet && 元素调和值 > (byte)0 
                || 召唤师辅助类.火神状态 && Core.Resolve<JobApi_Summoner>().HasPet 
                && 元素调和值 > (byte)0 && !LocalPlayerExtension.IsMoving(Core.Me))
                return 召唤师技能.宝石辉;
            
            // 处于预备状态时使用星极超流
            if (召唤师辅助类.各种预备())
                return 召唤师技能.星极超流;
            
            // 无毁绝预备Buff且不移动时使用迸裂
            if (!GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.毁绝预备, 0) && !LocalPlayerExtension.IsMoving(Core.Me))
                return 召唤师技能.迸裂;
        }
        
        // 已有召唤兽时的技能选择逻辑
        if (Core.Resolve<JobApi_Summoner>().HasPet)
        {
            // 火神状态下的技能选择
            if (召唤师辅助类.火神状态)
            {
                IBattleChara 当前目标 = GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me);
                // 计算目标距离（包含碰撞体积）
                float? 目标距离 = 当前目标 != null ? 
                    new float?(GameObjectExtension.Distance((IGameObject)当前目标, (IGameObject)Core.Me, (DistanceMode)7)) : 
                    new float?();
                float 自身碰撞体积 = ((IGameObject)Core.Me).HitboxRadius;
                float? 实际距离 = 目标距离.HasValue ? 
                    new float?(目标距离.GetValueOrDefault() + 自身碰撞体积) : 
                    new float?();
                float 零距离阈值 = 0.0f;
                bool 目标在零距离内 = (double)实际距离.GetValueOrDefault() <= (double)零距离阈值 & 实际距离.HasValue;
                
                // "读冲读"模式下的技能选择
                if (QT开关工具.获取开关状态("读冲读"))
                {
                    if (元素调和值 == (byte)9 && !玩家正在移动 && QT开关工具.获取开关状态("宝石耀") 
                        || 元素调和值 == (byte)9 && GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.通用Buffs.即刻咏唱, 0) 
                        && QT开关工具.获取开关状态("宝石耀"))
                        return 召唤师技能.宝石耀;
                    
                    if (元素调和值 == (byte)5 && 召唤师辅助类.各种预备() && !玩家正在移动 && QT开关工具.获取开关状态("火神冲"))
                        return 召唤师技能.星极超流;
                    
                    if (元素调和值 == (byte)5 && !召唤师辅助类.各种预备() && !玩家正在移动 
                        || 元素调和值 == (byte)5 && !QT开关工具.获取开关状态("火神冲") && !玩家正在移动 
                        || 元素调和值 == (byte)5 & 玩家正在移动 & 拥有即刻咏唱Buff)
                        return 召唤师技能.宝石耀;
                }
                
                // "先读条"模式下的技能选择
                if (QT开关工具.获取开关状态("先读条"))
                {
                    if (元素调和值 > (byte)0 & 拥有即刻咏唱Buff && QT开关工具.获取开关状态("宝石耀"))
                        return 召唤师技能.宝石耀;
                    
                    if (元素调和值 == (byte)0 && 召唤师辅助类.各种预备() && !玩家正在移动 && QT开关工具.获取开关状态("火神冲"))
                        return 召唤师技能.星极超流;
                    
                    if (元素调和值 > (byte)0 && !玩家正在移动 && QT开关工具.获取开关状态("宝石耀"))
                        return 召唤师技能.宝石耀;
                }
                
                // "冲读读"模式下的技能选择
                if (QT开关工具.获取开关状态("冲读读"))
                {
                    if (元素调和值 == (byte)9 && 召唤师辅助类.各种预备() && QT开关工具.获取开关状态("火神冲"))
                        return 召唤师技能.星极超流;
                    
                    if (元素调和值 > (byte)0 && !玩家正在移动 && QT开关工具.获取开关状态("宝石耀") 
                        || 元素调和值 > (byte)0 & 玩家正在移动 & 拥有即刻咏唱Buff && QT开关工具.获取开关状态("宝石耀"))
                        return 召唤师技能.宝石耀;
                }
                
                // 智能火神冲逻辑（满足预备状态、智能火神冲开启、目标在零距离内）
                if (((!召唤师辅助类.各种预备() ? 0 : (QT开关工具.获取开关状态("智能火神冲") ? 1 : 0)) & (目标在零距离内 ? 1 : 0)) != 0)
                    return 召唤师技能.星极超流;
                
                // 检查星极超流是否已替换为绿宝石灾变，且满足释放条件
                if (元素调和值 == (byte)0 
                    && Core.Resolve<MemApiSpell>().CheckActionChange(SpellHelper.GetSpell(召唤师技能.星极超流).Id) == 召唤师技能.绿宝石灾变 
                    && 召唤师辅助类.攻击距离内(召唤师技能.绿宝石灾变) 
                    && QT开关工具.获取开关状态("火神冲") && !玩家正在移动)
                    return 召唤师技能.绿宝石灾变;
            }
            
            // 土神状态且有调和值时使用宝石耀
            if (召唤师辅助类.土神状态 && 元素调和值 > (byte)0)
                return 召唤师技能.宝石耀;
            
            // 风神状态下的技能选择
            if (召唤师辅助类.风神状态)
            {
                if (QT开关工具.获取开关状态("读冲读") || QT开关工具.获取开关状态("先读条") || QT开关工具.获取开关状态("风神即刻"))
                {
                    if (召唤师辅助类.各种预备() && !玩家正在移动 
                        || 召唤师辅助类.各种预备() && GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.通用Buffs.即刻咏唱, 0))
                        return 召唤师技能.星极超流;
                    
                    if (元素调和值 > (byte)0 && QT开关工具.获取开关状态("宝石耀"))
                        return 召唤师技能.宝石耀;
                }
                
                if (QT开关工具.获取开关状态("冲读读"))
                {
                    if (元素调和值 > (byte)0 && QT开关工具.获取开关状态("宝石耀"))
                        return 召唤师技能.宝石耀;
                    
                    if (召唤师辅助类.各种预备() && !玩家正在移动 
                        || 召唤师辅助类.各种预备() && GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.通用Buffs.即刻咏唱, 0))
                        return 召唤师技能.星极超流;
                }
            }
        }
        
        // 毁绝技能释放逻辑（根据毁绝预备Buff和三神毁绝设置判断）
        int 毁绝释放条件 = !GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.毁绝预备, 0) 
            || 召唤师辅助类.龙神状态 || 召唤师辅助类.凤凰状态 
            || 召唤师辅助类.日神状态 || 召唤师辅助类.风神状态 ? 0 : 
            (!QT开关工具.获取开关状态("三神毁绝") ? 1 : 0);
        
        if (GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.毁绝预备, 0) 
            && !召唤师辅助类.龙神状态 && !召唤师辅助类.凤凰状态 
            && !召唤师辅助类.日神状态 && !召唤师辅助类.风神状态 
            && !QT开关工具.获取开关状态("三神毁绝") && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.毁绝)) 
            || GameObjectExtension.HasAura((IBattleChara)Core.Me, 全职业Buffs定义.召唤师Buffs.毁绝预备, 0) 
            && !召唤师辅助类.龙神状态 && !召唤师辅助类.凤凰状态 
            && !召唤师辅助类.日神状态 && QT开关工具.获取开关状态("三神毁绝") 
            && SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(召唤师技能.毁绝)))
            return 召唤师技能.毁绝;
        if (SpellExtension.IsReadyWithCanCast(SpellHelper.GetSpell(Core.Resolve<MemApiSpell>().CheckActionChange(召唤师技能.以太蓄能))))
            return 召唤师技能.以太蓄能;
        // 默认技能选择：不移动或处于龙神/日神/凤凰状态时使用毁灭，否则无技能可用
        return !玩家正在移动 || 处于龙神日神凤凰状态 ? 召唤师技能.毁灭 : 0U;
        
    }
}
    