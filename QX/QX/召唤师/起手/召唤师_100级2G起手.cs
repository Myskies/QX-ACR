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
/// 召唤师100级2G起手序列实现类
/// 实现了IOpener（起手）、ISlotSequence（技能序列）和IScript（脚本）接口
/// 负责定义100级召唤师在战斗开始时的2G（2 globals）起手技能释放流程
/// 2G起手是一种比标准起手提前两个GCD（全球冷却时间）的进阶起手方式，
/// 适用于追求极限输出的高端玩家，需要更精准的时机把控
/// </summary>
public class 召唤师_100级2G起手 : IOpener, ISlotSequence, IScript
{
    /// <summary>
    /// 检查2G起手序列是否可以开始执行
    /// 该方法在战斗即将开始时被框架调用，用于验证起手条件
    /// </summary>
    /// <returns>
    /// 0表示满足所有条件，可以开始起手
    /// -5表示战斗已开始超过5毫秒，不符合起手时机（起手必须在战斗开始瞬间执行）
    /// -1表示玩家等级低于66级，不满足起手要求（关键技能未解锁）
    /// -100表示未开启爆发模式（在设置中关闭了爆发）
    /// -101表示未启用起手序列设置（在设置中未勾选起手序列）
    /// </returns>
    public int StartCheck()
    {
        // 战斗已开始超过5毫秒，不执行起手
        // 确保起手序列在战斗开始的第一时间执行，超过这个时间点则放弃起手
        if (AI.Instance.BattleData.CurrBattleTimeInMs > 5L)
            return -5;
        
        // 等级低于66级，不执行起手
        // 66级是解锁关键技能的等级，低于此等级无法完成完整起手流程
        if (((ICharacter)Core.Me).Level < (byte)66)
            return -1;
        
        // 未开启爆发模式，不执行起手
        // 爆发模式是起手序列的前提条件，需在设置中手动开启
        if (!QT开关工具.获取开关状态("爆发"))
            return -100;
        
        // 未启用起手序列设置，不执行起手
        // 检查是否在设置中启用了起手序列功能
        return !QT开关工具.获取开关状态("起手序列") ? -101 : 0;
    }

    /// <summary>
    /// 检查2G起手序列是否应该停止执行
    /// 该方法在起手序列执行过程中被定期调用
    /// </summary>
    /// <param name="index">当前执行到的步骤索引（从0开始）</param>
    /// <returns>始终返回-1，表示起手序列一旦开始就不会中途停止，确保完整执行</returns>
    public int StopCheck(int index) => -1;

    /// <summary>
    /// 2G起手技能序列列表
    /// 存储了2G起手过程中需要按顺序执行的所有技能步骤
    /// 采用延迟初始化（Lazy Initialization）方式，使用空合并运算符（??）确保每个步骤只在首次使用时初始化
    /// 这种方式可以提高性能，避免不必要的初始化操作
    /// </summary>
    public List<Action<Slot>> Sequence { get; } = new List<Action<Slot>>()
    {
        // 步骤0：初始技能（元素召唤预备）
        // 延迟初始化Step0委托，首次使用时才创建实例
        //召唤师_100级2G起手.<>O.<0>__Step0 ?? (召唤师_100级2G起手.<>O.<0>__Step0 = new Action<Slot>(召唤师_100级2G起手.Step0)),
        
        // 步骤1：龙神召唤就绪（延迟初始化）
        //召唤师_100级2G起手.<>O.<1>__Step1 ?? (召唤师_100级2G起手.<>O.<1>__Step1 = new Action<Slot>(召唤师_100级2G起手.Step1)),
        
        // 步骤2：使用爆发药（延迟初始化）
        //召唤师_100级2G起手.<>O.<2>__Step2 ?? (召唤师_100级2G起手.<>O.<2>__Step2 = new Action<Slot>(召唤师_100级2G起手.Step2)),
        
        // 步骤3：宝石兽召唤与日神召唤序列（延迟初始化）
        //召唤师_100级2G起手.<>O.<3>__Step3 ?? (召唤师_100级2G起手.<>O.<3>__Step3 = new Action<Slot>(召唤师_100级2G起手.Step3))
    };

    /// <summary>
    /// 2G起手步骤0：初始技能释放
    /// 执行元素召唤预备并记录进入2G起手序列的日志
    /// 这是2G起手的第一个技能，标志着起手序列正式开始
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能到技能队列</param>
    private static void Step0(Slot slot)
    {
        LogHelper.Print("进入2G起手序列"); // 输出日志，标记进入2G起手流程，便于调试和监控
        slot.Add(new Spell(3579U, (SpellTargetType)0)); // 添加元素召唤预备技能（技能ID：3579U，目标类型：0-自身）
    }

    /// <summary>
    /// 2G起手步骤1：释放龙神召唤就绪技能
    /// 为后续召唤龙神做准备，是2G起手序列中的关键 buff 技能
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step1(Slot slot) => 
        slot.Add(new Spell(36992U, (SpellTargetType)0)); // 添加龙神召唤就绪技能（技能ID：36992U，目标类型：0-自身）

    /// <summary>
    /// 2G起手步骤2：使用爆发药（如果已启用该设置）
    /// 在最佳时机使用爆发药可以最大化输出增益
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step2(Slot slot)
    {
        if (!QT开关工具.获取开关状态("爆发药")) // 检查是否在设置中启用了自动使用爆发药
            return;
        slot.Add(Spell.CreatePotion()); // 添加爆发药使用动作到技能队列
    }

    /// <summary>
    /// 2G起手步骤3：召唤宝石兽并连续释放两次日神召唤技能
    /// 这是2G起手特有的技能顺序，与标准起手相比减少了一次日神召唤，
    /// 是为了适应提前两个GCD开始起手的节奏调整
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step3(Slot slot)
    {
        slot.Add(new Spell(25801U, (SpellTargetType)0)); // 召唤宝石兽（技能ID：25801U，目标类型：0-自身）
        slot.Add(new Spell(36994U, (SpellTargetType)0)); // 第一次日神召唤（技能ID：36994U，目标类型：0-自身）
        slot.Add(new Spell(36994U, (SpellTargetType)0)); // 第二次日神召唤（技能ID：36994U，目标类型：0-自身）
    }

    /// <summary>
    /// 2G起手序列完成后要执行的动作
    /// 可以通过外部赋值来设置自定义的完成后处理逻辑，
    /// 例如切换到常规战斗循环、执行特定技能等
    /// </summary>
    public Action CompeltedAction { get; set; }

    /// <summary>
    /// 初始化倒计时处理器
    /// 设置战斗开始前的准备动作和相关设置，确保起手前的状态正确
    /// 该方法在战斗倒计时阶段被调用
    /// </summary>
    /// <param name="countDownHandler">倒计时处理器对象，用于添加倒计时动作</param>
    public void InitCountDown(CountDownHandler countDownHandler)
    {
        // 启用起手序列和灼热龙鸟设置
        // 确保在倒计时阶段就正确配置相关战斗参数
        QT开关工具.设置开关状态("起手序列", true);
        QT开关工具.设置开关状态("灼热龙鸟", true);
        
        // 在倒计时剩余1500毫秒（1.5秒）时，执行元素召唤预备技能
        // 这个时间点的选择是为了确保技能刚好在战斗开始时生效，最大化输出窗口
        countDownHandler.AddAction(1500, 3579U, (SpellTargetType)0);
    }
}
    