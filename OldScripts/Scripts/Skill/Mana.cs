using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Diagnostics;
using System.Linq;


public class Mana
{
    //法力值相关属性
    [HideInInspector]
    public int maxMana = 30;

    [HideInInspector]
    public int currentMana = 0;

    [HideInInspector]
    public int manaRegenRate = 5; //法力恢复量;

    [HideInInspector]
    public static Dictionary<string, int> ChesssMaxMana = new Dictionary<string, int>{

    {"丛林史莱姆",30 },{"诅咒骷髅头",30 },{"沙漠史莱姆",30 },{"滴滴怪",30 },
    {"流星头",30 },{"装甲骷髅",30 },{"愤怒的蒲公英",30 },{"冰雪蝙蝠",30 },
    {"蚁狮",30 },{"愤怒雨云怪",30 },{"德拉克龙",30 },{"丛林蜘蛛",30 },{"鬼魂",30 },

    {"冰雪精",30 },{"拉弥亚",30 },{"狼人",30 },{"不死矿工",30 },
    {"骷髅法师",30 },{"冰雪陆龟",30 },{"史莱姆之母",30 },{"丛林陆龟",30 },
    {"食人鱼",30 },{"星云浮怪",30 },{"游荡眼球怪鱼",30 },{"骷髅射手",30 },{"毒兔兔",30 },

    {"粉史莱姆",30 },{"木乃伊",30 },{"苔藓黄蜂",30 },{"幻灵",30 },
    {"漩泥怪",30 },{"沙虫",30 },{"装甲幻影魔",30 },{"丛林蜥蜴",30 },
    {"冰雪巨人",30 },{"戳刺先生",30 },{"骷髅狙击手",30 },{"装甲维京海盗",30 },{"血浆哥布林鲨鱼",30 },

    {"雪兽",30 },{"礼物宝箱怪",30 },{"岩石巨人",30 },{"蛾",30 },
    {"小丑",30 },{"变态人",30 },{"火龙战士",30 },{"冰雪人鱼",30 },
    {"星细胞",30 },{"沙漠幽魂",30 },{"精灵直升机",30 },{"光明史莱姆",30 },{"骷髅李小龙",30 },

    {"圣骑士",30 },{"恐怖鹦鹉螺",30 },{"钉头",30 },{"史莱姆之王",30 },
    {"沙尘精",30 },{"蜂王",30 },{"冰雪女王",30 },{"肉山",30 },

    };

    [HideInInspector]
    public static Dictionary<string, int> ChesssStartMana = new Dictionary<string, int>{

    {"丛林史莱姆",30 },{"诅咒骷髅头",30 },{"沙漠史莱姆",30 },{"滴滴怪",30 },
    {"流星头",30 },{"装甲骷髅",30 },{"愤怒的蒲公英",30 },{"冰雪蝙蝠",30 },
    {"蚁狮",30 },{"愤怒雨云怪",30 },{"德拉克龙",30 },{"丛林蜘蛛",30 },{"鬼魂",30 },

    {"冰雪精",30 },{"拉弥亚",30 },{"狼人",30 },{"不死矿工",30 },
    {"骷髅法师",30 },{"冰雪陆龟",30 },{"史莱姆之母",30 },{"丛林陆龟",30 },
    {"食人鱼",30 },{"星云浮怪",30 },{"游荡眼球怪鱼",30 },{"骷髅射手",30 },{"毒兔兔",30 },

    {"粉史莱姆",30 },{"木乃伊",30 },{"苔藓黄蜂",30 },{"幻灵",30 },
    {"漩泥怪",30 },{"沙虫",30 },{"装甲幻影魔",30 },{"丛林蜥蜴",30 },
    {"冰雪巨人",30 },{"戳刺先生",30 },{"骷髅狙击手",30 },{"装甲维京海盗",30 },{"血浆哥布林鲨鱼",30 },

    {"雪兽",30 },{"礼物宝箱怪",30 },{"岩石巨人",30 },{"蛾",30 },
    {"小丑",30 },{"变态人",30 },{"火龙战士",30 },{"冰雪人鱼",30 },
    {"星细胞",30 },{"沙漠幽魂",30 },{"精灵直升机",30 },{"光明史莱姆",30 },{"骷髅李小龙",30 },

    {"圣骑士",30 },{"恐怖鹦鹉螺",30 },{"钉头",30 },{"史莱姆之王",30 },
    {"沙尘精",30 },{"蜂王",30 },{"冰雪女王",30 },{"肉山",30 },

    };

    private ChessController ChessController;

    public Mana(ChessController ChessController)
    {
        ChessController = ChessController;

        //初始化最大法力值和开战前法力值
        Init();
    }
        
    private void Update()
    {
        
    }

    private void Init()
    {
        string ChessName = ChessController.Chess.uiname;

        if (ChesssMaxMana.ContainsKey(ChessName))
        {
            maxMana = ChesssMaxMana[ChessName];
        }


        if (ChesssStartMana.ContainsKey(ChessName))
        {
            currentMana = ChesssStartMana[ChessName];
        }


    }


    /// <summary>
    /// 增加法力值（来自攻击、被攻击等）
    /// </summary>
    public bool GainMana(int amount)
    {
        //磁花额外回蓝
        if (ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "磁花"))
        {
            int aliveChesss = ChessController.
                GetGamePlayController().
                GetAllChesssOnOwn().
                Where(n => n.isDead == false).
                Count();

            amount += aliveChesss;
        }

        //悠悠球袋无法释放技能
        if (ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "悠悠球袋"))
        {
            return false;
        }


        bool isSkillReady = false;

        if (ChessController.isDead) return isSkillReady;

        if (currentMana >= maxMana)
        {
            //魔力花只消耗75%蓝量
            if (ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "魔力花"))
            {
                currentMana = (int)(maxMana * 0.25f);
            }
            else
            {
                ClearMana();
            } 

            isSkillReady = true;
        }
        else
        {
            currentMana = Mathf.Min(maxMana, currentMana + amount);

            //魔力再生手环回复双倍生命值
            if (ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "魔力再生手环"))
            {
                ChessController.RecoverHp(amount * 2f);
            }

            isSkillReady = false;
        }
        return isSkillReady;
    }

    /// <summary>
    /// 清除法力值
    /// </summary>
    public void ClearMana()
    {
        currentMana = 0;

    }

    /// <summary>
    /// 还原法力值为开战前法力值
    /// </summary>
    public void ResetMana()
    {
        if (ChesssStartMana.ContainsKey(ChessController.Chess.uiname))
        {
            currentMana = ChesssStartMana[ChessController.Chess.uiname];
        }

        manaRegenRate = 5;
    }

    /// <summary>
    /// 直接获取法力值
    /// </summary>
    /// <param name="amount"></param>
    public void AddMana(int amount)
    {
        currentMana = Mathf.Min(maxMana, currentMana + amount);
    }
}