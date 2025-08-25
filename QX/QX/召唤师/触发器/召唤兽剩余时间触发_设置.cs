using AEAssist;
using AEAssist.CombatRoutine.Trigger;
using AEAssist.GUI;
using AEAssist.JobApi;

namespace QX.召唤师.触发器;

/// <summary>
/// 召唤兽在场时间触发条件类
/// 用于检测召唤兽剩余在场时间是否达到设定值
/// </summary>
public class 召唤兽剩余时间触发_设置 : ITriggerCond, ITriggerBase
{
    /// <summary>
    /// 触发条件的召唤兽剩余在场时间（秒）
    /// </summary>
    [LabelName("召唤量谱_召唤兽在场时间")]
    public int 触发剩余时间 { get; set; }

    /// <summary>
    /// 显示名称
    /// </summary>
    public string DisplayName { get; } = "召唤/检测量谱-召唤兽在场时间";

    /// <summary>
    /// 备注信息
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 绘制UI界面（空实现）
    /// </summary>
    /// <returns>始终返回false，表示无UI绘制</returns>
    public bool Draw() => false;

    /// <summary>
    /// 获取当前召唤兽的剩余在场时间
    /// </summary>
    /// <returns>召唤兽剩余在场时间（秒）</returns>
    public static int 获取召唤兽剩余在场时间() => Core.Resolve<JobApi_Summoner>().SummonTimerRemaining;

    /// <summary>
    /// 处理触发条件检测
    /// </summary>
    /// <param name="triggerCondParams">触发条件参数</param>
    /// <returns>当召唤兽剩余时间等于设定的触发时间时返回true，否则返回false</returns>
    public bool Handle(ITriggerCondParams 触发条件参数)
    {
        return 召唤兽剩余时间触发_设置.获取召唤兽剩余在场时间() == this.触发剩余时间;
    }
}