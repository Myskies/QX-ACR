using AEAssist.CombatRoutine.Trigger;
using ImGuiNET;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;

namespace QX.召唤师.触发器;

/// <summary>
/// 召唤师快捷QT开关触发动作类
/// 提供QT开关的批量管理和快捷操作界面
/// </summary>
internal class QT开关触发界面_设置 : ITriggerAction, ITriggerBase
{
    /// <summary>
    /// 存储QT开关状态的字典（键：开关名称，值：开关状态）
    /// </summary>
    public Dictionary<string, bool> 开关状态字典 = new Dictionary<string, bool>();
    
    /// <summary>
    /// 所有QT开关的名称数组
    /// </summary>
    private readonly string[] _所有开关名称数组;

    /// <summary>
    /// 显示名称
    /// </summary>
    public string DisplayName { get; } = "召唤/QT快捷开关";

    /// <summary>
    /// 备注信息
    /// </summary>
    public string Remark { get; set; }

    /// <summary>
    /// 初始化快捷QT开关，加载所有QT开关并设置默认状态
    /// </summary>
    public QT开关触发界面_设置()
    {
        this._所有开关名称数组 = 召唤师入口.功能开关窗口.GetQtArray();
        foreach (string 开关名称 in this._所有开关名称数组)
        {
            if (!this.开关状态字典.ContainsKey(开关名称))
                this.开关状态字典[开关名称] = false;
        }
    }

    /// <summary>
    /// 绘制快捷QT开关的UI界面
    /// </summary>
    /// <returns>始终返回true，表示绘制成功</returns>
    public bool Draw()
    {
        ImGui.BeginChild("###召唤快捷QT开关", new Vector2(0.0f, 0.0f), false, (ImGuiWindowFlags)8);
        ImGui.PushStyleVar((ImGuiStyleVar)11, 8f);
        ImGui.PushStyleVar((ImGuiStyleVar)12, 1f);
        ImGui.PushStyleVar((ImGuiStyleVar)13, new Vector2(8f, 8f));
        
        this.绘制控制面板();
        ImGui.Spacing();
        ImGui.Separator();
        ImGui.Spacing();
        this.绘制开关网格();
        
        ImGui.PopStyleVar(3);
        ImGui.EndChild();
        return true;
    }

    /// <summary>
    /// 绘制控制按钮面板（一键全开/全关）
    /// </summary>
    private void 绘制控制面板()
    {
        ImGui.PushStyleVar((ImGuiStyleVar)11, 5f);
        
        // 一键全开按钮样式
        ImGui.PushStyleColor((ImGuiCol)21, new Vector4(0.2f, 0.4f, 0.2f, 1f));
        ImGui.PushStyleColor((ImGuiCol)22, new Vector4(0.3f, 0.5f, 0.3f, 1f));
        ImGui.PushStyleColor((ImGuiCol)23, new Vector4(0.4f, 0.6f, 0.4f, 1f));
        
        if (ImGui.Button("  一键全开  ##EnableAll", new Vector2(100f, 25f)))
        {
            foreach (string 开关名称 in this.开关状态字典.Keys.ToList<string>())
                this.开关状态字典[开关名称] = true;
        }
        
        ImGui.PopStyleColor(3);
        ImGui.SameLine();
        
        // 一键全关按钮样式
        ImGui.PushStyleColor((ImGuiCol)21, new Vector4(0.5f, 0.2f, 0.2f, 1f));
        ImGui.PushStyleColor((ImGuiCol)22, new Vector4(0.6f, 0.3f, 0.3f, 1f));
        ImGui.PushStyleColor((ImGuiCol)23, new Vector4(0.7f, 0.4f, 0.4f, 1f));
        
        if (ImGui.Button("  一键全关  ##DisableAll", new Vector2(100f, 25f)))
        {
            foreach (string 开关名称 in this.开关状态字典.Keys.ToList<string>())
                this.开关状态字典[开关名称] = false;
        }
        
        ImGui.PopStyleColor(3);
        ImGui.PopStyleVar();
    }

    /// <summary>
    /// 以网格形式绘制所有QT开关
    /// </summary>
    private void 绘制开关网格()
    {
        ImGui.Columns(3, "QtButtonsGrid", false);
        
        // 定义UI样式颜色
        Vector4 基础颜色 = new Vector4(0.25f, 0.25f, 0.3f, 0.4f);
        Vector4 悬停颜色 = new Vector4(0.35f, 0.35f, 0.4f, 0.6f);
        Vector4 激活颜色 = new Vector4(0.45f, 0.45f, 0.5f, 0.7f);
        Vector4 启用文本色 = new Vector4(0.4f, 1f, 0.4f, 1f);
        Vector4 禁用文本色 = new Vector4(0.6f, 0.6f, 0.6f, 1f);
        Vector4 启用边框色 = new Vector4(0.4f, 1f, 0.4f, 0.7f);
        Vector4 禁用水印色 = new Vector4(0.4f, 0.4f, 0.4f, 0.5f);
        
        foreach (string 开关名称 in this._所有开关名称数组)
        {
            ImGui.PushID(开关名称);
            
            bool 当前开关状态 = this.开关状态字典[开关名称];
            string 状态文本 = 当前开关状态 ? "[开]" : "[关]";
            Vector4 文本颜色 = 当前开关状态 ? 启用文本色 : 禁用文本色;
            Vector4 边框颜色 = 当前开关状态 ? 启用边框色 : 禁用水印色;
            
            // 应用按钮样式
            ImGui.PushStyleColor((ImGuiCol)21, 基础颜色);
            ImGui.PushStyleColor((ImGuiCol)22, 悬停颜色);
            ImGui.PushStyleColor((ImGuiCol)23, 激活颜色);
            ImGui.PushStyleColor((ImGuiCol)0, 文本颜色);
            ImGui.PushStyleColor((ImGuiCol)5, 边框颜色);
            
            // 绘制开关按钮
            if (ImGui.Button($"{状态文本} {开关名称}", new Vector2(ImGui.GetColumnWidth() - 15f, 32f)))
                this.开关状态字典[开关名称] = !当前开关状态;
            
            ImGui.PopStyleColor(5);
            ImGui.PopID();
            ImGui.NextColumn();
        }
        
        ImGui.Columns(1);
    }

    /// <summary>
    /// 处理触发动作，应用所有QT开关状态设置
    /// </summary>
    /// <returns>始终返回true，表示处理成功</returns>
    public bool Handle()
    {
        foreach (KeyValuePair<string, bool> 开关状态 in this.开关状态字典)
            召唤师入口.功能开关窗口.SetQt(开关状态.Key, 开关状态.Value);
        
        return true;
    }
}
    