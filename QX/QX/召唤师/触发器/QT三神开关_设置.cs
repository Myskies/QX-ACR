using AEAssist.CombatRoutine.Trigger;
using ImGuiNET;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace QX.召唤师.触发器;

/// <summary>
/// 召唤快捷QT开关2触发动作类
/// 提供QT开关的三种状态管理（未添加/已关闭/已启用）及批量操作功能
/// </summary>
public class QT三神开关_设置 : ITriggerAction, ITriggerBase
{
    /// <summary>
    /// 存储已添加QT开关的状态字典（键：开关名称，值：启用状态）
    /// </summary>
    public Dictionary<string, bool> 已添加开关状态字典 = new Dictionary<string, bool>();
    
    /// <summary>
    /// 系统中所有可用的QT开关名称数组
    /// </summary>
    private readonly string[]? 系统所有开关名称数组 = 召唤师入口.功能开关窗口?.GetQtArray();

    /// <summary>
    /// 显示名称
    /// </summary>
    public string DisplayName { get; } = "QT三神开关";

    /// <summary>
    /// 备注信息
    /// </summary>
    public string? Remark { get; set; }

    /// <summary>
    /// 绘制QT开关设置的UI界面
    /// </summary>
    /// <returns>始终返回true，表示绘制成功</returns>
    public bool Draw()
    {
        ImGui.NewLine();
        ImGui.Separator();
        ImGui.Text("点击按钮在三种状态间切换：未添加 / 已关闭 / 已启用");
        ImGui.NewLine();
        
        int 按钮布局计数器 = 0;
        if (this.系统所有开关名称数组 != null)
        {
            foreach (string 开关名称 in this.系统所有开关名称数组)
            {
                ImGui.PushID(开关名称);
                
                // 根据开关状态设置文本颜色
                if (this.已添加开关状态字典.TryGetValue(开关名称, out bool 当前启用状态))
                {
                    // 已启用状态为绿色，已关闭状态为粉色
                    ImGui.PushStyleColor((ImGuiCol)0, 当前启用状态 ? new Vector4(0.0f, 1f, 0.0f, 1f) : new Vector4(1f, 0.4f, 0.7f, 1f));
                }
                else
                {
                    // 未添加状态为白色
                    ImGui.PushStyleColor((ImGuiCol)0, new Vector4(1f, 1f, 1f, 1f));
                }
                
                // 点击按钮切换状态
                if (ImGui.Button(开关名称))
                {
                    if (!this.已添加开关状态字典.TryGetValue(开关名称, out bool 现有启用状态))
                    {
                        // 从"未添加"切换到"已关闭"
                        this.已添加开关状态字典[开关名称] = false;
                    }
                    else if (!现有启用状态)
                    {
                        // 从"已关闭"切换到"已启用"
                        this.已添加开关状态字典[开关名称] = true;
                    }
                    else
                    {
                        // 从"已启用"切换到"未添加"
                        this.已添加开关状态字典.Remove(开关名称);
                    }
                }
                
                ImGui.PopStyleColor();
                ImGui.PopID();
                
                // 每5个按钮换行
                if (++按钮布局计数器 % 5 != 0)
                    ImGui.SameLine();
            }
        }
        
        ImGui.NewLine();
        ImGui.Separator();
        
        // 如果没有添加任何开关，直接返回
        if (this.已添加开关状态字典.Count == 0)
            return true;
        
        // 存储要删除的开关名称
        List<string> 待删除的开关名称列表 = new List<string>();
        
        // 显示已添加的开关及其状态
        foreach (KeyValuePair<string, bool> 开关状态项 in this.已添加开关状态字典)
        {
            string 开关名称 = 开关状态项.Key;
            bool 当前启用状态 = 开关状态项.Value;
            
            ImGui.PushID(开关名称);
            
            // 复选框切换启用状态
            if (ImGui.Checkbox(" ", ref 当前启用状态))
                this.已添加开关状态字典[开关名称] = 当前启用状态;
            
            ImGui.SameLine();
            ImGui.Text(开关名称);
            ImGui.SameLine();
            
            // 显示状态文本（已启用为绿色，已关闭为红色）
            ImGui.TextColored(
                当前启用状态 ? new Vector4(0.0f, 1f, 0.0f, 1f) : new Vector4(1f, 0.0f, 0.0f, 1f), 
                当前启用状态 ? "（已启用）" : "（已关闭）"
            );
            
            ImGui.SameLine();
            
            // 删除按钮
            if (ImGui.Button("删除"))
                待删除的开关名称列表.Add(开关名称);
            
            ImGui.PopID();
        }
        
        // 执行删除操作
        foreach (string 开关名称 in 待删除的开关名称列表)
            this.已添加开关状态字典.Remove(开关名称);
        
        ImGui.Separator();
        
        // 批量操作按钮
        if (ImGui.Button("全部启用"))
        {
            foreach (string 开关名称 in this.已添加开关状态字典.Keys.ToList<string>())
                this.已添加开关状态字典[开关名称] = true;
        }
        
        ImGui.SameLine();
        
        if (ImGui.Button("全部关闭"))
        {
            foreach (string 开关名称 in this.已添加开关状态字典.Keys.ToList<string>())
                this.已添加开关状态字典[开关名称] = false;
        }
        
        ImGui.SameLine();
        
        if (ImGui.Button("清除所有"))
            this.已添加开关状态字典.Clear();
        
        return true;
    }

    /// <summary>
    /// 处理触发动作，应用所有QT开关状态设置
    /// </summary>
    /// <returns>始终返回true，表示处理成功</returns>
    public bool Handle()
    {
        foreach (KeyValuePair<string, bool> 开关状态项 in this.已添加开关状态字典)
        {
            if (召唤师入口.功能开关窗口 != null)
                召唤师入口.功能开关窗口.SetQt(开关状态项.Key, 开关状态项.Value);
        }
        return true;
    }
}
    