using AEAssist.CombatRoutine.View.JobView;
using AEAssist.Helper;
using AEAssist.IO;
using System;
using System.IO;
using System.Numerics;
using QX.召唤师;


namespace QX;

/// <summary>
/// 公共配置类，集中管理导随日志及所有职业共用的设置
/// </summary>
public class 公共配置
{
    /// <summary>
    /// 单例实例
    /// </summary>
    public static 公共配置 实例 { get; private set; }

    /// <summary>
    /// 导随记录功能开关
    /// </summary>
    public bool 导随记录开关;

    /// <summary>
    /// 总导随次数统计
    /// </summary>
    public int 总导随次数;

    /// <summary>
    /// 当前导随是否已计数标识
    /// 用于避免同一导随多次计数
    /// </summary>
    public bool 当前导随已计数;

    /// <summary>
    /// 配置文件路径
    /// </summary>
    private static string 配置文件路径 { get; set; }

    /// <summary>
    /// 全局共用导随日志文件路径（独立于职业操作日志）
    /// </summary>
    public static string 导随日志文件路径 { get; private set; }

    /// <summary>
    /// 初始化公共配置及导随日志
    /// </summary>
    /// <param name="设置根路径">配置文件存放的根目录</param>
    public static void 初始化(string 设置根路径)
    {
        配置文件路径 = Path.Combine(设置根路径, "CommonSettings.json");
        导随日志文件路径 = Path.Combine(设置根路径, "导随日志.csv");

        // 初始化导随日志文件（确保存在并写入表头）
        初始化导随日志文件();

        if (!File.Exists(配置文件路径))
        {
            // 配置文件不存在时创建新实例并保存默认配置
            实例 = new 公共配置();
            实例.初始化默认配置();
            实例.保存配置();
        }
        else
        {
            try
            {
                // 从现有文件加载配置
                实例 = JsonHelper.FromJson<公共配置>(File.ReadAllText(配置文件路径));
            }
            catch (Exception ex)
            {
                // 加载失败时创建新实例并记录错误
                实例 = new 公共配置();
                实例.初始化默认配置();
                LogHelper.Error($"加载公共配置失败: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 初始化共用导随日志文件
    /// </summary>
    private static void 初始化导随日志文件()
    {
        if (!File.Exists(导随日志文件路径))
        {
            // 导随日志表头：时间,职业,地图ID,副本名,状态(开始/结束),备注,当前总次数
            File.WriteAllText(导随日志文件路径, "时间,职业,地图ID,副本名,状态,备注,当前总次数\n");
        }
    }

    /// <summary>
    /// 记录导随日志到公用日志文件
    /// 仅当导随记录开关开启时才记录
    /// </summary>
    /// <param name="职业名称">当前职业名称</param>
    /// <param name="副本名">导随副本名称</param>
    /// <param name="状态">导随状态（开始/结束）</param>
    /// <param name="备注">额外说明信息</param>
    /// <param name="地图ID">导随地图ID</param>
    public void 记录导随日志(string 职业名称, string 副本名, string 状态, string 备注 = "", string 地图ID = "")
    {
        if (!导随记录开关) return;

        try
        {
            if (!File.Exists(导随日志文件路径))
            {
                初始化导随日志文件();
            }

            // 构建导随日志条目
            string 日志条目 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss},{职业名称},{地图ID},{副本名},{状态},{备注},{总导随次数}\n";
            File.AppendAllText(导随日志文件路径, 日志条目);
        }
        catch (Exception ex)
        {
            LogHelper.Error($"[导随日志] 记录失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 初始化默认配置
    /// </summary>
    private void 初始化默认配置()
    {
        导随记录开关 = true;
        总导随次数 = 0;
        当前导随已计数 = false;
    }

    /// <summary>
    /// 保存配置到文件
    /// </summary>
    public void 保存配置()
    {
        try
        {
            // 确保配置目录存在
            Directory.CreateDirectory(Path.GetDirectoryName(配置文件路径));
            // 写入配置文件
            File.WriteAllText(配置文件路径, JsonHelper.ToJson(this));
        }
        catch (Exception ex)
        {
            LogHelper.Error($"保存公共配置时出错: {ex.Message}");
            throw;
        }
    }

    /// <summary>
    /// 重置当前导随计数状态（用于新导随开始时）
    /// </summary>
    public void 重置导随计数状态()
    {
        当前导随已计数 = false;
        保存配置();
    }

    /// <summary>
    /// 增加导随次数统计
    /// </summary>
    public void 增加导随次数()
    {
        总导随次数++;
        当前导随已计数 = true;
        保存配置();
    }
}

/// <summary>
/// 职业配置基类，定义所有职业配置的通用功能
/// 职业操作日志独立，导随日志通过公共配置类统一管理
/// </summary>
/// <typeparam name="T">具体职业配置类型</typeparam>
public abstract class 职业配置基类<T> where T : 职业配置基类<T>, new()
{
    /// <summary>
    /// 单例实例，每个职业配置唯一
    /// </summary>
    public static T 实例 { get; protected set; }

    /// <summary>
    /// 测试模式开关
    /// </summary>
    public bool 测试模式;

    /// <summary>
    /// 职业界面配置（颜色等UI相关设置）
    /// </summary>
    public JobViewSave 职业界面配置 { get; set; } = new JobViewSave();

    /// <summary>
    /// 配置文件路径
    /// </summary>
    protected static string 配置文件路径 { get; set; }

    /// <summary>
    /// 职业操作日志文件路径（独立于导随日志）
    /// </summary>
    protected static string 职业操作日志路径 { get; set; }

    /// <summary>
    /// 职业名称（由子类实现）
    /// </summary>
    protected abstract string 职业名称 { get; }

    /// <summary>
    /// 初始化配置（加载或创建配置文件）
    /// </summary>
    /// <param name="设置根路径">配置文件存放的根目录</param>
    /// <param name="配置文件名">当前职业的配置文件名</param>
    public static void 初始化(string 设置根路径, string 配置文件名)
    {
        // 确保公共配置已初始化（包含导随日志初始化）
        if (公共配置.实例 == null)
        {
            公共配置.初始化(设置根路径);
        }

        配置文件路径 = Path.Combine(设置根路径, 配置文件名);
        职业操作日志路径 = Path.Combine(设置根路径, $"{配置文件名.Replace("Settings.json", "")}操作日志.csv");

        // 初始化职业操作日志
        初始化职业操作日志();

        if (!File.Exists(配置文件路径))
        {
            // 配置文件不存在时创建新实例并保存默认配置
            实例 = new T();
            实例.初始化默认配置();
            实例.保存配置();
        }
        else
        {
            try
            {
                // 从现有文件加载配置
                实例 = JsonHelper.FromJson<T>(File.ReadAllText(配置文件路径));
            }
            catch (Exception ex)
            {
                // 加载失败时创建新实例并记录错误
                实例 = new T();
                实例.初始化默认配置();
                LogHelper.Error($"加载{typeof(T).Name}配置失败: {ex.Message}");
                实例.记录职业操作日志("配置加载失败", $"使用默认配置: {ex.Message}");
            }
        }
    }

    /// <summary>
    /// 初始化职业操作日志文件
    /// </summary>
    private static void 初始化职业操作日志()
    {
        if (!File.Exists(职业操作日志路径))
        {
            File.WriteAllText(职业操作日志路径, "时间,职业,地图ID,副本名,目标名,技能,备注\n");
        }
    }

    /// <summary>
    /// 记录职业操作日志（独立于导随日志）
    /// </summary>
    /// <param name="技能">使用的技能名称</param>
    /// <param name="备注">额外说明信息</param>
    /// <param name="地图ID">当前地图ID</param>
    /// <param name="副本名">当前副本名称</param>
    /// <param name="目标名">技能目标名称</param>
    public void 记录职业操作日志(string 技能, string 备注 = "", string 地图ID = "", string 副本名 = "", string 目标名 = "")
    {
        try
        {
            if (!File.Exists(职业操作日志路径))
            {
                初始化职业操作日志();
            }

            string 日志条目 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss},{职业名称},{地图ID},{副本名},{目标名},{技能},{备注}\n";
            File.AppendAllText(职业操作日志路径, 日志条目);
        }
        catch (Exception ex)
        {
            LogHelper.Error($"[{职业名称}] 操作日志记录失败: {ex.Message}");
        }
    }

    /// <summary>
    /// 记录导随日志（通过公共配置类实现公用）
    /// </summary>
    /// <param name="副本名">导随副本名称</param>
    /// <param name="isStart">是否为导随开始</param>
    /// <param name="备注">额外说明信息</param>
    /// <param name="地图ID">导随地图ID</param>
    public void 记录导随日志(string 副本名, bool isStart, string 备注 = "", string 地图ID = "")
    {
        if (公共配置.实例 == null) return;

        var 状态 = isStart ? "开始" : "结束";
        
        // 导随开始时检查并更新计数
        if (isStart && !公共配置.实例.当前导随已计数)
        {
            公共配置.实例.增加导随次数();
            备注 = string.IsNullOrEmpty(备注) 
                ? $"导随开始，累计次数: {公共配置.实例.总导随次数}" 
                : $"{备注}，累计次数: {公共配置.实例.总导随次数}";
        }
        // 导随结束时重置状态
        else if (!isStart)
        {
            公共配置.实例.重置导随计数状态();
        }
        
        // 调用公共配置的导随日志记录方法
        公共配置.实例.记录导随日志(职业名称, 副本名, 状态, 备注, 地图ID);
    }

    /// <summary>
    /// 检测当前是否处于导随状态（由子类实现具体检测逻辑）
    /// </summary>
    /// <returns>是否正在导随</returns>
    public abstract bool 检测是否在导随();

    /// <summary>
    /// 自动检测导随状态并更新（通过公共配置统一管理）
    /// </summary>
    public void 自动检测导随并更新()
    {
        if (公共配置.实例 == null || !公共配置.实例.导随记录开关) return;

        bool 当前在导随 = 检测是否在导随();
        
        if (当前在导随 && !公共配置.实例.当前导随已计数)
        {
            // 检测到新的导随开始
            记录导随日志("未知副本", true, "自动检测到导随开始");
        }
        else if (!当前在导随 && 公共配置.实例.当前导随已计数)
        {
            // 检测到导随结束
            记录导随日志("未知副本", false, "自动检测到导随结束");
        }
    }

    /// <summary>
    /// 初始化默认配置（由子类实现职业特有默认值）
    /// </summary>
    protected abstract void 初始化默认配置();

    /// <summary>
    /// 保存配置到文件
    /// </summary>
    public virtual void 保存配置()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(配置文件路径));
            File.WriteAllText(配置文件路径, JsonHelper.ToJson(this));
            记录职业操作日志("配置保存", "成功保存职业配置");
        }
        catch (Exception ex)
        {
            LogHelper.Error($"保存{typeof(T).Name}配置时出错: {ex.Message}");
            记录职业操作日志("配置保存失败", ex.Message);
            throw;
        }
    }
}

/// <summary>
/// 赤魔道士职业配置类
/// </summary>
public class 赤魔配置 : 职业配置基类<赤魔配置>
{
    /// <summary>
    /// 职业名称（赤魔道士）
    /// </summary>
    protected override string 职业名称 => "赤魔道士";

    /// <summary>
    /// 短交留一层设置
    /// </summary>
    public bool 留一层;

    /// <summary>
    /// 自动处理昏乱状态开关
    /// </summary>
    public bool 自动昏乱;

    /// <summary>
    /// 自动复活（拉人）功能开关
    /// </summary>
    public bool 拉人;

    /// <summary>
    /// 范围复活功能开关
    /// </summary>
    public bool 范围拉人;

    /// <summary>
    /// 复活延迟时间（秒）
    /// </summary>
    public int 复活时间 = 2;

    /// <summary>
    /// 初始化赤魔配置
    /// </summary>
    /// <param name="设置根路径">配置根目录</param>
    public static new void 初始化(string 设置根路径)
    {
        职业配置基类<赤魔配置>.初始化(设置根路径, "RedMageSettings.json");
    }

    /// <summary>
    /// 初始化赤魔默认配置
    /// </summary>
    protected override void 初始化默认配置()
    {
        职业界面配置.MainColor = new Vector4(0.694117665f, 0.184313729f, 0.184313729f, 0.8f);
        记录职业操作日志("配置初始化", "创建默认赤魔配置");
    }

    /// <summary>
    /// 检测当前是否处于导随状态
    /// </summary>
    public override bool 检测是否在导随()
    {
        try
        {
            // 实际实现需替换为真实检测逻辑
            return false;
        }
        catch (Exception ex)
        {
            LogHelper.Error($"[赤魔道士] 导随状态检测失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 重写保存配置方法
    /// </summary>
    public override void 保存配置()
    {
        if (File.Exists(配置文件路径))
        {
            留一层 = QT开关工具.获取开关状态("短交留一层");
            自动昏乱 = QT开关工具.获取开关状态("自动昏乱");
            拉人 = QT开关工具.获取开关状态("拉人");
            范围拉人 = QT开关工具.获取开关状态("范围拉人");
        }
        base.保存配置();
    }
}

/// <summary>
/// 召唤师职业配置类
/// </summary>
public class 召唤师配置 : 职业配置基类<召唤师配置>
{
    /// <summary>
    /// 职业名称（召唤师）
    /// </summary>
    protected override string 职业名称 => "召唤师";

    /// <summary>
    /// 苏生技能的目标设置
    /// </summary>
    public string 苏生目标设置 = "默认";

    /// <summary>
    /// 起手技能组合配置
    /// </summary>
    public string 起手技能组合 = "2G";

    /// <summary>
    /// 使用醒梦技能的蓝量阈值（百分比）
    /// </summary>
    public int 醒梦技能蓝量阈值 = 70;

    /// <summary>
    /// 技能顺序相关设置
    /// </summary>
    public bool 技能顺序_土火风;
    public bool 技能顺序_火土风;
    public bool 技能顺序_土风火;

    /// <summary>
    /// 技能模式设置
    /// </summary>
    public bool 先读条模式;
    public bool 技能模式_读冲读;
    public bool 技能模式_冲读读;

    /// <summary>
    /// 自动昏乱技能开关
    /// </summary>
    public bool 自动昏乱技能;

    /// <summary>
    /// 复活即刻模式开关
    /// </summary>
    public bool 复活即刻模式;

    /// <summary>
    /// 召唤兽技能使用次数
    /// </summary>
    public int 火神技能使用次数 = -1;
    public int 土神技能使用次数 = -1;
    public int 风神技能使用次数 = -1;

    /// <summary>
    /// 初始化召唤师配置
    /// </summary>
    /// <param name="设置根路径">配置根目录</param>
    public static new void 初始化(string 设置根路径)
    {
        职业配置基类<召唤师配置>.初始化(设置根路径, "SummonerSettings.json");
    }

    /// <summary>
    /// 初始化召唤师默认配置
    /// </summary>
    protected override void 初始化默认配置()
    {
        职业界面配置.MainColor = new Vector4(0.196078435f, 0.470588237f, 0.196078435f, 0.8f);
        记录职业操作日志("配置初始化", "创建默认召唤师配置");
    }

    /// <summary>
    /// 检测当前是否处于导随状态
    /// </summary>
    public override bool 检测是否在导随()
    {
        try
        {
            // 实际实现需替换为真实检测逻辑
            return false;
        }
        catch (Exception ex)
        {
            LogHelper.Error($"[召唤师] 导随状态检测失败: {ex.Message}");
            return false;
        }
    }

    /// <summary>
    /// 重写保存配置方法
    /// </summary>
    public override void 保存配置()
    {
        if (File.Exists(配置文件路径))
        {
            自动昏乱技能 = QT开关工具.获取开关状态("自动昏乱");
            复活即刻模式 = QT开关工具.获取开关状态("复活即刻");
        }
        base.保存配置();
    }
}
