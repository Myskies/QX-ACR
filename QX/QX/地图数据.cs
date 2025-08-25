/// <summary>
/// 地图数据模型类，用于存储游戏中地图的基本信息
/// </summary>
public class 地图数据
{
    /// <summary>
    /// 地图的唯一标识符（ID）
    /// 用于在系统中唯一标识一张地图，通常对应游戏内部的地图编号
    /// </summary>
    public string Id { get; set; }

    /// <summary>
    /// 地图的显示名称
    /// 用于在界面上展示给用户的地图名称，通常是本地化后的名称
    /// </summary>
    public string 地图名称 { get; set; }
}