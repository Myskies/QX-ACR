using System;
using System.Collections.Generic;
using System.Linq;

namespace QX;

/// <summary>
/// 地图类型枚举
/// </summary>
public enum 地图类型
{
    /// <summary>副本</summary>
    副本,
    /// <summary>PVP区域</summary>
    PVP,
    /// <summary>城区/主要城市</summary>
    城区,
    /// <summary>野外区域</summary>
    野外,
    /// <summary>特殊区域</summary>
    特殊区域,
    /// <summary>住宅区</summary>
    住宅区
}

/// <summary>
/// 地图数据模型
/// </summary>
public class 地图数据
{
    /// <summary>地图唯一标识</summary>
    public string Id { get; set; }
    
    /// <summary>地图名称</summary>
    public string 地图名称 { get; set; }
    
    /// <summary>地图类型</summary>
    public 地图类型 类型 { get; set; }
    
    /// <summary>所属资料片版本</summary>
    public string 资料片版本 { get; set; }
}

/// <summary>
/// FF14地图按资料片和类型双重划分
/// 支持按类型单独引用和整体引用
/// </summary>
public static class 地图按资料片划分
{
    #region 地图查询工具方法
    /// <summary>
    /// 根据地图ID获取单个地图信息
    /// </summary>
    public static 地图数据 GetMapById(string mapId)
    {
        // 搜索所有资料片的所有地图
        return 重生之境.地图列表.Concat(苍穹之禁城.地图列表)
            .Concat(红莲之狂潮.地图列表).Concat(暗影之逆焰.地图列表)
            .Concat(晓月之终途.地图列表).Concat(dawntrail.地图列表)
            .Concat(通用区域.地图列表)
            .FirstOrDefault(m => m.Id == mapId);
    }
    
    /// <summary>
    /// 获取指定资料片的指定类型地图
    /// </summary>
    public static List<地图数据> GetMapsByExpansionAndType<T>(地图类型 type) where T : class
    {
        var property = typeof(T).GetProperty("地图列表");
        if (property?.GetValue(null) is List<地图数据> maps)
        {
            return maps.Where(m => m.类型 == type).ToList();
        }
        return new List<地图数据>();
    }

    /// <summary>
    /// 获取所有资料片的指定类型地图
    /// </summary>
    public static List<地图数据> GetAllMapsByType(地图类型 type)
    {
        return 重生之境.地图列表.Concat(苍穹之禁城.地图列表)
            .Concat(红莲之狂潮.地图列表).Concat(暗影之逆焰.地图列表)
            .Concat(晓月之终途.地图列表).Concat(dawntrail.地图列表)
            .Concat(通用区域.地图列表)
            .Where(m => m.类型 == type)
            .ToList();
    }
    #endregion

    #region 2.0 重生之境 (A Realm Reborn)
    /// <summary>
    /// 2.0重生之境地图
    /// 包含三大主城及周边区域、早期副本
    /// </summary>
    public static class 重生之境
    {
        // 总地图列表
        public static readonly List<地图数据> 地图列表 = new List<地图数据>
        {
            // 城区
            new 地图数据() { Id = "s1fb", 地图名称 = "陆行鸟广场", 类型 = 地图类型.城区, 资料片版本 = "2.0" },
            new 地图数据() { Id = "w1fc", 地图名称 = "陆行鸟广场", 类型 = 地图类型.城区, 资料片版本 = "2.0" },
            new 地图数据() { Id = "f1fc", 地图名称 = "陆行鸟广场", 类型 = 地图类型.城区, 资料片版本 = "2.0" },
            new 地图数据() { Id = "w1t1", 地图名称 = "乌尔达哈现世回廊", 类型 = 地图类型.城区, 资料片版本 = "2.0" },
            
            // 副本
            new 地图数据() { Id = "s1d9", 地图名称 = "天狼星灯塔（地脉灵灯）", 类型 = 地图类型.副本, 资料片版本 = "2.0" },
            new 地图数据() { Id = "f1d8", 地图名称 = "无限城市街古迹（神圣遗迹）", 类型 = 地图类型.副本, 资料片版本 = "2.0" },
            new 地图数据() { Id = "s1da", 地图名称 = "破舰岛（黑涡传说）", 类型 = 地图类型.副本, 资料片版本 = "2.0" },
            
            // 特殊区域
            new 地图数据() { Id = "w1eb", 地图名称 = "金碟游乐场", 类型 = 地图类型.特殊区域, 资料片版本 = "2.0" },
            new 地图数据() { Id = "w1ed", 地图名称 = "金碟游乐场", 类型 = 地图类型.特殊区域, 资料片版本 = "2.0" },
            new 地图数据() { Id = "w1ee", 地图名称 = "幻卡对局室", 类型 = 地图类型.特殊区域, 资料片版本 = "2.0" },
            
            // 住宅区
            new 地图数据() { Id = "s1i5", 地图名称 = "海雾村部队工房", 类型 = 地图类型.住宅区, 资料片版本 = "2.0" },
            new 地图数据() { Id = "w1i5", 地图名称 = "高脚孤丘部队工房", 类型 = 地图类型.住宅区, 资料片版本 = "2.0" },
            new 地图数据() { Id = "f1i5", 地图名称 = "薰衣草苗圃部队工房", 类型 = 地图类型.住宅区, 资料片版本 = "2.0" },
            new 地图数据() { Id = "s1i4", 地图名称 = "中桅塔房间", 类型 = 地图类型.住宅区, 资料片版本 = "2.0" },
            new 地图数据() { Id = "f1i4", 地图名称 = "百合岭房间", 类型 = 地图类型.住宅区, 资料片版本 = "2.0" }
        };

        // 按类型划分的子列表
        public static readonly List<地图数据> 城区列表 = 地图列表.Where(m => m.类型 == 地图类型.城区).ToList();
        public static readonly List<地图数据> 副本列表 = 地图列表.Where(m => m.类型 == 地图类型.副本).ToList();
        public static readonly List<地图数据> 特殊区域列表 = 地图列表.Where(m => m.类型 == 地图类型.特殊区域).ToList();
        public static readonly List<地图数据> 住宅区列表 = 地图列表.Where(m => m.类型 == 地图类型.住宅区).ToList();
    }
    #endregion

    #region 3.0 苍穹之禁城 (Heavensward)
    /// <summary>
    /// 3.0苍穹之禁城地图
    /// 包含伊修加德、库尔札斯、龙堡地区
    /// </summary>
    public static class 苍穹之禁城
    {
        // 总地图列表
        public static readonly List<地图数据> 地图列表 = new List<地图数据>
        {
            // 城区
            new 地图数据() { Id = "r2t1", 地图名称 = "伊修加德基础层", 类型 = 地图类型.城区, 资料片版本 = "3.0" },
            new 地图数据() { Id = "r2t2", 地图名称 = "伊修加德砥柱层", 类型 = 地图类型.城区, 资料片版本 = "3.0" },
            new 地图数据() { Id = "r2ti", 地图名称 = "九霄云舍", 类型 = 地图类型.城区, 资料片版本 = "3.0" },
            
            // 野外
            new 地图数据() { Id = "r2f1", 地图名称 = "库尔札斯西部高地", 类型 = 地图类型.野外, 资料片版本 = "3.0" },
            new 地图数据() { Id = "d2f1", 地图名称 = "龙堡参天高地", 类型 = 地图类型.野外, 资料片版本 = "3.0" },
            new 地图数据() { Id = "d2f2", 地图名称 = "龙堡内陆低地", 类型 = 地图类型.野外, 资料片版本 = "3.0" },
            new 地图数据() { Id = "d2f3", 地图名称 = "翻云雾海", 类型 = 地图类型.野外, 资料片版本 = "3.0" },
            new 地图数据() { Id = "a2f1", 地图名称 = "阿巴拉提亚云海", 类型 = 地图类型.野外, 资料片版本 = "3.0" },
            
            // 副本
            new 地图数据() { Id = "r2d1", 地图名称 = "暮卫塔", 类型 = 地图类型.副本, 资料片版本 = "3.0" },
            new 地图数据() { Id = "r2d2", 地图名称 = "伊修加德教皇厅", 类型 = 地图类型.副本, 资料片版本 = "3.0" },
            new 地图数据() { Id = "d2d2", 地图名称 = "龙巢神殿", 类型 = 地图类型.副本, 资料片版本 = "3.0" },
            new 地图数据() { Id = "d2a1", 地图名称 = "戈耳狄俄斯之拳", 类型 = 地图类型.副本, 资料片版本 = "3.0" },
            new 地图数据() { Id = "d2d3", 地图名称 = "迦巴勒幻想图书馆", 类型 = 地图类型.副本, 资料片版本 = "3.0" },
            
            // PVP
            new 地图数据() { Id = "s2p1", 地图名称 = "尘封秘岩", 类型 = 地图类型.PVP, 资料片版本 = "3.0" },
            new 地图数据() { Id = "r2p1", 地图名称 = "荣誉野", 类型 = 地图类型.PVP, 资料片版本 = "3.0" }
        };

        // 按类型划分的子列表
        public static readonly List<地图数据> 城区列表 = 地图列表.Where(m => m.类型 == 地图类型.城区).ToList();
        public static readonly List<地图数据> 野外列表 = 地图列表.Where(m => m.类型 == 地图类型.野外).ToList();
        public static readonly List<地图数据> 副本列表 = 地图列表.Where(m => m.类型 == 地图类型.副本).ToList();
        public static readonly List<地图数据> PVP列表 = 地图列表.Where(m => m.类型 == 地图类型.PVP).ToList();
    }
    #endregion

    #region 4.0 红莲之狂潮 (Stormblood)
    /// <summary>
    /// 4.0红莲之狂潮地图
    /// 包含阿拉米格、基拉巴尼亚、远东之国区域
    /// </summary>
    public static class 红莲之狂潮
    {
        // 总地图列表
        public static readonly List<地图数据> 地图列表 = new List<地图数据>
        {
            // 城区
            new 地图数据() { Id = "g3t1", 地图名称 = "神拳痕", 类型 = 地图类型.城区, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3t1", 地图名称 = "黄金港", 类型 = 地图类型.城区, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3ti", 地图名称 = "望海楼", 类型 = 地图类型.城区, 资料片版本 = "4.0" },
            
            // 野外
            new 地图数据() { Id = "g3f1", 地图名称 = "基拉巴尼亚边区", 类型 = 地图类型.野外, 资料片版本 = "4.0" },
            new 地图数据() { Id = "g3f2", 地图名称 = "基拉巴尼亚山区", 类型 = 地图类型.野外, 资料片版本 = "4.0" },
            new 地图数据() { Id = "g3f3", 地图名称 = "基拉巴尼亚湖区", 类型 = 地图类型.野外, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3f1", 地图名称 = "红玉海", 类型 = 地图类型.野外, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3f2", 地图名称 = "延夏", 类型 = 地图类型.野外, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3f3", 地图名称 = "太阳神草原", 类型 = 地图类型.野外, 资料片版本 = "4.0" },
            
            // 副本
            new 地图数据() { Id = "g3d2", 地图名称 = "阿拉米格", 类型 = 地图类型.副本, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3d2", 地图名称 = "巴儿达木霸道", 类型 = 地图类型.副本, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3d3", 地图名称 = "多玛王城", 类型 = 地图类型.副本, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3d4", 地图名称 = "黄金阁", 类型 = 地图类型.副本, 资料片版本 = "4.0" },
            new 地图数据() { Id = "g3d3", 地图名称 = "星导寺", 类型 = 地图类型.副本, 资料片版本 = "4.0" },
            
            // PVP
            new 地图数据() { Id = "f1p1", 地图名称 = "地衣宫演习场", 类型 = 地图类型.PVP, 资料片版本 = "4.0" },
            new 地图数据() { Id = "e3p1", 地图名称 = "昂萨哈凯尔", 类型 = 地图类型.PVP, 资料片版本 = "4.0" }
        };

        // 按类型划分的子列表
        public static readonly List<地图数据> 城区列表 = 地图列表.Where(m => m.类型 == 地图类型.城区).ToList();
        public static readonly List<地图数据> 野外列表 = 地图列表.Where(m => m.类型 == 地图类型.野外).ToList();
        public static readonly List<地图数据> 副本列表 = 地图列表.Where(m => m.类型 == 地图类型.副本).ToList();
        public static readonly List<地图数据> PVP列表 = 地图列表.Where(m => m.类型 == 地图类型.PVP).ToList();
    }
    #endregion

    #region 5.0 暗影之逆焰 (Shadowbringers)
    /// <summary>
    /// 5.0暗影之逆焰地图
    /// 包含第一世界诺弗兰特区域
    /// </summary>
    public static class 暗影之逆焰
    {
        // 总地图列表
        public static readonly List<地图数据> 地图列表 = new List<地图数据>
        {
            // 城区
            new 地图数据() { Id = "n4t1", 地图名称 = "水晶都", 类型 = 地图类型.城区, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4t2", 地图名称 = "游末邦", 类型 = 地图类型.城区, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4ti", 地图名称 = "悬挂公馆起居室", 类型 = 地图类型.城区, 资料片版本 = "5.0" },
            
            // 野外
            new 地图数据() { Id = "n4f1", 地图名称 = "雷克兰德", 类型 = 地图类型.野外, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4f2", 地图名称 = "珂露西亚岛", 类型 = 地图类型.野外, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4f3", 地图名称 = "安穆·艾兰", 类型 = 地图类型.野外, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4f4", 地图名称 = "伊尔美格", 类型 = 地图类型.野外, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4f5", 地图名称 = "拉凯提卡大森林", 类型 = 地图类型.野外, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4f6", 地图名称 = "黑风海", 类型 = 地图类型.野外, 资料片版本 = "5.0" },
            
            // 副本
            new 地图数据() { Id = "n4d3", 地图名称 = "奇坦那神影洞", 类型 = 地图类型.副本, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4d6", 地图名称 = "亚马乌罗提", 类型 = 地图类型.副本, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4d5", 地图名称 = "格鲁格火山", 类型 = 地图类型.副本, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4g1", 地图名称 = "伊甸内核", 类型 = 地图类型.副本, 资料片版本 = "5.0" },
            new 地图数据() { Id = "n4r1", 地图名称 = "复制工厂废墟", 类型 = 地图类型.副本, 资料片版本 = "5.0" },
            
            // 特殊区域
            new 地图数据() { Id = "z3fa", 地图名称 = "优雷卡常风之地", 类型 = 地图类型.特殊区域, 资料片版本 = "5.0" },
            new 地图数据() { Id = "z3fb", 地图名称 = "优雷卡恒冰之地", 类型 = 地图类型.特殊区域, 资料片版本 = "5.0" }
        };

        // 按类型划分的子列表
        public static readonly List<地图数据> 城区列表 = 地图列表.Where(m => m.类型 == 地图类型.城区).ToList();
        public static readonly List<地图数据> 野外列表 = 地图列表.Where(m => m.类型 == 地图类型.野外).ToList();
        public static readonly List<地图数据> 副本列表 = 地图列表.Where(m => m.类型 == 地图类型.副本).ToList();
        public static readonly List<地图数据> 特殊区域列表 = 地图列表.Where(m => m.类型 == 地图类型.特殊区域).ToList();
    }
    #endregion

    #region 6.0 晓月之终途 (Endwalker)
    /// <summary>
    /// 6.0晓月之终途地图
    /// 包含旧萨雷安、拉札罕、月球等区域
    /// </summary>
    public static class 晓月之终途
    {
        // 总地图列表
        public static readonly List<地图数据> 地图列表 = new List<地图数据>
        {
            // 城区
            new 地图数据() { Id = "k5t1", 地图名称 = "旧萨雷安", 类型 = 地图类型.城区, 资料片版本 = "6.0" },
            new 地图数据() { Id = "m5t1", 地图名称 = "拉札罕", 类型 = 地图类型.城区, 资料片版本 = "6.0" },
            new 地图数据() { Id = "k5ti", 地图名称 = "休息室", 类型 = 地图类型.城区, 资料片版本 = "6.0" },
            
            // 野外
            new 地图数据() { Id = "k5f1", 地图名称 = "迷津", 类型 = 地图类型.野外, 资料片版本 = "6.0" },
            new 地图数据() { Id = "m5f1", 地图名称 = "萨维奈岛", 类型 = 地图类型.野外, 资料片版本 = "6.0" },
            new 地图数据() { Id = "m5f2", 地图名称 = "加雷马", 类型 = 地图类型.野外, 资料片版本 = "6.0" },
            new 地图数据() { Id = "u5f1", 地图名称 = "叹息海", 类型 = 地图类型.野外, 资料片版本 = "6.0" },
            new 地图数据() { Id = "u5f2", 地图名称 = "天外天垓", 类型 = 地图类型.野外, 资料片版本 = "6.0" },
            new 地图数据() { Id = "n5f1", 地图名称 = "厄尔庇斯", 类型 = 地图类型.野外, 资料片版本 = "6.0" },
            
            // 副本
            new 地图数据() { Id = "n5r1", 地图名称 = "万魔殿正门", 类型 = 地图类型.副本, 资料片版本 = "6.0" },
            new 地图数据() { Id = "u5d1", 地图名称 = "末世终迹", 类型 = 地图类型.副本, 资料片版本 = "6.0" },
            new 地图数据() { Id = "m5d1", 地图名称 = "佐特塔", 类型 = 地图类型.副本, 资料片版本 = "6.0" },
            new 地图数据() { Id = "m5d2", 地图名称 = "巴别塔", 类型 = 地图类型.副本, 资料片版本 = "6.0" },
            new 地图数据() { Id = "n5d1", 地图名称 = "极北造物院", 类型 = 地图类型.副本, 资料片版本 = "6.0" },
            
            // 特殊区域
            new 地图数据() { Id = "u5fa", 地图名称 = "月球深处", 类型 = 地图类型.特殊区域, 资料片版本 = "6.0" },
            new 地图数据() { Id = "k5fa", 地图名称 = "母水晶", 类型 = 地图类型.特殊区域, 资料片版本 = "6.0" },
            
            // PVP
            new 地图数据() { Id = "s5p1", 地图名称 = "角力学校", 类型 = 地图类型.PVP, 资料片版本 = "6.0" },
            new 地图数据() { Id = "s5p2", 地图名称 = "火山之心", 类型 = 地图类型.PVP, 资料片版本 = "6.0" }
        };

        // 按类型划分的子列表
        public static readonly List<地图数据> 城区列表 = 地图列表.Where(m => m.类型 == 地图类型.城区).ToList();
        public static readonly List<地图数据> 野外列表 = 地图列表.Where(m => m.类型 == 地图类型.野外).ToList();
        public static readonly List<地图数据> 副本列表 = 地图列表.Where(m => m.类型 == 地图类型.副本).ToList();
        public static readonly List<地图数据> 特殊区域列表 = 地图列表.Where(m => m.类型 == 地图类型.特殊区域).ToList();
        public static readonly List<地图数据> PVP列表 = 地图列表.Where(m => m.类型 == 地图类型.PVP).ToList();
    }
    #endregion

    #region 7.0  dawntrail ( dawntrail)
    /// <summary>
    /// 7.0相关地图
    /// 包含最新资料片区域
    /// </summary>
    public static class  dawntrail
    {
        // 总地图列表
        public static readonly List<地图数据> 地图列表 = new List<地图数据>
        {
            // 城区
            new 地图数据() { Id = "s6t1", 地图名称 = "塔塔露西亚", 类型 = 地图类型.城区, 资料片版本 = "7.0" },
            new 地图数据() { Id = "s6t2", 地图名称 = "黄金都市", 类型 = 地图类型.城区, 资料片版本 = "7.0" },
            
            // 野外
            new 地图数据() { Id = "s6f1", 地图名称 = "黄沙平原", 类型 = 地图类型.野外, 资料片版本 = "7.0" },
            new 地图数据() { Id = "s6f2", 地图名称 = "翠绿丛林", 类型 = 地图类型.野外, 资料片版本 = "7.0" },
            new 地图数据() { Id = "s6f3", 地图名称 = "珊瑚海岸", 类型 = 地图类型.野外, 资料片版本 = "7.0" },
            
            // 副本
            new 地图数据() { Id = "s6d1", 地图名称 = "古代神庙", 类型 = 地图类型.副本, 资料片版本 = "7.0" },
            new 地图数据() { Id = "s6d2", 地图名称 = "海盗要塞", 类型 = 地图类型.副本, 资料片版本 = "7.0" },
            
            // PVP
            new 地图数据() { Id = "s6p1", 地图名称 = "热带竞技场", 类型 = 地图类型.PVP, 资料片版本 = "7.0" },
            
            // 特殊区域
            new 地图数据() { Id = "s6e1", 地图名称 = "时空枢纽", 类型 = 地图类型.特殊区域, 资料片版本 = "7.0" }
        };

        // 按类型划分的子列表
        public static readonly List<地图数据> 城区列表 = 地图列表.Where(m => m.类型 == 地图类型.城区).ToList();
        public static readonly List<地图数据> 野外列表 = 地图列表.Where(m => m.类型 == 地图类型.野外).ToList();
        public static readonly List<地图数据> 副本列表 = 地图列表.Where(m => m.类型 == 地图类型.副本).ToList();
        public static readonly List<地图数据> PVP列表 = 地图列表.Where(m => m.类型 == 地图类型.PVP).ToList();
        public static readonly List<地图数据> 特殊区域列表 = 地图列表.Where(m => m.类型 == 地图类型.特殊区域).ToList();
    }
    #endregion

    #region 跨资料片通用区域
    /// <summary>
    /// 跨多个资料片的通用区域
    /// </summary>
    public static class 通用区域
    {
        // 总地图列表
        public static readonly List<地图数据> 地图列表 = new List<地图数据>
        {
            // 特殊区域/地下城
            new 地图数据() { Id = "default", 地图名称 = "死者宫殿", 类型 = 地图类型.特殊区域, 资料片版本 = "通用" },
            new 地图数据() { Id = "default", 地图名称 = "水城宝物库", 类型 = 地图类型.特殊区域, 资料片版本 = "通用" },
            
            // 时空狭缝相关
            new 地图数据() { Id = "z3o1", 地图名称 = "时空狭缝", 类型 = 地图类型.特殊区域, 资料片版本 = "通用" },
            new 地图数据() { Id = "default", 地图名称 = "时空狭缝", 类型 = 地图类型.特殊区域, 资料片版本 = "通用" },
            
            // 住宅区
            new 地图数据() { Id = "s1i6", 地图名称 = "中桅塔大厅", 类型 = 地图类型.住宅区, 资料片版本 = "通用" },
            new 地图数据() { Id = "f1i6", 地图名称 = "百合岭大厅", 类型 = 地图类型.住宅区, 资料片版本 = "通用" },
            new 地图数据() { Id = "r1i6", 地图名称 = "皓天炉舍大厅", 类型 = 地图类型.住宅区, 资料片版本 = "通用" }
        };

        // 按类型划分的子列表
        public static readonly List<地图数据> 特殊区域列表 = 地图列表.Where(m => m.类型 == 地图类型.特殊区域).ToList();
        public static readonly List<地图数据> 住宅区列表 = 地图列表.Where(m => m.类型 == 地图类型.住宅区).ToList();
    }
    #endregion

    #region 完整引用示例
    /* 使用示例：
     
    // 1. 整体引用某个资料片的所有地图
    var 苍穹所有地图 = 地图按资料片划分.苍穹之禁城.地图列表;
    var 暗影所有地图 = 地图按资料片划分.暗影之逆焰.地图列表;
    
    // 2. 引用某个资料片的特定类型地图
    var 苍穹副本 = 地图按资料片划分.苍穹之禁城.副本列表;
    var 红莲野外 = 地图按资料片划分.红莲之狂潮.野外列表;
    var 晓月PVP区域 = 地图按资料片划分.晓月之终途.PVP列表;
    var 黎明城区 = 地图按资料片划分.dawntrail.城区列表;
    
    // 3. 引用单个地图
    var 黄金港 = 地图按资料片划分.GetMapById("e3t1");
    var 水晶都 = 地图按资料片划分.GetMapById("n4t1");
    
    // 4. 按资料片和类型查询
    var 重生之境城区 = 地图按资料片划分.GetMapsByExpansionAndType<地图按资料片划分.重生之境>(地图类型.城区);
    var 暗影之逆焰副本 = 地图按资料片划分.GetMapsByExpansionAndType<地图按资料片划分.暗影之逆焰>(地图类型.副本);
    
    // 5. 获取所有资料片的特定类型地图
    var 所有副本 = 地图按资料片划分.GetAllMapsByType(地图类型.副本);
    var 所有PVP区域 = 地图按资料片划分.GetAllMapsByType(地图类型.PVP);
    */
    #endregion
}
