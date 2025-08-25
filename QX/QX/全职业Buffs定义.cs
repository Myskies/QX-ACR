using System.Collections.Generic;

namespace QX;

/// <summary>
/// 游戏中各种增益效果(Buffs)和状态的定义
/// 包含各职业技能效果、状态加成、减益效果等
/// </summary>
public static class 全职业Buffs定义
{
    #region 控制Buffs
    /// <summary>
    /// 控制效果相关定义
    /// </summary>
    public static class 控制Buffs
    {
        public const int 眩晕 = 2;                     // 眩晕效果，使目标无法行动
        public const int 末日 = 1769;                  // 末日效果，一段时间后造成致命伤害
    }
    #endregion

    #region 通用Buffs
    /// <summary>
    /// 全职业通用效果
    /// </summary>
    public static class 通用Buffs
    {
        public const int 复活 = 148;                   // 复活效果，从死亡状态恢复
        public const int 佯攻 = 1195;                  // 佯攻，降低目标造成的物理伤害
        public const int 战斗之声 = 141;               // 战斗之声，提升团队暴击率
        public const int 即刻咏唱 = 167;               // 即刻咏唱，使下一个魔法无需咏唱时间
        public const int 药理性 = 49;                  // 药理性，短时间内无法再次使用药水
        public const int 急行 = 1199;                  // 急行，通用技能，提升移动速度
        public const int 清醒梦 = 1204;                // 清醒梦，通用技能，恢复魔力
        public const int 真北 = 1250;                  // 真北，通用技能，无视目标防御力
        public const int 无防备 = 1717;                // 无防备，敌人的状态，受到更多伤害
        public const int 流血 = 1714;                  // 流血，持续伤害效果
        public const int 增益 = 1716;                  // 增益，提升伤害的状态
        public const int 暴击 = 1797;                  // 暴击，提升暴击率的状态
        public const int 虚弱 = 43;                    // 虚弱，受到致命伤害后的负面状态
        public const int 战斗激情 = 87;                // 战斗激情，通用增益，提升伤害
    }
    #endregion

    #region 治疗职业Buffs
    /// <summary>
    /// 白魔法师技能效果
    /// </summary>
    public static class 白魔法师
    {
        #region 1.0-2.0 基础版本
        public const int 风魔法 = 143;                 // 风魔法，造成风属性伤害并附加持续伤害
        public const int 强风魔法 = 144 /*0x90*/;      // 强风魔法，更强的风属性伤害和持续伤害
        public const int 医济II = 150;                 // 医济II，持续恢复范围内队友生命值
        public const int 超越 = 418;                   // 超越，复活后获得的临时无敌状态
        public const int 免费治愈 = 155;               // 免费治愈，使下一个治愈魔法不消耗魔力
        public const int 再生 = 158;                   // 再生，持续恢复生命值
        public const int 强再生 = 627;                 // 强再生，更强的持续生命恢复
        public const int 神圣封印 = 159;               // 神圣封印，提升后续治疗魔法效果
        public const int 圣徒之幕 = 154;                // 圣徒之幕，增加魔力恢复速度
        public const int 清醒 = 157;                   // 清醒，提升魔法咏唱速度
        #endregion

        #region 3.0 苍穹之禁城
        public const int 庇护所释放者 = 1911;          // 庇护所释放者，标记庇护所的施法者
        public const int 庇护所接收者 = 1912;          // 庇护所接收者，处于庇护所范围内的受益者
        public const int 生物3 = 1214;                  // 生物3，白魔法师的持续伤害魔法
        public const int 瘴气3 = 1215;                  // 瘴气3，白魔法师的持续伤害魔法
        public const int 神圣庇护 = 1218;              // 神圣庇护，白魔法师的护盾技能
        #endregion

        #region 4.0 红莲之狂潮
        public const int 神圣庇护2 = 1404;             // 神圣庇护2，白魔法师的护盾技能强化
        public const int 圣印 = 1871;                   // 圣印，白魔法师的持续伤害技能
        public const int 节制 = 1872;                   // 节制，白魔法师的技能，提升治疗效果
        #endregion

        #region 5.0 暗影之逆焰
        public const int 灼热之光 = 2703;              // 灼热之光，白魔法师的团队魔法伤害增益
        public const int 眩光III = 25859;               // 眩光III，白魔法师的强化版眩光
        public const int 神圣III = 25860;               // 神圣III，白魔法师的强化版神圣
        public const int 水幕 = 25861;                  // 水幕，白魔法师的团队护盾
        public const int 钟声仪式 = 25862;              // 钟声仪式，白魔法师的铃铛治疗效果
        #endregion
    }

    /// <summary>
    /// 学者技能效果
    /// </summary>
    public static class 学者Buffs
    {
        #region 3.0 苍穹之禁城
        public const int 生物II = 189;                  // 生物II，造成持续伤害
        public const int 瘴气 = 180;                    // 瘴气，造成持续伤害并降低目标攻击力
        public const int 生物 = 179;                    // 生物，造成持续伤害
        public const int 以太流 = 304;                  // 以太流，提供以太超流效果，用于释放某些技能
        public const int 以太协调 = 807;               // 以太协调，提升魔法效果
        public const int 紧急战术 = 792;                // 紧急战术，将护盾效果转换为治疗效果
        public const int 消散 = 791;                    // 消散，消耗召唤兽获得以太超流并提升治疗效果
        public const int 激化 = 297;                    // 激化，学者的护盾效果
        public const int 神圣领域释放者 = 1944;        // 神圣领域释放者，标记神圣领域的施法者
        public const int 神圣领域接收者 = 299;        // 神圣领域接收者，处于神圣领域内的受益者
        public const int 低语黎明 = 315;                // 低语黎明，召唤兽的范围治疗效果
        #endregion

        #region 4.0 红莲之狂潮
        public const int 光辉庇护 = 2702;              // 光辉庇护，获得护盾效果
        public const int 重燃 = 2704;                   // 重燃，提升召唤兽技能效果
        public const int 伊弗利特之佑 = 2724;           // 伊弗利特之佑，召唤伊弗利特后的增益
        public const int 泰坦之佑 = 2853;               // 泰坦之佑，召唤泰坦后的增益
        public const int 迦楼罗之佑 = 2725;             // 迦楼罗之佑，召唤迦楼罗后的增益
        public const int 天使低语 = 1874;               // 天使低语，提升治疗效果
        public const int 催化 = 1918;                   // 催化，提升持续治疗效果
        public const int 妖精联盟 = 1222;               // 妖精联盟，学者的宠物技能
        public const int 妖精联盟2 = 1223;              // 妖精联盟2，学者的宠物技能强化
        public const int 天使之纱 = 1917;               // 天使之纱，学者的护盾技能
        public const int 生物分解 = 1895;               // 生物分解，学者的持续伤害技能
        public const int 生物爆破 = 1866;               // 生物爆破，学者的技能
        public const int 地狱导管 = 1867;               // 地狱导管，学者的技能
        public const int 背诵 = 1896;                   // 背诵，学者的技能，提升下一个技能效果
        public const int 召唤炽天使 = 16545;            // 召唤炽天使，学者技能，召唤炽天使协助治疗
        public const int 安慰 = 16546;                  // 安慰，学者技能，炽天使的治疗技能
        public const int 召唤伊欧斯 = 17215;            // 召唤伊欧斯，学者技能，召唤伊欧斯
        public const int 召唤赛莲 = 17216;              // 召唤赛莲，学者技能，召唤赛莲
        #endregion

        #region 5.0 暗影之逆焰
        public const int 焚烧IV = 25865;                // 焚烧IV，强化版焚烧III
        public const int 战争艺术II = 25866;            // 战争艺术II，学者技能，强化版战争艺术
        public const int 伸长 = 25867;                  // 伸长，学者技能，提升治疗范围
        public const int 权宜之计 = 25868;              // 权宜之计，学者技能，团队快速治疗
        #endregion
    }

    /// <summary>
    /// 占星术士技能效果
    /// </summary>
    public static class 占星术士Buffs
    {
        #region 3.0 苍穹之禁城
        public const int 燃烧 = 838;                    // 燃烧，造成持续伤害
        public const int 燃烧II = 843;                  // 燃烧II，更强的持续伤害
        public const int 强化愈疗II = 815;              // 强化愈疗II，提升愈疗II的效果
        public const int 特性愈疗 = 835;                // 特性愈疗，带有护盾的单体治疗
        public const int 特性普照 = 836;                // 特性普照，带有护盾的范围治疗
        public const int 白昼学派 = 839;                // 白昼学派，占星术士的治疗专精
        public const int 黑夜学派 = 840;                // 黑夜学派，占星术士的护盾专精
        public const int 心眼 = 1252;                   // 心眼，提升暴击率
        public const int 黑夜领域 = 837;                // 黑夜领域，黑夜学派下的护盾效果
        public const int 共感源 = 845;                  // 共感源，共感技能的施法者
        public const int Ley线 = 737;                    // Ley线，站在上面提升技能效果
        public const int 共感目标 = 846;                // 共感目标，共感技能的受益者
        public const int 光速 = 841;                    // 光速，降低技能咏唱和复唱时间
        public const int 命运之轮 = 956;                // 命运之轮，提升幸运值
        public const int 群体无意识减伤 = 849;         // 群体无意识减伤，范围减伤效果
        public const int 天平 = 1882;                    // 天平，卡牌效果：提升伤害
        public const int 树干 = 1883;                    // 树干，卡牌效果：提升防御力
        public const int 箭矢 = 1884;                   // 箭矢，卡牌效果：提升暴击率
        public const int 长枪 = 1885;                   // 长枪，卡牌效果：提升技能速度
        public const int 水罐 = 1886;                    // 水罐，卡牌效果：提升魔力恢复
        public const int 尖顶 = 1887;                    // 尖顶，卡牌效果：提升攻击力
        public const int 天平已抽 = 913;                 // 天平已抽，占星术士的卡牌效果
        public const int 树干已抽 = 914;                 // 树干已抽，占星术士的卡牌效果
        public const int 水罐已抽 = 917;                 // 水罐已抽，占星术士的卡牌效果
        public const int 长枪已抽 = 916;                 // 长枪已抽，占星术士的卡牌效果
        public const int 尖顶已抽 = 918;                 // 尖顶已抽，占星术士的卡牌效果
        #endregion

        #region 4.0 红莲之狂潮
        public const int 大地星 = 7439;                 // 大地星，占星术士技能，生成大地星恢复队友生命值
        public const int 凶星III = 7442;                // 凶星III，占星术士技能，强化版凶星II
        public const int 小奥秘卡 = 7444;               // 小奥秘卡，占星术士技能，使用小型卡牌
        public const int 王冠领主 = 7444;               // 王冠领主，占星术士技能，召唤王冠领主
        public const int 王冠女士 = 7445;               // 王冠女士，占星术士技能，召唤王冠女士
        public const int 星体引爆 = 8324;               // 星体引爆，占星术士技能，引爆大地星造成治疗
        public const int 收回 = 9629;                   // 收回，占星术士技能，收回已打出的卡牌
        public const int 王冠之王 = 1451;               // 王冠之王，特殊卡牌效果
        public const int 王冠之王II = 1876;             // 王冠之王II，强化的特殊卡牌效果
        public const int 抽到王冠之王 = 2054;           // 抽到王冠之王，持有王冠之王卡牌
        public const int 王冠之后 = 1452;               // 王冠之后，特殊卡牌效果
        public const int 王冠之后II = 1877;             // 王冠之后II，强化的特殊卡牌效果
        public const int 抽到王冠之后 = 2055;           // 抽到王冠之后，持有王冠之后卡牌
        public const int 明晰抽卡 = 2713;                // 明晰抽卡，下次抽卡必定获得特定卡牌
        #endregion

        #region 5.0 暗影之逆焰
        public const int 燃烧III = 1881;                // 燃烧III，最强的持续伤害
        public const int 中立学派 = 1892;               // 中立学派，平衡治疗和护盾效果
        public const int 中立学派护盾 = 1921;           // 中立学派护盾，中立学派下的护盾效果
        public const int 白昼交叉 = 1888;               // 白昼交叉，白昼学派下的治疗强化
        public const int 对向 = 1879;                    // 对向，范围治疗效果
        public const int 星象 = 1890;                    // 星象，后续治疗量提升
        public const int 星象普照 = 1891;               // 星象普照，基于星象的范围治疗
        public const int 升华 = 2717;                   // 升华，提升治疗效果
        public const int 天体交叉 = 1887;               // 天体交叉，强化治疗效果
        public const int 宏观宇宙 = 2718;               // 宏观宇宙，范围持续治疗效果
        public const int 预感 = 1220;                    // 预感，占星术士的技能，自动治疗
        public const int 延长 = 2710;                    // 延长，占星术士的技能，延长buff时间
        public const int 加速_占星 = 2712;               // 加速，占星术士的技能，提升技能速度
        public const int 殊死一搏 = 2711;                // 殊死一搏，占星术士的技能，低血量时增强效果
        public const int 占卜 = 1878;                    // 占卜，占星术士的爆发技能
        public const int 链式策略 = 1406;                // 链式策略，占星术士的团队暴击伤害增益
        public const int 特殊光芒 = 1721;                // 特殊光芒，占星术士的技能效果
        #endregion

        #region 6.0 晓月之终焉
        public const int 星天动 = 25870;                // 星天动，占星术士技能，强化卡牌效果
        public const int 王冠演奏 = 25869;              // 王冠演奏，占星术士技能，王冠卡牌的演奏效果
        public const int 微观宇宙 = 25874;              // 微观宇宙，占星术士技能，单体强化治疗
        public const int 陨落凶星 = 25871;              // 陨落凶星，占星术士技能，范围伤害技能
        public const int 引力II = 25872;                // 引力II，占星术士技能，强化版引力
        #endregion
    }

    /// <summary>
    /// 贤者技能效果
    /// </summary>
    public static class 贤者Buffs
    {
        #region 6.0 晓月之终焉
        public const int 卡迪翁 = 2605;                  // 卡迪翁，贤者的护盾效果
        public const int 卡迪亚 = 2604;                  // 卡迪亚，贤者的护盾技能
        public const int 索特里亚 = 2610;                // 索特里亚，贤者的技能，提升护盾效果
        public const int 陶罗科尔 = 2619;                // 陶罗科尔，贤者的治疗技能
        public const int 克拉西斯 = 2622;                // 克拉西斯，贤者的技能，强化治疗效果
        public const int 佐伊 = 2611;                    // 佐伊，贤者的技能，使下一个技能效果翻倍
        public const int 优克拉西亚 = 2606;              // 优克拉西亚，贤者的状态，改变技能效果
        public const int 优克拉西亚剂量 = 2614;          // 优克拉西亚剂量，贤者的持续伤害技能
        public const int 优克拉西亚剂量II = 2615;       // 优克拉西亚剂量II，贤者的持续伤害技能
        public const int 优克拉西亚剂量III = 2616;      // 优克拉西亚剂量III，贤者的持续伤害技能
        public const int 优克拉西亚诊断 = 2607;          // 优克拉西亚诊断，贤者的护盾技能
        public const int 鉴别诊断 = 2608;                // 鉴别诊断，贤者的技能
        public const int 凯拉科尔 = 2618;                // 凯拉科尔，贤者的范围治疗技能
        public const int 凯拉凯亚 = 2938;                // 凯拉凯亚，贤者的技能
        public const int 菲西斯 = 2617;                  // 菲西斯，贤者的范围治疗技能
        public const int 菲西斯II = 2620;                // 菲西斯II，贤者的范围治疗技能
        public const int 自动菲西斯 = 2621;              // 自动菲西斯，贤者的被动技能效果
        public const int 海玛蒂农 = 2642;                // 海玛蒂农，贤者的护盾技能强化
        public const int 海玛 = 2612;                    // 海玛，贤者的护盾技能
        public const int 泛海玛蒂农 = 2643;              // 泛海玛蒂农，贤者的范围护盾技能强化
        public const int 泛海玛 = 2613;                  // 泛海玛，贤者的范围护盾技能
        public const int 优克拉西亚预后 = 2609;          // 优克拉西亚预后，贤者的范围护盾技能
        public const int 霍洛斯 = 3003;                  // 霍洛斯，贤者的团队护盾技能
        #endregion
    }

    /// <summary>
    /// 治疗职业通用技能效果
    /// </summary>
    public static class 治疗通用Buffs
    {
        public const int 遏制血流 = 2679;                // 遏制血流，治疗职业的技能
        public const int 遏制潮汐 = 2680;                // 遏制潮汐，治疗职业的技能
    }
    #endregion

    #region 坦克职业Buffs
    /// <summary>
    /// 圣骑士技能效果
    /// </summary>
    public static class 圣骑士
    {
        #region 1.0-2.0 基础版本
        public const int 神圣领域 = 82;                 // 神圣领域，坦克职业的减伤技能
        public const int 钢铁意志 = 79;                 // 钢铁意志，提升防御力或抵抗击退效果
        public const int 壁垒 = 1191;                   // 壁垒，通用减伤技能
        public const int 哨兵 = 74;                     // 哨兵，增加防御力的状态
        public const int 穿甲刃 = 725;                   // 穿甲刃，骑士的技能，带有破甲效果
        #endregion

        #region 3.0 苍穹之禁城
        public const int 武器长廊 = 1175;                // 武器长廊，骑士的团队减伤技能
        #endregion

        #region 4.0 红莲之狂潮
        public const int 忏悔 = 1219;                    // 忏悔，圣骑士的技能
        public const int 初始闪光 = 1858;                // 初始闪光，圣骑士的状态
        public const int 皇家守卫 = 1833;                // 皇家守卫，骑士的减伤姿态
        public const int 盾牌格挡 = 1856;                // 盾牌格挡，骑士的格挡技能
        #endregion

        #region 5.0 暗影之逆焰
        public const int 英勇之刃 = 2721;               // 英勇之刃，骑士的爆发技能
        public const int 神圣盾牌格挡 = 2674;            // 神圣盾牌格挡，骑士的强化格挡技能
        public const int 骑士的决心 = 2675;              // 骑士的决心，骑士的技能效果
        public const int 神圣之力 = 2673;                // 神圣之力，骑士的技能效果
        public const int 赎罪就绪 = 3019;                // 赎罪就绪，骑士的技能状态
        public const int 信仰之刃就绪 = 3250;            // 信仰之刃就绪，骑士的技能状态
        #endregion

        #region 6.0 晓月之终焉
        public const int 奉献 = 2682;                    // 奉献，圣骑士的技能
        #endregion
    }

    /// <summary>
    /// 暗黑骑士技能效果
    /// </summary>
    public static class 暗黑骑士Buffs
    {
        #region 3.0 苍穹之禁城
        public const int 暗影皮肤 = 740;                // 暗影皮肤，暗黑骑士的减伤技能
        public const int 血之武器 = 742;                // 血之武器，暗黑骑士的技能，将伤害转化为生命值
        public const int grit = 743;                     // grit，暗黑骑士的姿态，提升防御力
        public const int 黑暗舞步 = 744;                // 黑暗舞步，暗黑骑士的回避技能
        public const int 黑暗思维 = 746;                // 黑暗思维，暗黑骑士的魔法减伤技能
        public const int 暗影之墙 = 747;                // 暗影之墙，暗黑骑士的团队减伤技能
        public const int 盐碱之地 = 749;                // 盐碱之地，暗黑骑士的地面持续伤害技能
        public const int 黑暗侧 = 751;                  // 黑暗侧，暗黑骑士的资源或状态
        public const int 报复 = 1193;                   // 报复，团队减伤技能，受到攻击时减少敌人伤害
        public const int 活死人 = 810;                  // 活死人，暗黑骑士的保命技能，进入濒死状态
        public const int 行尸走肉 = 811;                 // 行尸走肉，活死人技能的后续状态
        #endregion

        #region 4.0 红莲之狂潮
        public const int 漆黑之夜 = 1178;                // 漆黑之夜，暗黑骑士的护盾技能
        #endregion

        #region 5.0 暗影之逆焰
        public const int 黑暗传教士 = 1894;              // 黑暗传教士，暗黑骑士的团队减伤技能
        public const int 精神错乱 = 1972;                // 精神错乱，暗黑骑士的爆发技能
        public const int 死亡设计 = 2586;                // 死亡设计，暗之骑士的技能效果
        public const int 灵魂掠夺者 = 2587;              // 灵魂掠夺者，暗之骑士的资源状态
        public const int 强化绞刑架 = 2588;              // 强化绞刑架，暗之骑士的技能强化
        public const int 强化绞刑 = 2589;                // 强化绞刑，暗之骑士的技能强化
        public const int 强化竖琴 = 2845;                // 强化竖琴，暗之骑士的技能强化
        public const int 强化虚空收割 = 2590;            // 强化虚空收割，暗之骑士的技能强化
        public const int 强化交叉收割 = 2591;            // 强化交叉收割，暗之骑士的技能强化
        public const int 不朽牺牲 = 2592;                // 不朽牺牲，暗之骑士的技能
        public const int 笼罩 = 2593;                    // 笼罩，暗之骑士的状态
        public const int 灵魂播种 = 2594;                // 灵魂播种，暗之骑士的技能
        #endregion

        #region 6.0 晓月之终焉
        public const int 血播圆环 = 2972;                // 血播圆环，暗之骑士的技能
        public const int 暗影咬伤就绪 = 3002;            // 暗影咬伤就绪，暗黑骑士的技能状态
        public const int 奉献 = 25754;                   // 奉献，暗黑骑士技能
        public const int 暗影使者 = 25757;              // 暗影使者，暗黑骑士技能
        public const int 盐碱与黑暗 = 25755;            // 盐碱与黑暗，暗黑骑士技能
        #endregion
    }

    /// <summary>
    /// 战士技能效果
    /// </summary>
    public static class 战士Buffs
    {
        #region 1.0-2.0 基础版本
        public const int 风暴之眼 = 90;                  // 风暴之眼，战士的技能，提升伤害或恢复生命值
        public const int 释放 = 729;                     // 释放，战士的输出姿态
        public const int 挑衅 = 91;                     // 挑衅，战士的坦克姿态
        public const int 原始直觉 = 735;                 // 原始直觉，战士的减伤技能
        public const int 复仇 = 89;                     // 复仇，战士的技能，反弹伤害
        public const int 殊死决战 = 409;                 // 殊死决战，战士的保命技能
        public const int 决一死战 = 76;                  // 决一死战，战士的状态，提升伤害
        public const int 战斗祷文 = 786;                 // 战斗祷文，战士的团队暴击增益
        #endregion

        #region 3.0 苍穹之禁城
        public const int 内在释放 = 1177;                // 内在释放，战士的爆发技能
        #endregion

        #region 5.0 暗影之逆焰
        public const int 汹涌风暴 = 2677;                // 汹涌风暴，战士的资源状态
        public const int 嗜血 = 2678;                    // 嗜血，战士的技能，恢复生命值
        public const int 原始撕裂就绪 = 2624;            // 原始撕裂就绪，战士的技能状态
        public const int 造山运动 = 25752;               // 造山运动，战士技能，范围控制技能
        public const int 原始撕裂 = 25753;               // 原始撕裂，战士技能，高伤害范围技能
        #endregion
    }

    /// <summary>
    /// 枪刃士技能效果
    /// </summary>
    public static class 枪刃士Buffs
    {
        #region 4.0 红莲之狂潮
        public const int 伪装 = 1832;                    // 伪装，枪刃士的减伤技能
        public const int 星云 = 1834;                    // 星云，枪刃士的减伤技能
        public const int 极光 = 1835;                    // 极光，枪刃士的减伤技能
        public const int 超级流星 = 1836;                // 超级流星，枪刃士的保命技能
        public const int 光之核心 = 1839;                // 光之核心，枪刃士的团队减伤技能
        public const int 石之核心 = 1840;                // 石之核心，枪刃士的个人减伤技能
        public const int 毫不留情 = 1831;                // 毫不留情，枪刃士的爆发技能
        public const int 撕裂就绪 = 1842;                // 撕裂就绪，枪刃士的技能状态
        public const int 扯碎就绪 = 1843;                // 扯碎就绪，枪刃士的技能状态
        public const int 凿击就绪 = 1844;                // 凿击就绪，枪刃士的技能状态
        public const int 摆脱 = 1993;                    // 摆脱，枪刃士的技能，移除负面效果
        #endregion

        #region 5.0 暗影之逆焰
        public const int 刚玉之心 = 2683;                // 刚玉之心，枪刃士的技能
        public const int 刚玉宣泄 = 2685;                // 刚玉宣泄，枪刃士的技能效果
        public const int 刚玉明晰 = 2684;                // 刚玉明晰，枪刃士的技能效果
        public const int 双重下注 = 25760;               // 双重下注，枪刃技能，提升伤害但增加受到的伤害
        public const int 超高速 = 25759;                 // 超高速，枪刃技能，提升攻击速度
        #endregion
    }
    #endregion

    #region 近战输出职业
    /// <summary>
    /// 龙骑士技能效果
    /// </summary>
    public static class 龙骑士Buffs
    {
        #region 基础版本
        public const int 破肠 = 1914;                    // 破肠，造成伤害并提升自身伤害
        public const int 锐牙锐爪 = 802;                 // 锐牙锐爪，提升下一次技能伤害
        public const int 强化轮转冲刺 = 803;             // 强化轮转冲刺，提升轮转冲刺伤害
        public const int 右眼 = 1453;                   // 右眼，提升暴击率
        public const int 左眼 = 1454;                   // 左眼，提升直接伤害
        public const int 俯冲就绪 = 1243;                // 俯冲就绪，龙骑士的技能状态
        public const int 龙火 = 1863;                    // 龙火，龙骑士的技能效果
        public const int 长枪冲锋 = 1864;                // 长枪冲锋，龙骑士的爆发技能
        public const int 龙之血 = 736;                   // 龙之血，龙骑士的资源状态
        #endregion

        #region 5.0+版本
        public const int 永恒飞行 = 2030;                // 永恒飞行，龙骑士的状态
        public const int 生命冲击 = 2175;                // 生命冲击，龙骑士的技能，提升暴击率
        #endregion
    }

    /// <summary>
    /// 武僧技能效果
    /// </summary>
    public static class 武僧Buffs
    {
        #region 1.0-2.0 基础版本
        public const int 龙踢 = 98;                     // 龙踢，武僧的技能
        public const int 双蛇击 = 101;                   // 双蛇击，武僧的技能，带有连击效果
        public const int 火焰之拳 = 103;                 // 火焰之拳，武僧的姿态，提升火焰属性伤害
        public const int 大地之拳 = 104;                 // 大地之拳，武僧的姿态，提升防御力
        public const int 风之拳 = 105;                   // 风之拳，武僧的姿态，提升攻击速度
        public const int 猩猩形态 = 107;                 // 猩猩形态，武僧的连击形态
        public const int 猛禽形态 = 108;                 // 猛禽形态，武僧的连击形态
        public const int 豹形态 = 109;                   // 豹形态，武僧的连击形态
        public const int 完美平衡 = 110;                // 完美平衡，武僧的技能，可无视连击顺序
        public const int 粉碎 = 246;                     // 粉碎，武僧的持续伤害技能
        public const int 兄弟之谊 = 1185;                // 兄弟之谊，武僧的团队增益技能
        #endregion

        #region 3.0+版本
        public const int 大地之谜 = 1179;                // 大地之谜，武僧的减伤技能
        public const int 无想 = 1862;                    // 无想，武僧的技能，提升伤害或恢复效果
        public const int 无形之拳 = 2513;                // 无形之拳，武僧的技能效果
        public const int 火焰之谜 = 1181;                // 火焰之谜，武僧的伤害提升技能
        public const int 铅拳 = 1861;                    // 铅拳，武僧的技能效果
        public const int 平衡 = 2681;                    // 平衡，武僧的自我治疗技能
        public const int 自律之拳 = 3001;                // 自律之拳，武僧的技能效果
        #endregion
    }

    /// <summary>
    /// 武士技能效果
    /// </summary>
    public static class 武士Buffs
    {
        #region 4.0 红莲之狂潮
        public const int 明镜止水 = 1233;                // 明镜止水，武士的爆发技能，增加技能效果
        public const int 风花_武士 = 1298;               // 风花，武士的连击技能
        public const int 风香_武士 = 1299;               // 风香，武士的连击技能
        public const int 强化燕返 = 1236;                // 强化燕返，武士的技能强化效果
        public const int 会心 = 1229;                    // 会心，武士的技能，提升暴击率
        public const int 禅 = 2176;                      // 禅，武士的资源积累状态
        public const int 风花 = 1298;                    // 风花，武士的技能效果
        public const int 风香 = 1299;                    // 风香，武士的技能效果
        #endregion

        #region 后续版本
        public const int 鬼气就绪 = 2959;                // 鬼气就绪，武士的技能状态
        #endregion
    }

    /// <summary>
    /// 忍者技能效果
    /// </summary>
    public static class 忍者Buffs
    {
        #region 3.0 苍穹之禁城
        public const int 彼岸花 = 1228;                 // 彼岸花，忍者的持续伤害技能
        public const int 水遁 = 507;                     // 水遁，忍者的技能，与隐身或回避有关
        public const int 暗影之牙 = 508;                 // 暗影之牙，忍者的技能
        public const int 二元性 = 790;                   // 二元性，忍者的技能
        public const int 天地人 = 1186;                  // 天地人，忍者的爆发技能
        public const int 土遁 = 501;                     // 土遁，忍者的技能，制造持续伤害区域
        public const int 印 = 496;                       // 印，忍者的技能，用于组合忍术
        public const int 喝 = 497;                       // 喝，忍者的技能，强化忍术
        public const int 混沌刺 = 118;                   // 混沌刺，忍者的持续伤害技能
        public const int 抢劫 = 638;                     // 抢劫，忍者的技能，与资源获取有关
        #endregion

        #region 4.0+版本
        public const int 雷电网就绪 = 1863;              // 雷电网就绪，忍者的技能状态
        public const int 暗杀就绪 = 1955;                // 暗杀就绪，忍者的技能状态
        public const int 雷兽就绪 = 2690;                // 雷兽就绪，忍者的技能状态
        public const int 幻影镰鼬就绪 = 2723;            // 幻影镰鼬就绪，忍者的技能状态
        public const int 分身 = 1954;                    // 分身，忍者的技能，召唤分身协助战斗
        public const int 技巧攻击 = 3254;                // 技巧攻击，忍者的爆发技能，造成高额伤害并附加易伤
        public const int 技巧攻击易伤 = 638;             // 技巧攻击易伤，忍者技巧攻击造成的易伤效果
        #endregion
    }
    #endregion

    #region 远程输出职业
    /// <summary>
    /// 吟游诗人技能效果
    /// </summary>
    public static class 吟游诗人Buffs
    {
        #region 1.0-2.0 基础版本
        public const int 精准射击 = 122;                // 精准射击，提升下一次射击伤害
        public const int 剧毒咬伤 = 124;                // 剧毒咬伤，造成持续伤害
        public const int 狂暴攻击 = 125;                // 狂暴攻击，提升伤害输出
        public const int 弹幕 = 128 /*0x80*/;            // 弹幕，同时发射多发子弹
        public const int 风之咬伤 = 129;                 // 风之咬伤，风属性持续伤害
        public const int 远见 = 83;                     // 远见，提升命中率或闪避率
        #endregion

        #region 3.0+版本
        public const int 吟游 = 1934;                    // 吟游诗人，吟游诗人的团队增益技能
        public const int 渐强夜曲 = 1718;                // 渐强夜曲，吟游诗人的技能效果
        public const int 渐弱夜曲 = 1727;                // 渐弱夜曲，吟游诗人的技能效果
        public const int 军队的赞歌 = 2218;              // 军队的赞歌，吟游诗人的团队增益歌曲
        public const int 法师的歌谣 = 2217;              // 法师的歌谣，吟游诗人的团队增益歌曲
        public const int 流浪者的小夜曲 = 2216;          // 流浪者的小夜曲，吟游诗人的团队增益歌曲
        public const int 爆破箭就绪 = 2692;              // 爆破箭就绪，弓箭手/吟游诗人的技能状态
        public const int 箭矢已拉 = 915;                 // 箭矢已拉，弓箭手/吟游诗人的技能状态
        public const int 腐蚀咬伤 = 1200;                // 腐蚀咬伤，弓箭手/吟游诗人的持续伤害
        public const int 风暴咬伤 = 1201;                // 风暴咬伤，弓箭手/吟游诗人的持续伤害
        public const int 光辉终曲 = 2722;                // 光辉终曲，基于歌曲层数的强力攻击
        #endregion
    }

    /// <summary>
    /// 黑魔法师技能效果
    /// </summary>
    public static class 黑魔法师Buffs
    {
        #region 1.0-2.0 基础版本
        public const int 雷击 = 161;                    // 雷击，黑魔法师的雷电魔法
        public const int 雷击2 = 162;                   // 雷击2，黑魔法师的雷电魔法
        public const int 雷击3 = 163;                   // 雷击3，黑魔法师的雷电魔法
        public const int 火焰触发 = 165;                // 火焰触发，黑魔法师的状态，提升火焰魔法伤害
        public const int 雷云 = 164;                     // 雷云，黑魔法师的状态，雷电魔法自动触发
        #endregion

        #region 3.0 苍穹之禁城
        public const int 稀薄空气 = 1217;                // 稀薄空气，黑魔法师的技能，减少魔力消耗
        public const int 锐化 = 867;                     // 锐化，黑魔法师的技能，下一个魔法必定暴击
        public const int 雷击4 = 1210;                   // 雷击4，黑魔法师的雷电魔法
        public const int 三重咏唱 = 1211;                // 三重咏唱，黑魔法师的技能，可连续释放三个魔法
        public const int 大地支配 = 1224;                // 大地支配，黑魔法师的状态
        #endregion

        #region 4.0+版本
        public const int 巨人支配 = 1248;                // 巨人支配，黑魔法师的状态
        public const int 更深的毁灭 = 2701;              // 更深的毁灭，黑魔法师的技能强化
        public const int 毁灭 = 1291;                    // 毁灭，黑魔法师的技能
        public const int 初始混沌 = 1897;                // 初始混沌，黑魔法师的状态
        public const int 奥术圆环 = 2599;                // 奥术圆环，黑魔法师的团队魔法伤害增益
        public const int 强化耀斑 = 2960;                // 强化耀斑，黑魔法师的技能强化
        public const int 混沌弹跳 = 2719;                // 混沌弹跳，黑魔法师的技能效果
        #endregion
    }

    /// <summary>
    /// 赤魔法师技能效果
    /// </summary>
    public static class 赤魔法师Buffs
    {
        #region 4.0 红莲之狂潮
        public const int 水幕 = 2708;                    // 水幕，赤魔法师的减伤技能
        public const int 炎法就绪 = 1234;                // 炎法就绪，赤魔法师的技能状态，可释放强化炎魔法
        public const int 石法就绪 = 1235;                // 石法就绪，赤魔法师的技能状态，可释放强化石魔法
        public const int 双重咏唱 = 1249;                // 双重咏唱，赤魔法师/白魔法师的技能，可立即咏唱下一个魔法
        public const int 魔力释放 = 1971;                // 魔力释放，赤魔法师的爆发技能
        public const int 加速 = 1238;                    // 加速，红魔法师的技能
        public const int 鼓舞 = 1239;                    // 鼓舞，红魔法师的团队增益技能
        #endregion
    }

    /// <summary>
    /// 枪械师技能效果
    /// </summary>
    public static class 枪械师Buffs
    {
        #region 4.0 红莲之狂潮
        public const int 强力射击 = 855;                // 强力射击，枪械师的技能
        public const int 野火 = 861;                     // 野火，枪械师的爆发技能
        public const int 火焰喷射器 = 1205;              // 火焰喷射器，枪械师的技能
        public const int 重新组装 = 851;                 // 重新组装，枪械师的技能状态
        public const int 野火增益 = 1946;                // 野火增益，枪械师野火技能的增益
        public const int 爆破就绪 = 2686;                // 爆破就绪，枪械师的技能状态
        public const int 音速破碎 = 1837;                // 音速破碎，枪械师的技能
        public const int 弓冲击 = 1838;                  // 弓冲击，枪械师的技能
        #endregion
    }

    /// <summary>
    /// 舞者技能效果
    /// </summary>
    public static class 舞者Buffs
    {
        #region 5.0 暗影之逆焰
        public const int 繁荣瀑布 = 1814;                // 繁荣瀑布，舞者的技能
        public const int 繁荣喷泉 = 1815;                // 繁荣喷泉，舞者的技能
        public const int 繁荣风车 = 1816;                // 繁荣风车，舞者的技能
        public const int 繁荣淋浴 = 1817;                // 繁荣淋浴，舞者的技能
        public const int 标准舞步 = 1818;                // 标准舞步，舞者的技能
        public const int 技术舞步 = 1819;                // 技术舞步，舞者的技能
        public const int 三重扇舞 = 1820;                // 三重扇舞，舞者的技能
        public const int 标准结束 = 1821;                // 标准结束，舞者的技能，舞步结束效果
        public const int 技术结束 = 1822;                // 技术结束，舞者的技能，舞步结束效果
        public const int 闭合位置 = 1823;                // 闭合位置，舞者的技能，与搭档联动
        public const int 舞蹈搭档 = 1824;                // 舞蹈搭档，舞者的技能，选择搭档
        public const int 恶魔之舞 = 1825;                // 恶魔之舞，舞者的爆发技能
        public const int 护盾桑巴 = 1826;                // 护盾桑巴，舞者的团队减伤技能
        #endregion

        #region 6.0+版本
        public const int 繁荣对称 = 3017;                // 繁荣对称，舞者的技能
        public const int 繁荣流动 = 3018;                // 繁荣流动，舞者的技能
        public const int 丝绸流动 = 2694;                // 丝绸流动，舞者的技能效果
        public const int 丝绸对称 = 2693;                // 丝绸对称，舞者的技能效果
        public const int 繁荣终结 = 2698;                // 繁荣终结，舞者的技能
        public const int 四重扇舞 = 2699;                // 四重扇舞，舞者的技能
        public const int 繁荣星落 = 2700;                // 繁荣星落，舞者的技能
        #endregion
    }

    /// <summary>
    /// 机甲师技能效果
    /// </summary>
    public static class 机甲师Buffs
    {
        #region 3.0 苍穹之禁城
        public const int 神经连接 = 344;                 // 神经连接，机甲师的技能
        public const int 节流 = 700;                     // 节流，机甲师的技能
        #endregion

        #region 后续版本
        public const int 能量冲击 = 2720;                // 能量冲击，机甲师的技能效果
        public const int 过热 = 2688;                    // 过热，机甲师的爆发状态
        #endregion
    }
    #endregion

    /// <summary>
    /// 召唤师技能效果
    /// </summary>
    public static class 召唤师Buffs
    {
        #region 1.0-2.0 基础版本
        public const ushort 即刻咏唱 = 167;              // 即刻咏唱，通用技能
        #endregion

        #region 3.0 苍穹之禁城
        public const ushort 深红旋风预备 = 2724;         // 深红旋风预备，召唤师技能预备状态
        public const ushort 螺旋气流预备 = 2725;         // 螺旋气流预备，召唤师技能预备状态
        public const ushort 山崩预备 = 2853;              // 山崩预备，召唤师技能预备状态
        #endregion

        #region 4.0 红莲之狂潮
        public const ushort 灼热之光 = 2703;             // 灼热之光，召唤师技能效果
        #endregion

        #region 5.0 暗影之逆焰
        public const ushort 毁绝预备 = 2701;              // 毁绝预备，召唤师技能预备状态
        #endregion

        #region 6.0 晓月之终焉
        public const ushort 灼热光辉预备 = 3873;         // 灼热光辉预备，召唤师技能预备状态
        #endregion
    }

    #region 特殊Buffs
    /// <summary>
    /// PVP相关效果
    /// </summary>
    public static class PVP效果
    {
        public const int 坐骑PVP = 1420;                 // 坐骑PVP，PVP中骑乘状态
        public const int PVP中恢复 = 1330;               // PVP中恢复，PVP中的再生效果
        public const int PVP神圣庇护 = 1404;             // PVP神圣庇护，PVP中的神圣庇护技能
        public const int PVP共感源 = 1336;                // PVP共感源，PVP中的状态效果
        public const int PVP共感目标 = 1337;              // PVP共感目标，PVP中的状态效果
        public const int 简化 = 1335;                    // 简化，减少技能消耗的效果
        public const int PVP光速 = 1403;                 // PVP光速，PVP中的技能效果
    }

    /// <summary>
    /// 其他通用效果
    /// </summary>
    public static class 其他Buffs
    {
        public const int 魔法抵抗 = 942;                 // 魔法抵抗，提升魔法抵抗力
        public const int 刺痛 = 2492;                    // 刺痛，持续伤害效果
        public const int 协调 = 2118;                    // 协调，团队增益效果
        public const int 格兰特军队的尾声 = 1932;        // 格兰特军队的尾声，团队增益效果
        public const int 时间回流纹章 = 2598;            // 时间回流纹章，时间魔法相关状态
        public const int 时间借用纹章 = 2597;            // 时间借用纹章，时间魔法相关状态
        public const int 以太模仿治疗者 = 2126;          // 以太模仿：治疗者，临时获得治疗者能力
        public const int 以太模仿输出者 = 2125;          // 以太模仿：输出者，临时获得输出者能力
        public const int 以太模仿坦克 = 2124;            // 以太模仿：坦克，临时获得坦克能力
    }

    /// <summary>
    /// 无敌状态相关定义
    /// </summary>
    public static class 无敌Buffs
    {
        // 私有常量，仅供内部使用
        private const int 无敌状态0 = 981;
        private const int 无敌状态1 = 969;
        private const int 无敌状态2 = 895;
        private const int 无敌状态3 = 776;
        private const int 无敌状态4 = 775;
        private const int 无敌状态5 = 671;
        private const int 无敌状态6 = 656;
        private const int 无敌状态7 = 529;
        private const int 无敌状态8 = 325;

        // 无敌状态列表（包含所有无敌效果的ID）
        public static readonly List<uint> 无敌Buffs列表 = new List<uint>()
        {
            981U,
            969U,
            895U,
            776U,
            775U,
            671U,
            656U,
            529U,
            325U
        };
    }
    #endregion
}
