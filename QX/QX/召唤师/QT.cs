namespace QX.召唤师;

/// <summary>
/// QT开关操作工具类
/// 提供QT开关状态的获取和设置功能
/// </summary>
public static class QT开关工具
{
    /// <summary>
    /// 获取指定QT开关的状态
    /// </summary>
    /// <param name="开关名称">QT开关的名称</param>
    /// <returns>开关当前状态（启用/禁用）</returns>
    public static bool 获取开关状态(string 开关名称) => 召唤师入口.功能开关窗口.GetQt(开关名称);

    /// <summary>
    /// 设置指定QT开关的状态
    /// </summary>
    /// <param name="开关名称">QT开关的名称</param>
    /// <param name="目标状态">要设置的目标状态（启用/禁用）</param>
    /// <returns>设置操作是否成功</returns>
    public static bool 设置开关状态(string 开关名称, bool 目标状态)
    {
        return 召唤师入口.功能开关窗口.SetQt(开关名称, 目标状态);
    }
}