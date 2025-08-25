using AEAssist.CombatRoutine.Trigger;
using AEAssist.GUI;
using ImGuiNET;
using System;

namespace QX.召唤师.触发器;

/// <summary>
/// 召唤师QT开关触发动作类
/// 用于处理QT开关的触发逻辑和UI显示
/// </summary>
public class QT开关显示_设置 : ITriggerAction, ITriggerBase
{
    /// <summary>
    /// 当前选中的QT开关名称
    /// </summary>
    public string 选中的开关名称 = "";
    
    /// <summary>
    /// QT开关的目标状态（启用/禁用）
    /// </summary>
    public bool 目标状态;
    
    /// <summary>
    /// 当前选中的QT开关索引
    /// </summary>
    private int _选中索引;
    
    /// <summary>
    /// 所有QT开关的名称数组
    /// </summary>
    private string[] _所有开关名称数组;

    /// <summary>
    /// 显示名称
    /// </summary>
    public string DisplayName { get; } = "召唤/QT";

    /// <summary>
    /// 备注信息
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 初始化触发动作，获取所有QT开关名称
    /// </summary>
    public QT开关显示_设置() => this._所有开关名称数组 = 召唤师入口.功能开关窗口.GetQtArray();

    /// <summary>
    /// 绘制UI界面，显示QT开关选择和状态设置
    /// </summary>
    /// <returns>始终返回true，表示绘制成功</returns>
    public bool Draw()
    {
        // 获取当前选中开关的索引
        this._选中索引 = Array.IndexOf<string>(this._所有开关名称数组, this.选中的开关名称);
        if (this._选中索引 == -1)
            this._选中索引 = 0;
            
        // 绘制下拉框选择QT开关
        ImGuiHelper.LeftCombo("选择开关", ref this._选中索引, this._所有开关名称数组, 200);
        this.选中的开关名称 = this._所有开关名称数组[this._选中索引];
        
        ImGui.SameLine();
        
        // 使用GroupWrapper确保UI元素正确分组
        GroupWrapper 分组包装器;
        try
        {
            // 绘制复选框设置开关状态
            ImGui.Checkbox("", ref this.目标状态);
        }
        finally
        {
            分组包装器.Dispose();
        }
        
        return true;
    }

    /// <summary>
    /// 处理触发动作，设置QT开关状态
    /// </summary>
    /// <returns>始终返回true，表示处理成功</returns>
    public bool Handle()
    {
        召唤师入口.功能开关窗口.SetQt(this.选中的开关名称, this.目标状态);
        return true;
    }
}