
using AEAssist;
using AEAssist.CombatRoutine.Module;
using AEAssist.Define;
using AEAssist.Extension;
using AEAssist.Helper;
using AEAssist.MemoryApi;
using Dalamud.Game.ClientState.Objects.Types;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using Dalamud.Game.ClientState.Objects.Enums;
using Dalamud.Interface.Utility.Raii;
using QX.召唤师;


namespace QX;

/// <summary>
/// FF14游戏辅助工具类，提供战斗状态检查、日志记录、目标分析等功能
/// 用于辅助玩家在游戏中进行战斗决策、状态监控和数据统计
/// </summary>
public class 辅助类
{
    /// <summary>
    /// 记录角色死亡时间的字典
    /// 键：角色名称，值：死亡时间（用于复活计时判断）
    /// </summary>
    public static Dictionary<string, DateTime> 角色死亡时间记录 = new Dictionary<string, DateTime>();
    
    /// <summary>
    /// 上次日志记录时间
    /// 用于限制日志写入频率，防止短时间内重复写入
    /// </summary>
    private static DateTime? 上次日志时间 = new DateTime?();
    
    // 战斗状态与技能常量定义（FF14状态ID）
    public const uint 复活限制状态 = 3380;       // 复活后短时间内无法再次被复活的状态ID
    public const uint 死而不僵状态 = 811;        // 死而不僵状态ID（低生命值保护）
    public const uint 行尸走肉状态 = 810;        // 行尸走肉状态ID（濒死状态）
    public const uint 出生入死状态 = 3255;       // 出生入死状态ID（特殊无敌效果）
    public const uint 神圣领域状态 = 1302;       // 神圣领域状态ID（无敌效果）
    public const uint 死斗状态 = 409;            // 死斗状态ID（特殊战斗状态）
    public const uint 超火流星状态 = 1836;       // 超火流星状态ID（无敌效果）
    
    /// <summary>
    /// 无敌状态列表（包含各种无敌效果的状态ID）
    /// </summary>
    public static List<uint> 无敌状态列表;
    
    /// <summary>
    /// 真无敌状态列表（强效无敌效果，无法被打破）
    /// </summary>
    public static List<uint> 真无敌状态列表;
    
    /// <summary>
    /// 假无敌状态列表（有条件的无敌效果，可能被特定技能打破）
    /// </summary>
    public static readonly List<uint> 假无敌状态列表;
    
    // 无敌状态ID定义（FF14中各种无敌效果的具体ID）
    public const uint 无敌效果_325 = 325;
    public const uint 无敌效果_529 = 529;
    public const uint 无敌效果_656 = 656;
    public const uint 无敌效果_671 = 671;
    public const uint 无敌效果_775 = 775;
    public const uint 无敌效果_776 = 776;
    public const uint 无敌效果_969 = 969;
    public const uint 无敌效果_981 = 981;
    public const uint 无敌效果_1570 = 1570;
    public const uint 无敌效果_1697 = 1697;
    public const uint 无敌效果_1829 = 1829;
    public const uint 土神之心石状态 = 328;      // 土神的心石状态ID（特殊无敌）
    public const uint 纯正神圣领域状态 = 2287;  // 纯正神圣领域状态ID（强效无敌）
    public const uint 冥界行状态 = 2670;         // 冥界行状态ID（特殊状态）
    public const uint 风神障壁状态 = 3012;       // 风神障壁状态ID（减伤/无敌）
    public const uint 不死救赎状态 = 3039;       // 不死救赎状态ID（复活相关）
    public const uint 出死入生状态 = 3255;       // 出死入生状态ID（与出生入死为同一状态，兼容命名）
    public const uint 昏乱状态1 = 1203;          // 昏乱状态变体1（影响战斗效率）
    public const uint 昏乱状态2 = 1988;          // 昏乱状态变体2（影响战斗效率）
    public const uint 远程物理攻击无效状态 = 941; // 远程物理攻击无效化状态ID
    public const uint 魔法攻击无效状态_942 = 942; // 魔法攻击无效化状态变体1
    public const uint 魔法攻击无效状态_3621 = 3621; // 魔法攻击无效化状态变体2
    
    /// <summary>
    /// 敌人无敌状态列表（包含敌人免疫伤害的状态ID）
    /// 用于判断是否需要停止攻击无敌状态的敌人
    /// </summary>
    public static readonly List<uint> 敌人无敌状态列表;
    
    // 其他战斗状态效果ID定义
    public const uint 愤怒的化身状态 = 2208;     // 愤怒的化身状态ID（影响伤害输出）
    public const uint 拘束状态 = 292;            // 拘束状态ID（无法移动/行动）
    public const uint 悲叹的化身状态 = 2209;     // 悲叹的化身状态ID（影响战斗状态）
    public const uint 青蛙状态 = 2671;           // 青蛙变身状态ID（无法使用技能）
    public const uint 加速度炸弹状态4144 = 4144; // 加速度炸弹状态变体1（特殊Debuff）
    public const uint 加速度炸弹状态3802 = 3802; // 加速度炸弹状态变体2
    public const uint 加速度炸弹状态3793 = 3793; // 加速度炸弹状态变体3
    public const uint 加速度炸弹状态1384 = 1384; // 加速度炸弹状态变体4
    public const uint 加速度炸弹状态2657 = 2657; // 加速度炸弹状态变体5
    public const uint 加速度炸弹状态1072 = 1072; // 加速度炸弹状态变体6
    public const uint 热病状态1 = 639;           // 热病状态变体1（持续伤害）
    public const uint 热病状态2 = 960;           // 热病状态变体2
    public const uint 热病状态3 = 1049;          // 热病状态变体3
    public const uint 热病状态4 = 1133;          // 热病状态变体4
    public const uint 热病状态5 = 1599;          // 热病状态变体5
    public const uint 热病状态6 = 3522;          // 热病状态变体6
    public const uint 魔法攻击无效状态942 = 942; // 魔法攻击无效化状态（重复定义，确保兼容性）
    public const uint 魔法攻击无效状态3621 = 3621; // 魔法攻击无效化状态（重复定义，确保兼容性）
    public const uint 逐渐升温状态 = 2898;       // 逐渐升温状态ID（技能增强相关）
    public const uint 即刻状态 = 167;            // 即刻状态ID（减少技能冷却时间）
    
    /// <summary>
    /// 无法造成伤害的状态列表（自身处于这些状态时无法对敌人造成伤害）
    /// </summary>
    public static readonly List<uint> 无法造成伤害状态列表;
    
    /// <summary>
    /// 加速度炸弹状态列表（包含各种加速度炸弹效果的状态ID）
    /// 属于危险Debuff，需要及时处理
    /// </summary>
    public static readonly List<uint> 加速度炸弹状态列表;
    
    /// <summary>
    /// 魔法无效化状态列表（自身处于这些状态时魔法攻击无效）
    /// 用于判断是否需要切换攻击方式
    /// </summary>
    public static readonly List<uint> 魔法无效化状态列表;
    
    /// <summary>
    /// 不可选中状态列表（目标处于这些状态时无法被选中）
    /// </summary>
    public static readonly List<uint> 不可选中状态列表;
    
    /// <summary>
    /// 无法发动技能的状态列表（自身处于这些状态时无法使用技能）
    /// </summary>
    public static readonly List<uint> 无法发动技能状态列表;

    /// <summary>
    /// 获取下一个GCD（全局冷却时间）技能的名称
    /// GCD是FF14中大多数技能共享的冷却时间，通常为2.5秒
    /// </summary>
    /// <param name="技能解析器列表">技能解析器数据列表，包含可用技能信息</param>
    /// <returns>下一个可用GCD技能的名称，无法确定则返回null</returns>
    public static string 获取下一个GCD技能名称(List<SlotResolverData> 技能解析器列表)
    {
        if (技能解析器列表 == null)
            return null;
        
        // 检查玩家自身和当前目标是否有效
        if (Core.Me == null || GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me) == null)
            return null;
        
        // 查找第一个可用的GCD技能（SlotMode=0表示GCD技能）
        SlotResolverData 目标技能解析器 = 技能解析器列表.FirstOrDefault<SlotResolverData>(
            解析器 => 解析器.SlotMode >= 0 && 解析器.SlotResolver.Check() >= 0);
        
        if (目标技能解析器 == null)
            return null;
        
        // 根据技能类型返回对应中文名称（基于武士职业技能）
        if (目标技能解析器.SlotResolver.GetType().Name == "SamuraiGCD_斩浪")
            return "奥义·斩浪";
        if (目标技能解析器.SlotResolver.GetType().Name == "SamuraiGCD_dot")
            return "彼岸花";
        return 目标技能解析器.SlotResolver.GetType().Name == "SamuraiGCD_Base" ? "基础攻击技能" : 
               目标技能解析器.SlotResolver.GetType().Name;
    }

    /// <summary>
    /// 重置所有职业的起手序列状态（战斗开始时的标准技能释放顺序）
    /// 适用于所有职业
    /// </summary>
    public static void 重置职业起手序列()
    {
        QT开关工具.设置开关状态("起手序列", false);    // 召唤师起手序列重置
    }

    /// <summary>
    /// 检查是否需要停手（暂停攻击）
    /// 用于判断目标处于无敌状态、自身状态异常等情况
    /// </summary>
    /// <returns>1表示需要停手，-1表示可以继续攻击</returns>
    public static int 检查是否需要停手()
    {
        // 检查主动停手指令或自动停手条件（多职业兼容）
        return (QT开关工具.获取开关状态("小停一下") ||
                //QX.召唤师.QT开关工具.获取开关状态("小停一下") ||
                (QT开关工具.获取开关状态("自动停手") &&
                 //QX.召唤师.QT开关工具.获取开关状态("自动停手") &&
                 GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me) != null && 
                 GameObjectExtension.CanAttack(GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me)) && 
                 (目标是否拥有其中的状态(敌人无敌状态列表) || 
                  自身存在其中状态剩余时间不足(无法造成伤害状态列表, 2) || 
                  自身存在其中状态剩余时间不足(加速度炸弹状态列表, 2)))) 
            ? 1 : -1;
    }

    /// <summary>
    /// 停手等待处理（预留实现，可添加等待逻辑）
    /// 当需要停手时执行的等待操作
    /// </summary>
    public static void 停手等待()
    {
    }

    /// <summary>
    /// 获取指定角色身上指定状态的剩余时间
    /// </summary>
    /// <param name="角色对象">目标角色（玩家或NPC）</param>
    /// <param name="状态ID">状态的数值ID</param>
    /// <returns>状态剩余时间（毫秒），-1表示无此状态</returns>
    public static int 获取状态剩余时间(IBattleChara 角色对象, uint 状态ID)
    {
        return Core.Resolve<MemApiBuff>().GetAuraTimeleft(角色对象, 状态ID, true);
    }

    /// <summary>
    /// 检查目标是否处于剧情状态（剧情中无法攻击/交互）
    /// </summary>
    /// <param name="目标对象">需要检查的目标（通常为NPC）</param>
    /// <returns>是否处于剧情状态</returns>
    public static bool 检查目标是否在剧情中(IBattleChara 目标对象)
    {
        bool 处于剧情状态 = false;
        ((IGameObject)目标对象).IsValid();  // 验证目标有效性（预留逻辑）
        return 处于剧情状态;
    }

    /// <summary>
    /// 检查角色死亡是否超过指定时间
    /// 用于判断是否需要优先复活长时间未复活的角色
    /// </summary>
    /// <param name="角色名称">角色的名称</param>
    /// <param name="时间阈值秒">时间阈值（秒）</param>
    /// <returns>死亡时间超过阈值返回true，否则返回false</returns>
    public static bool 检查角色死亡超时(string 角色名称, int 时间阈值秒)
    {
        DateTime 当前时间 = DateTime.Now;
        if (!角色死亡时间记录.ContainsKey(角色名称))
            return false;
        
        DateTime 死亡时间 = 角色死亡时间记录[角色名称];
        return (当前时间 - 死亡时间).TotalSeconds >= 时间阈值秒;
    }

    /// <summary>
    /// 更新角色的死亡时间记录（10秒内不重复更新，防止频繁触发）
    /// </summary>
    /// <param name="角色名称">角色的名称</param>
    public static void 更新角色死亡时间(string 角色名称)
    {
        DateTime 当前时间 = DateTime.Now;
        if (角色死亡时间记录.ContainsKey(角色名称))
        {
            DateTime 上次死亡时间 = 角色死亡时间记录[角色名称];
            if ((当前时间 - 上次死亡时间).TotalSeconds < 10.0)
                return;
            
            角色死亡时间记录[角色名称] = 当前时间;
        }
        else
        {
            角色死亡时间记录[角色名称] = 当前时间;
        }
    }

    /// <summary>
    /// 根据地图ID查询地图名称
    /// </summary>
    /// <param name="地图ID">地图的唯一标识ID</param>
    /// <returns>地图名称，未知地图返回"未知"</returns>
    public static string 根据ID查询地图名称(string 地图ID)
    {
        地图数据 地图数据 = 地图按资料片划分.GetMapById(地图ID);
        return 地图数据 != null ? 地图数据.地图名称 : "未知";
    }

    /// <summary>
    /// 记录救人操作日志（用于统计复活行为）
    /// 记录复活的时间、地点、目标和使用的技能
    /// </summary>
    /// <param name="被救角色名">被复活的角色名称</param>
    /// <param name="使用技能名">使用的复活技能名称</param>
    public static void 记录救人日志(string 被救角色名, string 使用技能名)
    {
        // 获取日志文件路径
        string 日志文件路径 = 公共配置.导随日志文件路径;

        // 获取当前区域信息并增加空值校验
        var 区域信息服务 = Core.Resolve<MemApiZoneInfo>();
        

        // 安全获取地图基准名称，增加空值保护
        string 地图基准名称 = string.Empty;
        
        

        // 获取副本名称并处理空值，使用三元运算符简化
        var 副本信息 = Core.Resolve<MemApiDuty>();
        string 副本名称 = string.IsNullOrEmpty(副本信息?.DutyName()) ? "空" : 副本信息.DutyName();
        
        // 清理旧日志（2025年4月12日前的日志文件）
        if (File.Exists(日志文件路径) && File.GetCreationTime(日志文件路径) < new DateTime(2025, 4, 12))
            File.Delete(日志文件路径);
        
        // 首次创建日志时写入表头
        if (!File.Exists(日志文件路径))
            File.WriteAllText(日志文件路径, "时间,地图ID,副本名,目标名,技能\n", Encoding.UTF8);
        
        // 构建日志内容（CSV格式）
        string 日志内容 = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss},{根据ID查询地图名称(地图基准名称)},{副本名称},{被救角色名},{使用技能名}\n";
        
        // 限制日志频率（3秒内不重复写入）
        if (上次日志时间.HasValue && (DateTime.Now - 上次日志时间.Value).TotalSeconds < 3.0)
            return;
        
        // 追加日志到文件
        File.AppendAllText(日志文件路径, 日志内容, Encoding.UTF8);
        上次日志时间 = new DateTime?(DateTime.Now);
    }

    /// <summary>
    /// 统计导随（随机任务）记录
    /// 导随是FF14中随机匹配的副本任务，这里统计指导者任务的次数
    /// </summary>
    /// <returns>今日导随次数和总导随次数的元组</returns>
    public static (int 今日次数, int 总次数) 统计导随记录()
    {
        string 导随记录文件路径 = 公共配置.导随日志文件路径;
        if (!File.Exists(导随记录文件路径))
            return (0, 0);
        
        DateTime 今日日期 = DateTime.Today;
        int 今日导随次数 = 0;
        int 总导随次数 = 0;
        
        // 读取导随记录文件（支持多进程读写）
        using (FileStream 文件流 = new FileStream(导随记录文件路径, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            using (StreamReader 读取器 = new StreamReader((Stream)文件流, Encoding.UTF8))
            {
                读取器.ReadLine();  // 跳过表头行
                
                int 行号 = 0;
                string 行内容;
                while ((行内容 = 读取器.ReadLine()) != null)
                {
                    ++行号;
                    string[] 字段数组 = 行内容.Split(',');
                    if (字段数组.Length >= 7)
                    {
                        // 处理可能的BOM头字符
                        字段数组[0] = 字段数组[0].Replace("\uFEFF", "");
                        
                        // 筛选"随机任务：指导者任务"并解析日期
                        if (string.Equals(字段数组[0].Trim(), "随机任务：指导者任务", StringComparison.OrdinalIgnoreCase) && 
                            DateTime.TryParseExact(字段数组[1], "yyyy-MM-dd", (IFormatProvider)CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime 记录日期))
                        {
                            总导随次数++;
                            if (记录日期.Date == 今日日期)
                                今日导随次数++;
                        }
                    }
                }
            }
        }
        
        return (今日导随次数, 总导随次数);
    }

    /// <summary>
    /// 统计赤魔法师相关记录
    /// 统计赤魔法师相关的战斗记录
    /// </summary>
    /// <returns>今日次数和总次数的元组</returns>
    public static (int 今日次数, int 总次数) 赤魔法师记录()
    {
        string 日志文件路径 = 公共配置.导随日志文件路径;
        if (!File.Exists(日志文件路径))
            return (0, 0);
        
        DateTime 今日日期 = DateTime.Today;
        int 今日次数 = 0;
        int 总次数 = 0;
        
        // 读取日志文件（支持多进程读写）
        using (FileStream 文件流 = new FileStream(日志文件路径, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        {
            using (StreamReader 读取器 = new StreamReader((Stream)文件流))
            {
                读取器.ReadLine();  // 跳过表头行
                
                string 行内容;
                while ((行内容 = 读取器.ReadLine()) != null)
                {
                    string[] 字段数组 = 行内容.Split(',');
                    
                    // 解析日期并统计（日志格式：时间,地图,副本,目标,技能）
                    if (字段数组.Length >= 5 && 
                        DateTime.TryParseExact(字段数组[0], "yyyy-MM-dd HH:mm:ss", (IFormatProvider)CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime 记录日期))
                    {
                        总次数++;
                        if (记录日期.Date == 今日日期)
                            今日次数++;
                    }
                }
            }
        }
        
        return (今日次数, 总次数);
    }

    /// <summary>
    /// 获取指定距离内的死亡玩家（用于复活优先级判断）
    /// 优先复活距离近的玩家
    /// </summary>
    /// <param name="搜索距离">搜索范围（单位：码）</param>
    /// <returns>找到的第一个符合条件的死亡玩家，未找到则返回null</returns>
    public static IBattleChara 查找范围内死亡玩家(int 搜索距离)
    {
        Dictionary<uint, IBattleChara> 范围内玩家列表 = new Dictionary<uint, IBattleChara>();
        
        // 遍历场景内所有对象，筛选玩家类型（ObjectKind=1表示玩家）
        foreach (IBattleChara 角色对象 in ((IEnumerable)ECHelper.Objects).OfType<IBattleChara>())
        {
            
            // 检查角色对象是否不为空，并且当将其转换为IGameObject接口后，
            // 其对象类型是否为玩家（Player）
            // 这样的判断可以避免空引用异常，同时确保我们处理的是玩家对象
            if (角色对象 != null && ((IGameObject)角色对象).ObjectKind == ObjectKind.Player)
            {
                // 计算碰撞半径总和（玩家自身与目标的碰撞体积）
                float 碰撞半径总和 = ((IGameObject)Core.Me).HitboxRadius + ((IGameObject)角色对象).HitboxRadius;
                
                // 检查是否在搜索范围内（三维距离计算）
                if ((double)GameObjectExtension.Distance((IGameObject)Core.Me, (IGameObject)角色对象, (DistanceMode)4) < (double)(搜索距离 - 1) + (double)碰撞半径总和)
                {
                    范围内玩家列表[((IGameObject)角色对象).EntityId] = 角色对象;
                }
            }
        }
        
        // 查找第一个死亡玩家（排除自身，且未处于复活保护状态）
        return 范围内玩家列表.FirstOrDefault<KeyValuePair<uint, IBattleChara>>(
            玩家 => !GameObjectExtension.HasAura(玩家.Value, 全职业Buffs定义.通用Buffs.复活, 0) &&  // 复活保护状态
                    ((IGameObject)玩家.Value).IsDead &&  // 确认已死亡
                    ((IGameObject)玩家.Value).Name.ToString() != ((IGameObject)Core.Me).Name.ToString()  // 排除自己
        ).Value;
    }

    /// <summary>
    /// 检查当前目标是否拥有指定状态列表中的任何一个状态
    /// </summary>
    /// <param name="状态列表">需要检查的状态ID列表</param>
    /// <param name="剩余时间阈值毫秒">状态剩余时间阈值（毫秒），默认0表示不检查时间</param>
    /// <returns>拥有任何一个状态则返回true</returns>
    public static bool 目标是否拥有其中的状态(List<uint> 状态列表, int 剩余时间阈值毫秒 = 0)
    {
        return GameObjectExtension.HasAnyAura(GameObjectExtension.GetCurrTarget((IBattleChara)Core.Me), 状态列表, 剩余时间阈值毫秒);
    }

    /// <summary>
    /// 检查自身是否拥有指定状态列表中的任何一个状态
    /// </summary>
    /// <param name="状态列表">需要检查的状态ID列表</param>
    /// <param name="剩余时间阈值毫秒">状态剩余时间阈值（毫秒），默认0表示不检查时间</param>
    /// <returns>拥有任何一个状态则返回true</returns>
    public static bool 自身存在其中状态(List<uint> 状态列表, int 剩余时间阈值毫秒 = 0)
    {
        return GameObjectExtension.HasAnyAura((IBattleChara)Core.Me, 状态列表, 剩余时间阈值毫秒);
    }

    /// <summary>
    /// 检查自身是否拥有指定状态列表中的任何一个状态，且剩余时间不足阈值
    /// 用于及时处理即将消失的关键状态
    /// </summary>
    /// <param name="状态列表">需要检查的状态ID列表</param>
    /// <param name="剩余时间阈值秒">剩余时间阈值（秒）</param>
    /// <returns>存在符合条件的状态则返回true</returns>
    public static bool 自身存在其中状态剩余时间不足(List<uint> 状态列表, int 剩余时间阈值秒)
    {
        IBattleChara 自身角色 = (IBattleChara)Core.Me;
        if (自身角色 == null || 状态列表 == null || 状态列表.Count == 0)
            return false;
        
        foreach (uint 状态ID in 状态列表)
        {
            int 剩余时间毫秒 = 获取状态剩余时间(自身角色, 状态ID);
            // 转换为毫秒比较（剩余时间>0且<阈值）
            if (剩余时间毫秒 > 0 && 剩余时间毫秒 < 剩余时间阈值秒 * 1000)
                return true;
        }
        
        return false;
    }

    /// <summary>
    /// 检查目标是否拥有指定的单个状态
    /// </summary>
    /// <param name="目标对象">需要检查的目标</param>
    /// <param name="状态ID">状态的数值ID</param>
    /// <returns>拥有该状态则返回true</returns>
    public static bool 检查目标是否有状态(IBattleChara 目标对象, uint 状态ID)
    {
        return GameObjectExtension.HasAura(目标对象, 状态ID, 0);
    }

    /// <summary>
    /// 检查目标是否可见或在技能有效范围内（用于判断技能是否可释放）
    /// </summary>
    /// <param name="技能ID">技能的数值ID</param>
    /// <returns>可见或在范围内则返回true</returns>
    public static bool 检查目标是否在技能范围内(uint 技能ID)
    {
        bool 结果;
        switch (Core.Resolve<MemApiSpell>().GetActionInRangeOrLoS(技能ID))
        {
            case 562:  // 范围内且可见
            case 566:  // 范围内（部分遮挡但可释放）
                结果 = true;
                break;
            default:
                结果 = false;
                break;
        }
        return 结果;
    }

    /// <summary>
    /// 静态构造函数，初始化各种状态列表（FF14状态ID集合）
    /// 按功能分类存储游戏中各种状态的ID，用于快速查询和判断
    /// </summary>
    static 辅助类()
    {
        // 初始化无敌状态列表
        int 无敌状态数量 = 6;
        List<uint> 无敌状态 = new List<uint>(无敌状态数量);
        CollectionsMarshal.SetCount<uint>(无敌状态, 无敌状态数量);
        Span<uint> 无敌状态数组 = CollectionsMarshal.AsSpan<uint>(无敌状态);
        int 索引 = 0;
        无敌状态数组[索引] = 死而不僵状态;    // 死而不僵
        无敌状态数组[++索引] = 行尸走肉状态;    // 行尸走肉
        无敌状态数组[++索引] = 出生入死状态;    // 出生入死
        无敌状态数组[++索引] = 死斗状态;        // 死斗
        无敌状态数组[++索引] = 超火流星状态;    // 超火流星
        无敌状态数组[++索引] = 神圣领域状态;    // 神圣领域
        无敌状态列表 = 无敌状态;

        // 初始化真无敌状态列表（强效无敌）
        int 真无敌状态数量 = 2;
        List<uint> 真无敌状态 = new List<uint>(真无敌状态数量);
        CollectionsMarshal.SetCount<uint>(真无敌状态, 真无敌状态数量);
        Span<uint> 真无敌状态数组 = CollectionsMarshal.AsSpan<uint>(真无敌状态);
        索引 = 0;
        真无敌状态数组[索引] = 超火流星状态;  // 超火流星
        真无敌状态数组[++索引] = 神圣领域状态;  // 神圣领域
        真无敌状态列表 = 真无敌状态;

        // 初始化假无敌状态列表（条件无敌）
        int 假无敌状态数量 = 4;
        List<uint> 假无敌状态 = new List<uint>(假无敌状态数量);
        CollectionsMarshal.SetCount<uint>(假无敌状态, 假无敌状态数量);
        Span<uint> 假无敌状态数组 = CollectionsMarshal.AsSpan<uint>(假无敌状态);
        索引 = 0;
        假无敌状态数组[索引] = 死而不僵状态;   // 死而不僵
        假无敌状态数组[++索引] = 行尸走肉状态;   // 行尸走肉
        假无敌状态数组[++索引] = 出生入死状态;   // 出生入死
        假无敌状态数组[++索引] = 死斗状态;       // 死斗
        假无敌状态列表 = 假无敌状态;

        // 初始化敌人无敌状态列表
        int 敌人无敌状态数量 = 22;
        List<uint> 敌人无敌状态 = new List<uint>(敌人无敌状态数量);
        CollectionsMarshal.SetCount<uint>(敌人无敌状态, 敌人无敌状态数量);
        Span<uint> 敌人无敌状态数组 = CollectionsMarshal.AsSpan<uint>(敌人无敌状态);
        索引 = 0;
        敌人无敌状态数组[索引] = 无敌效果_325;    // 无敌效果325
        敌人无敌状态数组[++索引] = 无敌效果_529;    // 无敌效果529
        敌人无敌状态数组[++索引] = 无敌效果_656;    // 无敌效果656
        敌人无敌状态数组[++索引] = 无敌效果_671;    // 无敌效果671
        敌人无敌状态数组[++索引] = 无敌效果_775;    // 无敌效果775
        敌人无敌状态数组[++索引] = 无敌效果_776;    // 无敌效果776
        敌人无敌状态数组[++索引] = 无敌效果_969;    // 无敌效果969
        敌人无敌状态数组[++索引] = 无敌效果_981;    // 无敌效果981
        敌人无敌状态数组[++索引] = 无敌效果_1570;   // 无敌效果1570
        敌人无敌状态数组[++索引] = 无敌效果_1697;   // 无敌效果1697
        敌人无敌状态数组[++索引] = 无敌效果_1829;  // 无敌效果1829
        敌人无敌状态数组[++索引] = 土神之心石状态; // 土神的心石
        敌人无敌状态数组[++索引] = 纯正神圣领域状态; // 纯正神圣领域
        敌人无敌状态数组[++索引] = 冥界行状态;     // 冥界行
        敌人无敌状态数组[++索引] = 风神障壁状态;   // 风神障壁
        敌人无敌状态数组[++索引] = 不死救赎状态;   // 不死救赎
        敌人无敌状态数组[++索引] = 出生入死状态;   // 出生入死
        敌人无敌状态数组[++索引] = 死而不僵状态;   // 死而不僵
        敌人无敌状态数组[++索引] = 行尸走肉状态;   // 行尸走肉
        敌人无敌状态数组[++索引] = 出生入死状态;   // 出生入死（重复确保覆盖）
        敌人无敌状态数组[++索引] = 死斗状态;       // 死斗
        敌人无敌状态数组[++索引] = 超火流星状态;   // 超火流星
        敌人无敌状态列表 = 敌人无敌状态;

        // 初始化无法造成伤害状态列表
        int 无法造成伤害状态数量 = 10;
        List<uint> 无法造成伤害状态 = new List<uint>(无法造成伤害状态数量);
        CollectionsMarshal.SetCount<uint>(无法造成伤害状态, 无法造成伤害状态数量);
        Span<uint> 无法造成伤害状态数组 = CollectionsMarshal.AsSpan<uint>(无法造成伤害状态);
        索引 = 0;
        无法造成伤害状态数组[索引] = 愤怒的化身状态; // 愤怒的化身
        无法造成伤害状态数组[++索引] = 悲叹的化身状态; // 悲叹的化身
        无法造成伤害状态数组[++索引] = 青蛙状态;       // 青蛙变身
        无法造成伤害状态数组[++索引] = 拘束状态;       // 拘束
        无法造成伤害状态数组[++索引] = 热病状态1;       // 热病1
        无法造成伤害状态数组[++索引] = 热病状态2;       // 热病2
        无法造成伤害状态数组[++索引] = 热病状态3;       // 热病3
        无法造成伤害状态数组[++索引] = 热病状态4;       // 热病4
        无法造成伤害状态数组[++索引] = 热病状态5;       // 热病5
        无法造成伤害状态数组[++索引] = 热病状态6;       // 热病6
        无法造成伤害状态列表 = 无法造成伤害状态;

        // 初始化加速度炸弹状态列表
        int 加速度炸弹状态数量 = 6;
        List<uint> 加速度炸弹状态 = new List<uint>(加速度炸弹状态数量);
        CollectionsMarshal.SetCount<uint>(加速度炸弹状态, 加速度炸弹状态数量);
        Span<uint> 加速度炸弹状态数组 = CollectionsMarshal.AsSpan<uint>(加速度炸弹状态);
        索引 = 0;
        加速度炸弹状态数组[索引] = 加速度炸弹状态4144; // 加速度炸弹4144
        加速度炸弹状态数组[++索引] = 加速度炸弹状态3802; // 加速度炸弹3802
        加速度炸弹状态数组[++索引] = 加速度炸弹状态3793; // 加速度炸弹3793
        加速度炸弹状态数组[++索引] = 加速度炸弹状态1384; // 加速度炸弹1384
        加速度炸弹状态数组[++索引] = 加速度炸弹状态2657; // 加速度炸弹2657
        加速度炸弹状态数组[++索引] = 加速度炸弹状态1072; // 加速度炸弹1072
        加速度炸弹状态列表 = 加速度炸弹状态;

        // 初始化魔法无效化状态列表
        int 魔法无效化状态数量 = 2;
        List<uint> 魔法无效化状态 = new List<uint>(魔法无效化状态数量);
        CollectionsMarshal.SetCount<uint>(魔法无效化状态, 魔法无效化状态数量);
        Span<uint> 魔法无效化状态数组 = CollectionsMarshal.AsSpan<uint>(魔法无效化状态);
        索引 = 0;
        魔法无效化状态数组[索引] = 魔法攻击无效状态942;  // 魔法攻击无效化942
        魔法无效化状态数组[++索引] = 魔法攻击无效状态3621; // 魔法攻击无效化3621
        魔法无效化状态列表 = 魔法无效化状态;

        // 初始化不可选中状态列表
        int 不可选中状态数量 = 1;
        List<uint> 不可选中状态 = new List<uint>(不可选中状态数量);
        CollectionsMarshal.SetCount<uint>(不可选中状态, 不可选中状态数量);
        CollectionsMarshal.AsSpan<uint>(不可选中状态)[0] = 拘束状态;  // 拘束状态（无法选中）
        不可选中状态列表 = 不可选中状态;

        // 初始化无法发动技能状态列表
        int 无法发动技能状态数量 = 2;
        List<uint> 无法发动技能状态 = new List<uint>(无法发动技能状态数量);
        CollectionsMarshal.SetCount<uint>(无法发动技能状态, 无法发动技能状态数量);
        Span<uint> 无法发动技能状态数组 = CollectionsMarshal.AsSpan<uint>(无法发动技能状态);
        索引 = 0;
        无法发动技能状态数组[索引] = 青蛙状态;  // 青蛙变身（无法用技能）
        无法发动技能状态数组[++索引] = 拘束状态;  // 拘束（无法用技能）
        无法发动技能状态列表 = 无法发动技能状态;
    }
}
