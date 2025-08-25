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
/// 召唤师100级起手序列实现类
/// 实现了IOpener（起手）、ISlotSequence（技能序列）和IScript（脚本）接口
/// 负责定义100级召唤师在战斗开始时的标准技能释放流程
/// </summary>
public class 召唤师_100级起手 : IOpener, ISlotSequence, IScript
{
    /// <summary>
    /// 检查起手序列是否可以开始执行
    /// </summary>
    /// <returns>
    /// 0表示满足所有条件，可以开始起手
    /// -5表示战斗已开始超过5毫秒，不符合起手时机
    /// -1表示玩家等级低于66级，不满足起手要求
    /// -100表示未开启爆发模式
    /// -101表示未启用起手序列设置
    /// </returns>
    public int StartCheck()
    {
        // 战斗已开始超过5毫秒，不执行起手（确保在战斗开始瞬间执行）
        if (AI.Instance.BattleData.CurrBattleTimeInMs > 5L)
            return -5;
        
        // 等级低于66级，不执行起手（某些技能可能未解锁）
        if (((ICharacter)Core.Me).Level < (byte)66)
            return -1;
        
        // 未开启爆发模式，不执行起手
        if (!QT开关工具.获取开关状态("爆发"))
            return -100;
        
        // 未启用起手序列设置，不执行起手
        return !QT开关工具.获取开关状态("起手序列") ? -101 : 0;
    }

    /// <summary>
    /// 检查起手序列是否应该停止执行
    /// </summary>
    /// <param name="index">当前执行到的步骤索引</param>
    /// <returns>始终返回-1，表示起手序列一旦开始就不会中途停止</returns>
    public int StopCheck(int index) => -1;

    /// <summary>
    /// 起手技能序列列表
    /// 存储了起手过程中需要按顺序执行的所有技能步骤
    /// 采用延迟初始化方式，确保步骤只在需要时创建
    /// </summary>
    public List<Action<Slot>> Sequence { get; } = new List<Action<Slot>>()
    {
        // 步骤0：初始技能（召唤宝石兽）
        new Action<Slot>(召唤师_100级起手.Step0),
        // 步骤1：龙神召唤就绪（使用空合并运算符确保只初始化一次）
       // 召唤师_100级起手.<>O.<1>__Step1 ?? (召唤师_100级起手.<>O.<1>__Step1 = new Action<Slot>(召唤师_100级起手.Step1)),
        // 步骤2：使用爆发药（延迟初始化）
        //召唤师_100级起手.<>O.<2>__Step2 ?? (召唤师_100级起手.<>O.<2>__Step2 = new Action<Slot>(召唤师_100级起手.Step2)),
        // 步骤3：日神召唤序列（延迟初始化）
       // 召唤师_100级起手.<>O.<3>__Step3 ?? (召唤师_100级起手.<>O.<3>__Step3 = new Action<Slot>(召唤师_100级起手.Step3))
    };

    /// <summary>
    /// 起手步骤0：初始技能释放
    /// 召唤宝石兽并记录起手序列开始日志
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step0(Slot slot)
    {
        LogHelper.Print("进入0G起手序列"); // 输出日志，标记进入0G起手流程
        slot.Add(new Spell(25801U, (SpellTargetType)1)); // 添加召唤宝石兽技能（技能ID：25801U，目标类型：1-敌对目标）
    }

    /// <summary>
    /// 起手步骤1：释放龙神召唤就绪技能
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step1(Slot slot) => 
        slot.Add(new Spell(36992U, (SpellTargetType)0)); // 添加龙神召唤就绪技能（技能ID：36992U，目标类型：0-自身）

    /// <summary>
    /// 起手步骤2：使用爆发药（如果已启用该设置）
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step2(Slot slot)
    {
        if (!QT开关工具.获取开关状态("爆发药")) // 检查是否启用了爆发药设置
            return;
        slot.Add(Spell.CreatePotion()); // 添加爆发药使用动作
    }

    /// <summary>
    /// 起手步骤3：连续释放三次日神召唤技能
    /// </summary>
    /// <param name="slot">技能槽对象，用于添加要执行的技能</param>
    private static void Step3(Slot slot)
    {
        slot.Add(new Spell(36994U, (SpellTargetType)0)); // 第一次日神召唤
        slot.Add(new Spell(36994U, (SpellTargetType)0)); // 第二次日神召唤
        slot.Add(new Spell(36994U, (SpellTargetType)0)); // 第三次日神召唤
    }

    /// <summary>
    /// 起手序列完成后要执行的动作
    /// 可以通过外部赋值来设置自定义的完成后处理逻辑
    /// </summary>
    public Action CompeltedAction { get; set; }

    /// <summary>
    /// 初始化倒计时处理器
    /// 设置战斗开始前的准备动作和相关设置
    /// </summary>
    /// <param name="countDownHandler">倒计时处理器对象，用于添加倒计时动作</param>
    public void InitCountDown(CountDownHandler countDownHandler)
    {
        // 启用起手序列和灼热龙鸟设置
        QT开关工具.设置开关状态("起手序列", true);
        QT开关工具.设置开关状态("灼热龙鸟", true);
        
        // 在倒计时剩余1500毫秒（1.5秒）时，执行元素召唤预备技能
        countDownHandler.AddAction(1500, 3579U, (SpellTargetType)0);
    }
}
    