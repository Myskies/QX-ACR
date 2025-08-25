using AEAssist.CombatRoutine.Trigger;
using ImGuiNET;
using System;
using QX.召唤师.设置;


namespace QX.召唤师.触发器;

/// <summary>
/// 三神技能数量触发动作类
/// 用于设置和触发本轮土神、火神、风神的技能使用数量
/// </summary>
public class 三神技能触发动作_数量 : ITriggerAction, ITriggerBase
{
    /// <summary>
    /// 开关名称（预留字段）
    /// </summary>
    public string 开关名称 = "";
    
    /// <summary>
    /// 开关状态（预留字段）
    /// </summary>
    public bool 开关状态;
    
    /// <summary>
    /// 土神技能使用次数
    /// </summary>
    public int 土神技能次数 = 4;
    
    /// <summary>
    /// 火神技能使用次数
    /// </summary>
    public int 火神技能次数 = 2;
    
    /// <summary>
    /// 风神技能使用次数
    /// </summary>
    public int 风神技能次数 = 4;
    
    /// <summary>
    /// 选中项的索引（预留字段）
    /// </summary>
    private int _选中的索引;
    
    /// <summary>
    /// QT数据数组（预留字段）
    /// </summary>
    private string[] _qt数据;

    /// <summary>
    /// 显示名称
    /// </summary>
    public string DisplayName { get; } = "召唤/本轮三神技能数量";

    /// <summary>
    /// 备注信息
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 绘制技能数量设置的UI界面
    /// </summary>
    /// <returns>始终返回true，表示绘制成功</returns>
    public bool Draw()
    {
        // 土神技能次数输入框，限制范围0-4
        if (ImGui.InputInt("土神", ref this.土神技能次数))
            this.土神技能次数 = Math.Clamp(this.土神技能次数, 0, 4);
            
        // 火神技能次数输入框，限制范围0-2
        if (ImGui.InputInt("火神", ref this.火神技能次数))
            this.火神技能次数 = Math.Clamp(this.火神技能次数, 0, 2);
            
        // 风神技能次数输入框，限制范围0-4
        if (ImGui.InputInt("风神", ref this.风神技能次数))
            this.风神技能次数 = Math.Clamp(this.风神技能次数, 0, 4);
            
        return true;
    }

    /// <summary>
    /// 处理触发动作，更新三神技能次数设置
    /// </summary>
    /// <returns>始终返回true，表示处理成功</returns>
    public bool Handle()
    {
        召唤师设置.单例实例.火神技能使用次数 = this.火神技能次数;
        召唤师设置.单例实例.土神技能使用次数 = this.土神技能次数;
        召唤师设置.单例实例.风神技能使用次数 = this.风神技能次数;
        return true;
    }
}