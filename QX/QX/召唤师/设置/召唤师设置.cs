using AEAssist.CombatRoutine.View.JobView;
using AEAssist.Helper;
using AEAssist.IO;
using System;
using System.IO;
using System.Numerics;
using AEAssist;
using AEAssist.MemoryApi;
using Dalamud.Game.ClientState.Objects.Types;


namespace QX.召唤师.设置;

/// <summary>
/// 召唤师配置设置类
/// 存储和管理召唤师职业的各种配置选项和参数
/// </summary>
public class 召唤师设置
{
    /// <summary>
    /// 召唤师设置的单例实例
    /// </summary>
    public static 召唤师设置 单例实例;
    
    /// <summary>
    /// 测试功能开关
    /// </summary>
    public bool 测试模式;
    /// <summary>是否显示欢迎语</summary>
        /// <summary>
        /// 显示职业欢迎信息
        /// 输出欢迎日志、版本信息，并根据设置显示欢迎语和播放语音
        /// </summary>
        /// <param name="job">当前职业名称</param>
        public void 欢迎(string job)
        {
            Share.TrustDebugPoint.Clear();
            LogHelper.Print(job);

            
            // 根据不同职业生成对应的欢迎语（机工士/武士/枪刃等）
            string 欢迎语内容 = "欢迎使用" ;
            
            // 显示欢迎语提示
            if (欢迎语内容 != null)
                Core.Resolve<MemApiChatMessage>().Toast2(欢迎语内容, 1, 2500);
            

        }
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
    /// 土火风技能顺序开关
    /// </summary>
    public bool 技能顺序_土火风;
    
    /// <summary>
    /// 火土风技能顺序开关
    /// </summary>
    public bool 技能顺序_火土风;
    
    /// <summary>
    /// 土风火技能顺序开关
    /// </summary>
    public bool 技能顺序_土风火;
    
    /// <summary>
    /// 先读条模式开关
    /// </summary>
    public bool 先读条模式;
    
    /// <summary>
    /// 读冲读技能模式开关
    /// </summary>
    public bool 技能模式_读冲读;
    
    /// <summary>
    /// 冲读读技能模式开关
    /// </summary>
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
    /// 火神技能使用次数
    /// </summary>
    public int 火神技能使用次数 = -1;
    
    /// <summary>
    /// 土神技能使用次数
    /// </summary>
    public int 土神技能使用次数 = -1;
    
    /// <summary>
    /// 风神技能使用次数
    /// </summary>
    public int 风神技能使用次数 = -1;
    
    /// <summary>
    /// 配置文件保存路径
    /// </summary>
    private static string 配置文件路径;
    
    /// <summary>
    /// 作业视图保存配置
    /// </summary>
    public JobViewSave 作业视图配置 = new JobViewSave()
    {
        MainColor = new Vector4(0.196078435f, 0.470588237f, 0.196078435f, 0.8f)
    };

    /// <summary>
    /// 构建召唤师设置实例并加载配置文件
    /// </summary>
    /// <param name="设置根路径">配置文件的根目录路径</param>
    public static void 初始化(string 设置根路径)
    {
        配置文件路径 = Path.Combine(设置根路径, "SummonerSettings.json");
        
        // 如果配置文件不存在，创建新实例并保存默认配置
        if (!File.Exists(配置文件路径))
        {
            单例实例 = new 召唤师设置();
            单例实例.保存配置();
        }
        else
        {
            try
            {
                // 从现有文件加载配置
                单例实例 = JsonHelper.FromJson<召唤师设置>(File.ReadAllText(配置文件路径));
            }
            catch (Exception 异常)
            {
                // 加载失败时创建新实例并记录错误
                单例实例 = new 召唤师设置();
                LogHelper.Error(异常.ToString());
            }
        }
    }

    /// <summary>
    /// 保存当前配置到文件
    /// </summary>
    public void 保存配置()
    {
        try
        {
            if (File.Exists(配置文件路径))
            {
                // 保存前更新QT开关状态
                this.自动昏乱技能 = QT开关工具.获取开关状态("自动昏乱");
                this.复活即刻模式 = QT开关工具.获取开关状态("复活即刻");
            }
            
            // 确保目录存在
            Directory.CreateDirectory(Path.GetDirectoryName(配置文件路径));
            // 写入配置文件
            File.WriteAllText(配置文件路径, JsonHelper.ToJson((object)this));
        }
        catch (Exception 异常)
        {
            LogHelper.Error("保存配置时出错: " + 异常.Message);
            throw;
        }
    }
}
    