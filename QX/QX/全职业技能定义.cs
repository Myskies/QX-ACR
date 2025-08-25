using System.Collections.Generic;
using AEAssist.CombatRoutine;

namespace QX;

/// <summary>
/// 通用技能定义
/// </summary>
public static class 远程魔法职业通用技能
{
    public const uint 昏乱 = 7560;
    public const uint 催眠 = 25880;       
    public const uint 醒梦 = 7562;     
    public const uint 即刻咏唱 = 7561;       
    public const uint 沉稳咏唱 = 7559;       
    
}

/// <summary>
/// 坦克通用技能定义
/// </summary>
public static class 坦克通用技能
{
    #region 基础版本 (1.0-2.0)
    public const uint 铁壁 = 7531;             
    public const uint 挑衅 = 7533;             
    public const uint 报复 = 7535;             
    public const uint 推卸 = 7537;             
    public const uint 打断 = 7538;             
    public const uint 低踢 = 7540;             
    #endregion
}

/// <summary>
/// 圣骑士技能定义
/// </summary>
public static class 圣骑士技能
{
    #region 基础版本 (1.0-2.0)
    public const uint 哨兵 = 17;              
    public const uint 战斗意志 = 20;          
    public const uint 掩护 = 27;              
    public const uint 神圣领域 = 30;          
    public const uint 盾击 = 3542;             
    public const uint 轻蔑之环 = 23;          
    public const uint 灵魂之内 = 29;          
    public const uint 钢铁意志 = 28;          
    public const uint Clemency = 3541;        
    public const uint 快速剑 = 9;              
    public const uint 暴乱剑 = 15;            
    public const uint 盾牌猛击 = 16;          
    public const uint 哈罗妮之怒 = 21;         
    public const uint 盾牌投掷 = 24;          
    public const uint 刺穿之刃 = 3538;        
    public const uint 皇家权威 = 3539;        
    public const uint 壁垒 = 22;              
    #endregion

    #region 3.0 苍穹之禁城
    public const uint 神圣帷幕 = 3540;        
    public const uint 全蚀 = 7381;             
    public const uint 干预 = 7382;            
    public const uint 神圣之灵 = 7384;        
    public const uint 安魂 = 7383;             
    public const uint 武器长廊 = 7385;        
    #endregion

    #region 4.0 红莲之狂潮
    public const uint 光辉 = 16457;           
    public const uint 神圣圆环 = 16458;       
    public const uint 介入 = 16461;           
    public const uint 赎罪 = 16460;           
    public const uint 圣环 = 16459;            
    #endregion

    #region 5.0 暗影之逆焰
    public const uint 神圣盾击 = 25746;       
    public const uint 赎罪灾击 = 25747;       
    public const uint 信仰之刃 = 25748;      
    public const uint 真理之刃 = 25749;      
    public const uint 勇气之刃 = 25750;      
    #endregion
}

/// <summary>
/// 暗黑骑士技能定义
/// </summary>
public static class 暗黑骑士技能
{
    #region 3.0 苍穹之禁城
    public const uint 重斩 = 3617;             
    public const uint 释放 = 3621;             
    public const uint 虹吸打击 = 3623;         
    public const uint 无慈悲 = 3624;           
    public const uint 血之武器 = 3625;         
    public const uint grit = 3629;              
    public const uint 噬魂者 = 3632;           
    public const uint 黑暗思维 = 3634;         
    public const uint 暗影之墙 = 3636;         
    public const uint 活死人 = 3638;           
    public const uint 盐碱地 = 3639;           
    public const uint 下刺 = 3640;             
    public const uint 深渊汲取 = 3641;         
    public const uint 雕刻与吐息 = 3643;       
    #endregion

    #region 4.0 红莲之狂潮
    public const uint 谵妄 = 7390;              
    public const uint 寂静 = 7391;             
    public const uint 溅血者 = 7392;           
    public const uint 最黑之夜 = 7393;         
    #endregion

    #region 5.0 暗影之逆焰
    public const uint 黑暗洪流 = 16466;        
    public const uint 黑暗边缘 = 16467;        
    public const uint 坚定灵魂 = 16468;        
    public const uint 暗影洪流 = 16469;        
    public const uint 暗影边缘 = 16470;        
    public const uint 黑暗传教士 = 16471;     
    public const uint 活影 = 16472;            
    #endregion

    #region 6.0 晓月之终焉
    public const uint 奉献 = 25754;            
    public const uint 暗影使者 = 25757;       
    public const uint 盐碱与黑暗 = 25755;     
    #endregion
}

/// <summary>
/// 战士技能定义
/// </summary>
public static class 战士技能
{
    #region 基础版本 (1.0-2.0)
    public const uint 重挥 = 31;                
    public const uint 致残 = 37;                
    public const uint 狂怒 = 38;                
    public const uint 战斗悸动 = 40;            
    public const uint overpower = 41;           
    public const uint 风暴路径 = 42;            
    public const uint 死斗 = 43;                
    public const uint 复仇 = 44;                
    public const uint 风暴之眼 = 45;            
    public const uint 飞斧 = 46;                
    public const uint 坚守 = 48;                
    public const uint 内心野兽 = 49;            // 内心野兽，战士技能，高伤害单体技能
    public const uint 钢铁旋风 = 51;            // 钢铁旋风，战士技能，范围高伤害技能
    public const uint 激怒 = 52;                // 激怒，战士技能，恢复怒气
    public const uint 无情劈砍 = 3549;          // 无情劈砍，战士技能，强化版内心野兽
    public const uint 毁灭 = 3550;              // 毁灭，战士技能，强化版钢铁旋风
    public const uint 原始直觉 = 3551;          // 原始直觉，战士技能，附加护盾
    public const uint 平衡 = 3552;              // 平衡，战士技能，恢复生命值
    #endregion

    #region 3.0 苍穹之禁城
    public const uint 突击 = 7386;              // 突击，战士技能，快速移动并攻击
    public const uint 动荡 = 7387;              // 动荡，战士技能，范围伤害技能
    public const uint 摆脱 = 7388;              // 摆脱，战士技能，解除自身异常状态
    public const uint 内心释放 = 7389;          // 内心释放，战士技能，无需怒气使用技能
    #endregion

    #region 4.0 红莲之狂潮
    public const uint 秘银风暴 = 16462;         // 秘银风暴，战士技能，范围连击技能
    public const uint 内心混沌 = 16465;         // 内心混沌，战士技能，强化版无情劈砍
    public const uint 混沌旋风 = 16463;         // 混沌旋风，战士技能，强化版毁灭
    public const uint 新生闪光 = 16464;         // 新生闪光，战士技能，消耗怒气治疗
    #endregion

    #region 5.0 暗影之逆焰
    public const uint 嗜血 = 25751;             // 嗜血，战士技能，恢复生命值并附加护盾
    public const uint 造山运动 = 25752;         // 造山运动，战士技能，范围控制技能
    public const uint 原始撕裂 = 25753;         // 原始撕裂，战士技能，高伤害范围技能
    #endregion
}

/// <summary>
/// 枪刃技能定义
/// </summary>
public static class 枪刃技能
{
    #region 4.0 红莲之狂潮
    public const uint 锐利边缘 = 16137;        // 锐利边缘，枪刃技能，基础单体攻击
    public const uint 毫不留情 = 16138;        // 毫不留情，枪刃技能，提升自身伤害
    public const uint 残酷外壳 = 16139;        // 残酷外壳，枪刃技能，附加护盾的攻击
    public const uint 伪装 = 16140;             // 伪装，枪刃技能，降低受到的伤害
    public const uint 恶魔切片 = 16141;        // 恶魔切片，枪刃技能，范围攻击
    public const uint 皇家守卫 = 16142;        // 皇家守卫，枪刃技能，进入坦克姿态
    public const uint 闪电射击 = 16143;        // 闪电射击，枪刃技能，远程攻击
    public const uint 危险区域 = 16144;        // 危险区域，枪刃技能，范围伤害技能
    public const uint 坚固枪管 = 16145;        // 坚固枪管，枪刃技能，单体连击终结技
    public const uint 撕咬 = 16146;             // 撕咬，枪刃技能，单体连击技能
    public const uint 野蛮爪击 = 16147;         // 野蛮爪击，枪刃技能，单体连击技能
    public const uint 星云 = 16148;            // 星云，枪刃技能，附加护盾
    public const uint 恶魔屠杀 = 16149;        // 恶魔屠杀，枪刃技能，强化版恶魔切片
    public const uint 邪恶爪牙 = 16150;        // 邪恶爪牙，枪刃技能，强化版撕咬
    public const uint 极光 = 16151;            // 极光，枪刃技能，恢复生命值
    public const uint 超级闪避 = 16152;        // 超级闪避，枪刃技能，使自身无敌
    public const uint 音速破击 = 16153;        // 音速破击，枪刃技能，范围伤害技能
    public const uint 粗暴分割 = 16154;        // 粗暴分割，枪刃技能，快速移动并攻击
    public const uint 连续 = 16155;             // 连续，枪刃技能，连击强化效果
    public const uint 颈动脉撕裂 = 16156;      // 颈动脉撕裂，枪刃技能，连续攻击技能
    public const uint 腹部撕裂 = 16157;        // 腹部撕裂，枪刃技能，连续攻击技能
    public const uint 眼球剜除 = 16158;        // 眼球剜除，枪刃技能，连续攻击终结技
    public const uint 弓形冲击 = 16159;        // 弓形冲击，枪刃技能，范围控制技能
    public const uint 光之核心 = 16160;        // 光之核心，枪刃技能，提升团队防御
    public const uint 石之核心 = 16161;        // 石之核心，枪刃技能，为队友附加护盾
    public const uint 爆发打击 = 16162;        // 爆发打击，枪刃技能，高伤害单体技能
    public const uint 命运圆环 = 16163;        // 命运圆环，枪刃技能，范围高伤害技能
    public const uint 血宴 = 16164;             // 血宴，枪刃技能，恢复资源并强化攻击
    public const uint 爆破区域 = 16165;        // 爆破区域，枪刃技能，强化版危险区域
    #endregion

    #region 5.0 暗影之逆焰
    public const uint 刚玉之心 = 25758;        // 刚玉之心，枪刃技能，强化版石之核心
    public const uint 双重下注 = 25760;        // 双重下注，枪刃技能，提升伤害但增加受到的伤害
    public const uint 超高速 = 25759;          // 超高速，枪刃技能，提升攻击速度
    #endregion
}

/// <summary>
/// 白魔法师技能定义
/// </summary>
public static class 白魔法师技能
{
    #region 基础版本 (1.0-2.0)
    public const uint 石 = 119;                 // 石，白魔法师技能，石属性攻击
    public const uint 治疗 = 120;              // 治疗，白魔法师技能，单体治疗
    public const uint 风 = 121;                 // 风，白魔法师技能，风属性攻击
    public const uint 愈疗 = 124;               // 愈疗，白魔法师技能，范围治疗
    public const uint 复活 = 125;               // 复活，白魔法师技能，复活队友
    public const uint 石II = 127;               // 石II，白魔法师技能，强化版石
    public const uint 治疗III = 131;            // 治疗III，白魔法师技能，大范围治疗
    public const uint 风II = 132;               // 风II，白魔法师技能，强化版风
    public const uint 愈疗II = 133;             // 愈疗II，白魔法师技能，范围持续治疗
    public const uint 治疗II = 135;             // 治疗II，白魔法师技能，强化版治疗
    public const uint 心灵专注 = 136;           // 心灵专注，白魔法师技能，提升施法速度
    public const uint 再生 = 137;               // 再生，白魔法师技能，持续治疗
    public const uint 神圣 = 139;               // 神圣，白魔法师技能，范围神圣伤害
    public const uint 祝福 = 140;               // 祝福，白魔法师技能，大幅恢复目标生命值
    public const uint 石III = 3568;             // 石III，白魔法师技能，强化版石II
    public const uint 庇护所 = 3569;            // 庇护所，白魔法师技能，范围内持续治疗
    public const uint tetragrammaton = 3570;    // tetragrammaton，白魔法师技能，高单体治疗
    public const uint 神圣领域2 = 3571;         // 神圣领域，白魔法师技能，范围伤害并治疗
    #endregion

    #region 3.0 苍穹之禁城
    public const uint 稀薄空气 = 7430;          // 稀薄空气，白魔法师技能，降低魔力消耗
    public const uint 石IV = 7431;              // 石IV，白魔法师技能，强化版石III
    public const uint 神圣恩赐 = 7432;         // 神圣恩赐，白魔法师技能，为目标附加护盾
    public const uint 全面赦免 = 7433;         // 全面赦免，白魔法师技能，提升治疗效果
    #endregion

    #region 4.0 红莲之狂潮
    public const uint 慰藉 = 16531;             // 慰藉，白魔法师技能，消耗百合的单体治疗
    public const uint 神祝 = 16532;             // 神祝，白魔法师技能，持续神圣伤害
    public const uint 眩光 = 16533;             // 眩光，白魔法师技能，强化版石IV
    public const uint 狂喜 = 16534;             // 狂喜，白魔法师技能，消耗百合的范围治疗
    public const uint 苦难 = 16535;             // 苦难，白魔法师技能，消耗百合的范围伤害
    public const uint 节制 = 16536;             // 节制，白魔法师技能，提升治疗效果
    #endregion

    #region 5.0 暗影之逆焰
    public const uint 眩光III = 25859;          // 眩光III，白魔法师技能，强化版眩光
    public const uint 神圣III = 25860;          // 神圣III，白魔法师技能，强化版神圣
    public const uint 水幕 = 25861;             // 水幕，白魔法师技能，团队护盾
    public const uint 钟声仪式 = 25862;         // 钟声仪式，白魔法师技能，铃铛治疗效果
    #endregion
}

/// <summary>
/// 学者技能定义
/// </summary>
public static class 学者技能
{
    #region 3.0 苍穹之禁城
    public const uint 生物 = 17864;             // 生物，学者技能，持续伤害
    public const uint 生物II = 17865;           // 生物II，学者技能，强化版生物
    public const uint 毁灭 = 17869;             // 毁灭，学者技能，基础攻击
    public const uint 毁灭II = 17870;           // 毁灭II，学者技能，强化版毁灭
    public const uint 焚烧 = 3584;              // 焚烧，学者技能，单体攻击
    public const uint 以太流 = 166;             // 以太流，学者技能，获取以太槽
    public const uint 能量吸收II = 167;         // 能量吸收II，学者技能，吸收能量并恢复以太
    public const uint 消散 = 3587;              // 消散，学者技能，消耗以太槽强化宠物
    public const uint 顺疗 = 185;               // 顺疗，学者技能，单体治疗并附加护盾
    public const uint 群疗 = 186;               // 群疗，学者技能，范围治疗并附加护盾
    public const uint 神圣土壤 = 188;          // 神圣土壤，学者技能，范围内持续治疗
    public const uint 治愈 = 189;               // 治愈，学者技能，消耗以太槽治疗
    public const uint 物理治疗 = 190;           // 物理治疗，学者基础治疗技能
    public const uint 不屈 = 3583;              // 不屈，学者技能，范围治疗
    public const uint 部署战术 = 3585;          // 部署战术，学者技能，扩散目标身上的护盾
    public const uint 紧急战术 = 3586;          // 紧急战术，学者技能，将护盾转换为治疗
    #endregion

    #region 4.0 红莲之狂潮
    public const uint 焚烧II = 7435;            // 焚烧II，学者技能，强化版焚烧
    public const uint 预感 = 7434;              // 预感，学者技能，预先治疗技能
    public const uint 连锁策略 = 7436;          // 连锁策略，学者技能，降低目标受到的伤害
    public const uint 以太契约 = 7437;          // 以太契约，学者技能，与宠物共享生命值
    public const uint 解除联合 = 7869;          // 解除联合，学者技能，解除与宠物的契约
    public const uint 低语黎明 = 16537;         // 低语黎明，学者技能，宠物的范围治疗
    public const uint 妖精光辉 = 16538;         // 妖精光辉，学者技能，宠物的团队伤害提升
    public const uint 战争艺术 = 16539;         // 战争艺术，学者技能，范围攻击
    public const uint 生物溶解 = 16540;         // 生物溶解，学者技能，强化生物效果
    public const uint 焚烧III = 16541;          // 焚烧III，强化版焚烧II
    public const uint 背诵 = 16542;             // 背诵，学者技能，使下一个技能无需消耗
    public const uint 妖精祝福 = 16543;         // 妖精祝福，学者技能，宠物的单体治疗
    public const uint 召唤炽天使 = 16545;       // 召唤炽天使，学者技能，召唤炽天使协助治疗
    public const uint 安慰 = 16546;             // 安慰，学者技能，炽天使的治疗技能
    public const uint 召唤伊欧斯 = 17215;       // 召唤伊欧斯，学者技能，召唤伊欧斯
    public const uint 召唤赛莲 = 17216;         // 召唤赛莲，学者技能，召唤赛莲
    #endregion

    #region 5.0 暗影之逆焰
    public const uint 焚烧IV = 25865;           // 焚烧IV，强化版焚烧III
    public const uint 战争艺术II = 25866;       // 战争艺术II，学者技能，强化版战争艺术
    public const uint 伸长 = 25867;             // 伸长，学者技能，提升治疗范围
    public const uint 权宜之计 = 25868;         // 权宜之计，学者技能，团队快速治疗
    #endregion
}

/// <summary>
/// 占星术士技能定义
/// </summary>
public static class 占星术士技能
{
    #region 3.0 苍穹之禁城
    public const uint 抽卡 = 3590;              // 抽卡，占星术士技能，抽取命运卡牌
    public const uint 重抽 = 3593;              // 重抽，占星术士技能，重新抽取卡牌
    public const uint 吉星 = 3594;              // 吉星，占星术士技能，恢复单体目标生命值
    public const uint 相位吉星 = 3595;         // 相位吉星，占星术士技能，附带护盾的单体治疗
    public const uint 凶星 = 3596;              // 凶星，占星术士技能，对目标造成伤害
    public const uint 凶星II = 3598;            // 凶星II，占星术士技能，强化版凶星
    public const uint 燃烧 = 3599;              // 燃烧，占星术士技能，对目标造成持续伤害
    public const uint 太阳 = 3600;              // 太阳，占星术士技能，恢复范围内队友生命值
    public const uint 相位太阳 = 3601;         // 相位太阳，占星术士技能，附带护盾的范围治疗
    public const uint 升天 = 3603;              // 升天，占星术士技能，复活倒地的队友
    public const uint 光速 = 3606;              // 光速，占星术士技能，提升施法速度
    public const uint 燃烧II = 3608;            // 燃烧II，占星术士技能，强化版燃烧
    public const uint 吉星II = 3610;            // 吉星II，占星术士技能，强化版吉星
    public const uint 星界同步 = 3612;         // 星界同步，占星术士技能，提升对目标的治疗效果
    public const uint 群体无意识 = 3613;       // 群体无意识，占星术士技能，为范围内队友附加伤害减免
    public const uint 必要尊严 = 3614;         // 必要尊严，占星术士技能，根据目标生命值恢复血量
    public const uint 引力 = 3615;             // 引力，占星术士技能，对范围内敌人造成伤害
    public const uint 平衡 = 4401;              // 平衡，占星术士卡牌，提升目标伤害
    public const uint 箭矢 = 4402;              // 箭矢，占星术士卡牌，提升目标攻击速度
    public const uint 长枪 = 4403;              // 长枪，占星术士卡牌，提升目标暴击率
    public const uint 树干 = 4404;              // 树干，占星术士卡牌，降低目标受到的伤害
    public const uint 水罐 = 4405;              // 水罐，占星术士卡牌，提升目标魔力恢复
    public const uint 尖塔 = 4406;              // 尖塔，占星术士卡牌，提升目标生命值恢复
    #endregion

    #region 4.0 红莲之狂潮
    public const uint 大地星 = 7439;            // 大地星，占星术士技能，生成大地星恢复队友生命值
    public const uint 凶星III = 7442;           // 凶星III，占星术士技能，强化版凶星II
    public const uint 小奥秘卡 = 7443;         // 小奥秘卡，占星术士技能，使用小型卡牌
    public const uint 王冠领主 = 7444;         // 王冠领主，占星术士技能，召唤王冠领主
    public const uint 王冠女士 = 7445;         // 王冠女士，占星术士技能，召唤王冠女士
    public const uint 星体引爆 = 8324;         // 星体引爆，占星术士技能，引爆大地星造成治疗
    public const uint 收回 = 9629;              // 收回，占星术士技能，收回已打出的卡牌
    #endregion

    #region 5.0 暗影之逆焰
    public const uint 占卜 = 16552;             // 占卜，占星术士技能，提升团队伤害
    public const uint 天体对冲 = 16553;        // 天体对冲，占星术士技能，对范围内敌人造成伤害并治疗队友
    public const uint 燃烧III = 16554;          // 燃烧III，占星术士技能，强化版燃烧II
    public const uint 凶星IV = 16555;           // 凶星IV，占星术士技能，强化版凶星III
    public const uint 天体交叉 = 16556;        // 天体交叉，占星术士技能，为队友附加护盾
    public const uint 星象 = 16557;             // 星象，占星术士技能，预测并提升治疗效果
    public const uint 中立领域 = 16559;        // 中立领域，占星术士技能，提升自身治疗效果
    public const uint 演奏 = 17055;             // 演奏，占星术士技能，使用奥秘卡效果
    #endregion

    #region 6.0 晓月之终焉
    public const uint 星天动 = 25870;           // 星天动，占星术士技能，强化卡牌效果
    public const uint 王冠演奏 = 25869;        // 王冠演奏，占星术士技能，王冠卡牌的演奏效果
    public const uint 升华 = 25873;             // 升华，占星术士技能，提升治疗量
    public const uint 宏观宇宙 = 25874;        // 宏观宇宙，占星术士技能，大范围治疗技能
    public const uint 微观宇宙 = 25874;        // 微观宇宙，占星术士技能，单体强化治疗
    public const uint 陨落凶星 = 25871;        // 陨落凶星，占星术士技能，范围伤害技能
    public const uint 引力II = 25872;          // 引力II，占星术士技能，强化版引力
    #endregion
}

/// <summary>
/// 贤者技能定义
/// </summary>
public static class 贤者技能
{
    #region 6.0 晓月之终焉
    public const uint 剂量 = 24283;             // 剂量，贤者技能，基础攻击技能
    public const uint 诊断 = 24284;             // 诊断，贤者技能，单体治疗
    public const uint 卡迪亚 = 24285;           // 卡迪亚，贤者技能，为目标附加卡迪亚效果
    public const uint 预后 = 24286;             // 预后，贤者技能，范围治疗
    public const uint 复活 = 24287;             // 复活，贤者技能，复活队友
    public const uint 菲西斯 = 24288;           // 菲西斯，贤者技能，团队持续治疗
    public const uint 菲西斯II = 24302;         // 菲西斯II，贤者技能，强化版菲西斯
    public const uint 黏液 = 24289;             // 黏液，贤者技能，范围攻击
    public const uint 黏液II = 24307;           // 黏液II，贤者技能，强化版黏液
    public const uint 黏液III = 24313;          // 黏液III，贤者技能，强化版黏液II
    public const uint 优克拉西亚 = 24290;      // 优克拉西亚，贤者技能，强化下一个技能
    public const uint 优克拉西亚诊断 = 24291;  // 优克拉西亚诊断，贤者技能，强化版诊断
    public const uint 优克拉西亚预后 = 24292;  // 优克拉西亚预后，贤者技能，强化版预后
    public const uint 优克拉西亚剂量 = 24293;  // 优克拉西亚剂量，贤者技能，强化版剂量
    public const uint 索特里亚 = 24294;         // 索特里亚，贤者技能，提升卡迪亚效果
    public const uint 德鲁奥科尔 = 24296;       // 德鲁奥科尔，贤者技能，恢复资源并治疗
    public const uint 体液失调 = 24297;         // 体液失调，贤者技能，范围伤害
    public const uint 凯拉科尔 = 24298;         // 凯拉科尔，贤者技能，范围治疗
    public const uint 伊克索科尔 = 24299;       // 伊克索科尔，贤者技能，降低范围内敌人伤害
    public const uint 佐伊 = 24300;             // 佐伊，贤者技能，使下一个治疗技能效果最大化
    public const uint 百事 = 24301;             // 百事，贤者技能，触发卡迪亚的额外治疗
    public const uint 陶罗科尔 = 24303;         // 陶罗科尔，贤者技能，为目标附加护盾
    public const uint 毒素 = 24304;             // 毒素，贤者技能，根据资源造成伤害
    public const uint 毒素II = 24316;           // 毒素II，贤者技能，强化版毒素
    public const uint 海玛 = 24305;              // 海玛，贤者技能，为目标附加持续护盾
    public const uint 剂量II = 24306;           // 剂量II，贤者技能，强化版剂量
    public const uint 优克拉西亚剂量II = 24308; // 优克拉西亚剂量II，贤者技能，强化版剂量II
    public const uint 根茎 = 24309;             // 根茎，贤者技能，提升资源上限
    public const uint 全息 = 24310;             // 全息，贤者技能，团队护盾
    public const uint 泛海玛 = 24311;           // 泛海玛，贤者技能，团队持续护盾
    public const uint 剂量III = 24312;          // 剂量III，贤者技能，强化版剂量II
    public const uint 优克拉西亚剂量III = 24314; // 优克拉西亚剂量III，贤者技能，强化版剂量III
    public const uint 体液失调II = 24315;       // 体液失调II，贤者技能，强化版体液失调
    public const uint 克拉西斯 = 24317;         // 克拉西斯，贤者技能，提升治疗和伤害效果
    public const uint 元气 = 24318;             // 元气，贤者技能，高伤害单体技能
    #endregion
}

/// <summary>
/// 召唤师技能定义
/// </summary>
public static class 召唤师技能
{
    public const uint 毁灭 = 163;    
    public const uint 医术 = 16230;  
    public const uint 宝石耀 = 25883; 
    public const uint 复生 = 173;    
    public const uint 迸裂 = 16511;
    public const uint 宝石兽召唤 = 25798;
    public const uint 以太蓄能 = 25800;
    public const uint 溃烂爆发 = 181;
    public const uint 黄宝石召唤 = 25803;
    public const uint 宝石辉 = 25884;
    public const uint 绿宝石迸裂 = 25816;
    public const uint 黄宝石迸裂 = 25815;
    public const uint 红宝石迸裂 = 25814;
    public const uint 守护之光 = 25799;
    public const uint 红宝石召唤 = 25802;
    public const uint 能量吸收 = 16508;
    public const uint 绿宝石召唤 = 25804;
    public const uint 毁坏 = 172;    
    public const uint 火神召唤 = 25805;
    public const uint 土神召唤 = 25806;
    public const uint 痛苦核爆 = 3578; 
    public const uint 风神召唤 = 25807;
    public const uint 能量抽取 = 16510;
    public const uint 毁荡 = 3579;   
    public const uint 龙神附体 = 3581; 
    public const uint 星极超流 = 25822;
    public const uint 毁绝 = 7426;   
    public const uint 灼热之光 = 25801;
    public const uint 灼热之闪 = 36991;
    public const uint 龙神召唤 = 7427; 
    public const uint 龙神迸发 = 7429; 
    public const uint 三重灾祸 = 25826;
    public const uint 火神召唤II = 2583;
    public const uint 土神召唤II = 2583;
    public const uint 风神召唤II = 2584;
    public const uint 坏死爆发 = 36990;
    public const uint 日光普照 = 36997;
    public const uint 星极脉冲 = 25820;
    public const uint 星极核爆 = 25821;
    public const uint 死星核爆 = 3582; 
    public const uint 真龙波 = 7428;  
    public const uint 死亡轮回 = 7449;
    public const uint 红宝石之仪 = 25823;
    public const uint 黄宝石之仪 = 25824;
    public const uint 绿宝石之仪 = 25825;
    public const uint 不死鸟召唤 = 25831;
    public const uint 灵泉之炎 = 16514;
    public const uint 炼狱之炎 = 16515;
    public const uint 苏生之炎 = 25830;
    public const uint 不死鸟迸发 = 16516;
    public const uint 不死鸟之翼 = 16517;
    public const uint 赤焰 = 16519;  
    public const uint 天启 = 16518;
    public const uint 红宝石毁灭 = 25808;
    public const uint 红宝石灾变 = 25832;
    public const uint 黄宝石毁灭 = 25809;
    public const uint 黄宝石灾变 = 25808;
    public const uint 绿宝石毁灭 = 25810;
    public const uint 绿宝石灾变 = 25834;
    public const uint 深红旋风 = 25835;
    public const uint 深红强袭 = 25885;
    public const uint 山崩 = 25836;  
    public const uint 螺旋气流 = 25837;
    public const uint 烈日龙神召唤 = 36992;
    public const uint 灵极脉冲 = 36994;
    public const uint 灵极核爆 = 36995;
    public const uint 烈日核爆 = 36996;
    public const uint 烈日龙神迸发 = 3699;
    public const uint 光芒 = 36993;  
    public const uint 众生离绝 = 36999;
    public const uint 守护之光_召唤兽 = 25841;
    
    
    
}

public static class 青魔法师
{
    
    
    public const uint WhiteDeath = 23268;
    public const uint 冰雾 = 23268;
    public const uint DivineCataract = 23274;
    public const uint 玄天武水壁 = 23274;
    public const uint Stotram_Heal = 23269;
    public const uint 赞歌_奶 = 23416;
    public const uint PhantomFlurryEnd = 23289;
    public const uint 鬼宿脚二段 = 23289;
    public const uint Snort = 11383;
    public const uint 鼻息 = 11383;
    public const uint FourTonzWeight = 11384;
    public const uint 四星吨 = 11384;
    public const uint WaterCannon = 11385;
    public const uint 水炮 = 11385;
    public const uint SongOfTorment = 11386;
    public const uint 苦闷之歌 = 11386;
    public const uint HighVoltage = 11387;
    public const uint 高压电流 = 11387;
    public const uint BadBreath = 11388;
    public const uint 臭气 = 11388;
    public const uint FlyingFrenzy = 11389;
    public const uint 狂乱 = 11389;
    public const uint AquaBreath = 11390;
    public const uint 水流吐息 = 11390;
    public const uint Plaincracker = 11391;
    public const uint 平原震裂 = 11391;
    public const uint AcornBomb = 11392;
    public const uint 橡果炸弹 = 11392;
    public const uint Bristle = 11393;
    public const uint 怒发冲冠 = 11393;
    public const uint MindBlast = 11394;
    public const uint 精神冲击 = 11394;
    public const uint BloodDrain = 11395;
    public const uint 吸血 = 11395;
    public const uint BombToss = 11396;
    public const uint 投弹 = 11396;
    public const uint ThousandNeedles = 11397;
    public const uint 千针刺 = 11397;
    public const uint DrillCannons = 11398;
    public const uint 钻头炮 = 11398;
    public const uint TheLook = 11399;
    public const uint 诡异视线 = 11399;
    public const uint SharpKnife = 11400;
    public const uint 锋利菜刀 = 11400;
    public const uint Loom = 11401;
    public const uint 若隐若现 = 11401;
    public const uint FlameThrower = 11402;
    public const uint 火炎放射 = 11402;
    public const uint Faze = 11403;
    public const uint 拍掌 = 11403;
    public const uint Glower = 11404;
    public const uint 怒视 = 11404;
    public const uint Missile = 11405;
    public const uint 导弹 = 11405;
    public const uint WhiteWind = 11406;
    public const uint 白风 = 11406;
    public const uint FinalSting = 11407;
    public const uint 终极针 = 11407;
    public const uint SelfDestruct = 11408;
    public const uint 自爆 = 11408;
    public const uint Transfusion = 11409;
    public const uint 融合 = 11409;
    public const uint ToadOil = 11410;
    public const uint 油性分泌物 = 11410;
    public const uint OffGuard = 11411;
    public const uint 破防 = 11411;
    public const uint StickyTong = 11412;
    public const uint 滑舌 = 11412;
    public const uint TailScrew = 11413;
    public const uint 螺旋尾 = 11413;
    public const uint LevelFivePetrify = 11414;
    public const uint 五级石化 = 11414;
    public const uint MoonFlute = 11415;
    public const uint 月之笛 = 11415;
    public const uint Doom = 11416;
    public const uint 死亡宣告 = 11416;
    public const uint MightyGuard = 11417;
    public const uint 强力守护 = 11417;
    public const uint IceSpikes = 11418;
    public const uint 冰棘屏障 = 11418;
    public const uint TheRamVoice = 11419;
    public const uint 寒冰咆哮 = 11419;
    public const uint TheDragonVoice = 11420;
    public const uint 雷电咆哮 = 11420;
    public const uint PeculiarLight = 11421;
    public const uint 惊奇光 = 11421;
    public const uint InkJet = 11422;
    public const uint 喷墨 = 11422;
    public const uint FlyingSardine = 11423;
    public const uint 投掷沙丁鱼 = 11423;
    public const uint DiamondBack = 11424;
    public const uint 超硬化 = 11424;
    public const uint FireAngon = 11425;
    public const uint 火投枪 = 11425;
    public const uint FeatherRain = 11426;
    public const uint 飞翎雨 = 11426;
    public const uint Eruption = 11427;
    public const uint 地火喷发 = 11427;
    public const uint BluMountainBuster = 11428;
    public const uint 山崩 = 11428;
    public const uint ShockStrike = 11429;
    public const uint 轰雷 = 11429;
    public const uint GlassDance = 11430;
    public const uint 冰雪乱舞 = 11430;
    public const uint VeilOfTheWhorl = 11431;
    public const uint 水神的面纱 = 11431;
    public const uint AlpineDraft = 18295;
    public const uint 高山气流 = 18295;
    public const uint ProteanWave = 18296;
    public const uint 万变水波 = 18296;
    public const uint Northerlies = 18297;
    public const uint 狂风暴雪 = 18297;
    public const uint Electrogenesis = 18298;
    public const uint 生物电 = 18298;
    public const uint Kaltstrahl = 18299;
    public const uint 寒光 = 18299;
    public const uint AbyssalTransfixion = 18300;
    public const uint 深渊贯穿 = 18300;
    public const uint Chirp = 18301;
    public const uint 唧唧咋咋 = 18301;
    public const uint EerieSoundwave = 18302;
    public const uint 怪音波 = 18302;
    public const uint PomCure = 18303;
    public const uint 绒绒治疗 = 18303;
    public const uint GobSkin = 18304;
    public const uint 哥布防御 = 18304;
    public const uint MagicHammer = 18305;
    public const uint 魔法锤 = 18305;
    public const uint Avail = 18306;
    public const uint 防御指示 = 18306;
    public const uint FrogLegs = 18307;
    public const uint 蛙腿 = 18307;
    public const uint SonicBoom = 18308;
    public const uint 音爆 = 18308;
    public const uint Whistle = 18309;
    public const uint 口笛 = 18309;
    public const uint WhiteKnightsTour = 18310;
    public const uint 白骑士之旅 = 18310;
    public const uint BlackKnightsTour = 18311;
    public const uint 黑骑士之旅 = 18311;
    public const uint LevelFiveDeath = 18312;
    public const uint 五级即死 = 18312;
    public const uint Launcher = 18313;
    public const uint 火箭炮 = 18313;
    public const uint PerpetualRay = 18314;
    public const uint 永恒射线 = 18314;
    public const uint Cactguard = 18315;
    public const uint 仙人盾 = 18315;
    public const uint RevengeBlast = 18316;
    public const uint 复仇冲击 = 18316;
    public const uint AngelWhisper = 18317;
    public const uint 天使低语 = 18317;
    public const uint Exuviation = 18318;
    public const uint 蜕皮 = 18318;
    public const uint Reflux = 18319;
    public const uint 逆流 = 18319;
    public const uint Devour = 18320;
    public const uint 捕食 = 18320;
    public const uint CondensedLibra = 18321;
    public const uint 小侦测 = 18321;
    public const uint AetherialMimicry = 18322;
    public const uint 以太复制 = 18322;
    public const uint Surpanakha = 18323;
    public const uint 穿甲散弹 = 18323;
    public const uint Quasar = 18324;
    public const uint 类星体 = 18324;
    public const uint JKick = 18325;
    public const uint 正义飞踢 = 18325;
    public const uint TripleTrident = 23264;
    public const uint 渔叉三段 = 23264;
    public const uint Tingle = 23265;
    public const uint 哔哩哔哩 = 23265;
    public const uint TatamiGaeshi = 23266;
    public const uint 掀地板之术 = 23266;
    public const uint ColdFog = 23267;
    public const uint 彻骨雾寒 = 23267;
    public const uint Stotram = 23269;
    public const uint 赞歌 = 23269;
    public const uint SaintlyBeam = 23270;
    public const uint 圣光射线 = 23270;
    public const uint FeculentFlood = 23271;
    public const uint 污泥泼洒 = 23271;
    public const uint AngelsSnack = 23272;
    public const uint 天使的点心 = 23272;
    public const uint ChelonianGate = 23273;
    public const uint 玄结界 = 23273;
    public const uint TheRoseOfDestruction = 23275;
    public const uint 斗灵弹 = 23275;
    public const uint BasicInstinct = 23276;
    public const uint 斗争本能 = 23276;
    public const uint Ultravibration = 23277;
    public const uint 超振动 = 23277;
    public const uint Blaze = 23278;
    public const uint 冰焰 = 23278;
    public const uint MustardBomb = 23279;
    public const uint 芥末爆弹 = 23279;
    public const uint DragonForce = 23280;
    public const uint 龙之力 = 23280;
    public const uint AetherialSpark = 23281;
    public const uint 以太火花 = 23281;
    public const uint HydroPull = 23282;
    public const uint 水力吸引 = 23282;
    public const uint MaledictionOfWater = 23283;
    public const uint 水脉诅咒 = 23283;
    public const uint ChocoMeteor = 23284;
    public const uint 陆行鸟陨石 = 23284;
    public const uint MatraMagic = 23285;
    public const uint 马特拉魔术 = 23285;
    public const uint PeripheralSynthesis = 23286;
    public const uint 生成外设 = 23286;
    public const uint BothEnds = 23287;
    public const uint 如意大旋风 = 23287;
    public const uint PhantomFlurry = 23288;
    public const uint 鬼宿脚 = 23288;
    public const uint NightBloom = 23290;
    public const uint 月下彼岸花 = 23290;
    public const uint GoblinPunch = 34563;
    public const uint 哥布林乱拳 = 34563;
    public const uint RightRound = 34564;
    public const uint 大回旋 = 34564;
    public const uint Schiltron = 34565;
    public const uint 刺阵 = 34565;
    public const uint Rehydration = 34566;
    public const uint 补水 = 34566;
    public const uint BreathofMagic = 34567;
    public const uint 魔法吐息 = 34567;
    public const uint WildRage = 34568;
    public const uint 兽魂的愤怒 = 34568;
    public const uint PeatPelt = 34569;
    public const uint 玩泥球 = 34569;
    public const uint DeepClean = 34570;
    public const uint 大扫除 = 34570;
    public const uint RubyDynamics = 34571;
    public const uint 红宝石电圈 = 34571;
    public const uint DivinationRune = 34572;
    public const uint 魔之符文 = 34572;
    public const uint DimensionalShift = 34573;
    public const uint 空间转换 = 34573;
    public const uint ConvictionMarcato = 34574;
    public const uint 加强信音 = 34574;
    public const uint ForceField = 34575;
    public const uint 力场 = 34575;
    public const uint WingedReprobation = 34576;
    public const uint 断罪飞翔 = 34576;
    public const uint LaserEye = 34577;
    public const uint 激射眼 = 34577;
    public const uint CandyCane = 34578;
    public const uint 糖果手杖 = 34578;
    public const uint MortalFlame = 34579;
    public const uint 必灭之炎 = 34579;
    public const uint SeaShanty = 34580;
    public const uint 咕噜咕噜 = 34580;
    public const uint Apokalypsis = 34581;
    public const uint 启示录 = 34581;
    public const uint BeingMortal = 34582;
    public const uint 终有一死 = 34582;
    
}
