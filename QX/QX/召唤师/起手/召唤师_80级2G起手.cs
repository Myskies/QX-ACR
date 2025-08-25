using AEAssist;
using AEAssist.CombatRoutine;
using AEAssist.CombatRoutine.Module;
using AEAssist.CombatRoutine.Module.Opener;
using AEAssist.DynamicComplie;
using AEAssist.Helper;
using Dalamud.Game.ClientState.Objects.Types;
using System;
using System.Collections.Generic;


namespace QX.召唤师.起手;

/// <summary>
/// 召唤师80级2G起手序列实现类
/// 实现了IOpener（起手）、ISlotSequence（技能序列）和IScript（脚本）接口
/// 负责定义80级召唤师在战斗开始时的2G（2 globals）进阶起手技能释放流程
/// 2G起手是比标准起手提前两个GCD（全球冷却时间）的高端起手方式，
/// 适用于80级版本，与100级版本的技能机制存在差异
/// </summary>
public class 召唤师_80级2G起手 : IOpener, ISlotSequence, IScript
{
    /// <summary>
    /// 检查80级2G起手序列是否可以开始执行
    /// 该方法在战斗即将开始时被框架调用，验证起手条件是否满足
    /// </summary>
    /// <returns>
    /// 0表示满足所有条件，可以开始起手
    /// -5表示战斗已开始超过5毫秒，错过最佳起手机会
    /// -1表示玩家等级低于66级，关键技能未解锁
    /// -100表示未开启爆发模式（需在设置中启用）
    /// -101表示未启用起手序列功能（需在设置中勾选）
    /// </returns>
    public int StartCheck()
    {
        // 战斗已开始超过5毫秒，不执行起手
        // 2G起手对时机要求极高，必须在战斗开始瞬间执行才能发挥效果
        if (AI.Instance.BattleData.CurrBattleTimeInMs > 5L)
            return -5;
        
        // 等级低于66级，不执行起手
        // 66级是80级版本中解锁关键技能的等级，低于此等级无法完成2G起手流程
        if (((ICharacter)Core.Me).Level < (byte)66)
            return -1;
        
        // 未开启爆发模式，不执行起手
        // 爆发模式是启用进阶起手序列的前提条件
        if (!QT开关工具.获取开关状态("爆发"))
            return -100;
        
        // 未启用起手序列设置，不执行起手
        // 检查用户是否在设置中启用了起手序列功能
        return !QT开关工具.获取开关状态("起手序列") ? -101 : 0;
    }

    /// <summary>
    /// 检查起手序列是否应该停止执行
    /// 该方法在起手过程中被定期调用
    /// </summary>
    /// <param name="index">当前执行到的步骤索引（从0开始）</param>
    /// <returns>始终返回-1，表示起手序列一旦开始将完整执行，不中途终止</returns>
    public int StopCheck(int index) => -1;

    /// <summary>
    /// 80级2G起手技能序列列表
    /// 存储了按顺序执行的所有起手技能步骤
    /// 采用延迟初始化（Lazy Initialization）策略，使用空合并运算符确保每个步骤仅在首次使用时初始化
    /// 这种方式可优化性能，避免不必要的资源消耗
    /// </summary>
    public List<Action<Slot>> Sequence { get; } = new List<Action<Slot>>()
    {
        // 步骤0：初始技能释放（延迟初始化）
        //召唤师_80级2G起手.<>O<0>__Step0 ?? (召唤师_80级2G起手.<>O.<0>__Step0, = new Action<Slot>(召唤师_80级2G起手.Step0)),
        //召唤师_80级2G起手.<>O.<2>__Step2 ?? (召唤师_80级2G起手.<>O.<2>__Step2 = new Action<Slot>(召唤师_80级2G起手.Step2)),
    
        // 步骤1：龙神召唤技能（延迟初始化）
        //召唤师_80级2G起手.<>O.<1>__Step1 ?? (召唤师_80级2G起手.<>O.<1>__Step1 = new Action<Slot>(召唤师_80级2G起手.Step1)),
    
        // 步骤2：爆发药使用（延迟初始化）
        //Action.__Step2 ?? (召唤师_80级2G起手.<>O.<2>__Step2 = new Action<Slot>(召唤师_80级2G起手.Step2)),
    
        // 步骤3：宝石兽召唤与龙神技能序列（延迟初始化）
        //召唤师_80级2G起手.<>O.<3>__Step3 ?? (召唤师_80级2G起手.<>O.<3>__Step3 = new Action<Slot>(召唤师_80级2G起手.Step3))
    };


    /// <summary>
    /// 80级2G起手步骤0：初始技能释放
    /// 执行元素召唤预备并记录进入2G起手序列的日志
    /// 这是2G起手序列的第一个技能，比标准起手提前启动
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能到队列</param>
    private static void Step0(Slot slot)
    {
        LogHelper.Print("进入2G起手序列"); // 输出日志，标记起手开始，便于调试和监控
        slot.Add(new Spell(3579U, (SpellTargetType)0)); // 添加元素召唤预备技能（技能ID：3579U，目标类型：0-自身）
    }

    /// <summary>
    /// 80级2G起手步骤1：释放龙神召唤技能
    /// 召唤龙神参与战斗，是80级召唤师的核心爆发技能
    /// 在2G起手序列中，该技能的释放时机比标准起手提前
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step1(Slot slot) => 
        slot.Add(new Spell(7427U, (SpellTargetType)0)); // 添加龙神召唤技能（技能ID：7427U，目标类型：0-自身）

    /// <summary>
    /// 80级2G起手步骤2：使用爆发药（如果已启用该设置）
    /// 在爆发阶段使用爆发药可最大化输出增益，提升整体伤害
    /// 2G起手的爆发药使用时机与标准起手不同，需配合提前的技能节奏
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step2(Slot slot)
    {
        if (!QT开关工具.获取开关状态("爆发药")) // 检查是否在设置中启用了自动使用爆发药
            return;
        slot.Add(Spell.CreatePotion()); // 添加爆发药使用动作到技能队列
    }

    /// <summary>
    /// 80级2G起手步骤3：召唤宝石兽并释放两次龙神技能
    /// 这是80级2G起手特有的技能组合，比标准起手少一次龙神技能，
    /// 以适应提前两个GCD开始的起手节奏
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step3(Slot slot)
    {
        slot.Add(new Spell(25801U, (SpellTargetType)0)); // 召唤宝石兽（技能ID：25801U，目标类型：0-自身）
        slot.Add(new Spell(25820U, (SpellTargetType)0)); // 第一次龙神技能（技能ID：25820U，目标类型：0-自身）
        slot.Add(new Spell(25820U, (SpellTargetType)0)); // 第二次龙神技能（技能ID：25820U，目标类型：0-自身）
    }

    /// <summary>
    /// 起手序列完成后要执行的动作
    /// 可通过外部赋值自定义完成后处理逻辑，如切换到常规战斗循环
    /// </summary>
    public Action CompeltedAction { get; set; }

    /// <summary>
    /// 初始化倒计时处理器
    /// 配置战斗开始前的准备动作和相关设置，确保起手前状态正确
    /// 该方法在战斗倒计时阶段被框架调用
    /// </summary>
    /// <param name="countDownHandler">倒计时处理器对象，用于添加倒计时动作</param>
    public void InitCountDown(CountDownHandler countDownHandler)
    {
        // 启用起手序列和灼热龙鸟设置
        // 确保在倒计时阶段正确配置战斗参数，适应2G起手的节奏
        QT开关工具.设置开关状态("起手序列", true);
        QT开关工具.设置开关状态("灼热龙鸟", true);
        
        // 在倒计时剩余1500毫秒（1.5秒）时，执行元素召唤预备技能
        // 该时间点选择是为了确保技能在战斗开始时刚好生效，配合2G起手的提前节奏
        countDownHandler.AddAction(1500, 3579U, (SpellTargetType)0);
    }
}
    