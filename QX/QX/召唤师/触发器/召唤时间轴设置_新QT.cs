using AEAssist.CombatRoutine.Trigger;
using AEAssist.GUI;
using ImGuiNET;
using System;
using System.Collections.Generic;
using System.Numerics;


namespace QX.召唤师.触发器;

/// <summary>
/// 召唤时间轴新QT设置类
/// 用于管理一组QT开关的触发设置，支持批量配置和执行
/// </summary>
public class 召唤时间轴设置_新QT : ITriggerAction, ITriggerBase
{
    /// <summary>
    /// QT开关设置列表，存储所有配置的QT开关及其状态
    /// </summary>
    public List<QT开关触发条件_设置> QT开关设置列表 = new List<QT开关触发条件_设置>();

    /// <summary>
    /// 显示名称
    /// </summary>
    public string DisplayName { get; } = "召唤/QT设置(新)";

    /// <summary>
    /// 备注信息
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 绘制UI界面，展示和管理QT开关设置列表
    /// </summary>
    /// <returns>始终返回true，表示绘制成功</returns>
    public bool Draw()
    {
        ImGui.BeginChild("###TriggerWhm", new Vector2(0.0f, 0.0f));
        ImGuiHelper.DrawSplitList<QT开关触发条件_设置>(
            "QT开关", 
            (IList<QT开关触发条件_设置>)this.QT开关设置列表, 
            new Func<QT开关触发条件_设置, string>(this.绘制列表头部), 
            new Func<QT开关触发条件_设置>(this.添加新设置回调), 
            new Func<QT开关触发条件_设置, QT开关触发条件_设置>(this.绘制设置项回调), 
            0.3f, 
            true, 
            (Func<QT开关触发条件_设置, Vector4?>)null
        );
        ImGui.EndChild();
        return true;
    }

    /// <summary>
    /// 处理触发动作，执行所有QT开关设置
    /// </summary>
    /// <returns>始终返回true，表示处理成功</returns>
    public bool Handle()
    {
        foreach (QT开关触发条件_设置 qt设置项 in this.QT开关设置列表)
            qt设置项.执行操作();
        return true;
    }

    /// <summary>
    /// 绘制单个QT设置项的回调方法
    /// </summary>
    /// <param name="设置项">要绘制的QT设置项</param>
    /// <returns>绘制完成的QT设置项</returns>
    private QT开关触发条件_设置 绘制设置项回调(QT开关触发条件_设置 设置项)
    {
        设置项.绘制界面();
        return 设置项;
    }

    /// <summary>
    /// 绘制列表头部信息的回调方法
    /// </summary>
    /// <param name="设置项">QT设置项</param>
    /// <returns>头部显示文本（状态-开关名称）</returns>
    private string 绘制列表头部(QT开关触发条件_设置 设置项) => $"{(设置项.目标状态 ? "开" : "关")}-{设置项.选中的开关名称}";

    /// <summary>
    /// 添加新QT设置项的回调方法
    /// </summary>
    /// <returns>新创建的QT设置项</returns>
    private QT开关触发条件_设置 添加新设置回调() => new QT开关触发条件_设置();
}
    