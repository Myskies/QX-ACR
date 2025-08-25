using ImGuiNET;

namespace QX.召唤师.设置;

/// <summary>
/// 召唤师设置用户界面类
/// 负责绘制和管理召唤师配置的UI界面
/// </summary>
public class 召唤师设置用户界面
{
    /// <summary>
    /// 召唤师设置界面的单例实例
    /// </summary>
    public static 召唤师设置用户界面 单例实例 = new 召唤师设置用户界面();

    /// <summary>
    /// 获取当前的召唤师设置实例
    /// </summary>
    public 召唤师设置 当前设置 => 召唤师设置.单例实例;

    /// <summary>
    /// 绘制设置界面
    /// </summary>
    public void 绘制界面()
    {
        // 绘制保存按钮，点击时保存配置
        if (ImGui.Button("保存设置"))
        {
            当前设置.保存配置();
        }
    }
}