using ImGuiNET;
using System;
using System.Numerics;

namespace QX.召唤师.触发器;

/// <summary>
/// QT开关触发设置类
/// 用于配置和管理QT开关的触发条件和状态
/// </summary>
public class QT开关触发条件_设置
{
    /// <summary>
    /// 当前选中的QT开关名称
    /// </summary>
    public string 选中的开关名称 = "爆发药";
    
    /// <summary>
    /// QT开关的目标状态（启用/禁用）
    /// </summary>
    public bool 目标状态;
    
    /// <summary>
    /// 下拉框选中项的索引
    /// </summary>
    private int 下拉框选中索引;
    
    /// <summary>
    /// 单选按钮的选中状态（1=开，0=关）
    /// </summary>
    private int 单选按钮状态;
    
    /// <summary>
    /// 所有QT开关的名称数组
    /// </summary>
    private readonly string[] _所有开关名称数组 = 召唤师入口.功能开关窗口.GetQtArray();

    /// <summary>
    /// 绘制QT开关设置的UI界面
    /// </summary>
    public void 绘制界面()
    {
        // 更新下拉框选中索引
        this.下拉框选中索引 = Array.IndexOf<string>(this._所有开关名称数组, this.选中的开关名称);
        if (this.下拉框选中索引 == -1)
            this.下拉框选中索引 = 0;
            
        // 根据目标状态更新单选按钮状态
        this.单选按钮状态 = this.目标状态 ? 1 : 0;
        
        // 调整UI布局
        ImGui.NewLine();
        ImGui.SetCursorPos(new Vector2(0.0f, 40f));
        
        // 绘制下拉框选择QT开关
        ImGui.Combo("Qt开关", ref this.下拉框选中索引, this._所有开关名称数组, this._所有开关名称数组.Length);
        
        // 绘制单选按钮设置开关状态
        ImGui.RadioButton("开", ref this.单选按钮状态, 1);
        ImGui.SameLine();
        ImGui.RadioButton("关", ref this.单选按钮状态, 0);
        
        // 根据UI选择更新状态
        this.选中的开关名称 = this._所有开关名称数组[this.下拉框选中索引];
        this.目标状态 = this.单选按钮状态 == 1;
    }

    /// <summary>
    /// 执行设置QT开关状态的操作
    /// </summary>
    public void 执行操作() => 召唤师入口.功能开关窗口.SetQt(this.选中的开关名称, this.目标状态);
}