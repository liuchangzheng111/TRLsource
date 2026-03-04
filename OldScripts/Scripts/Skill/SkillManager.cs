using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Diagnostics;


public class SkillManager : MonoBehaviour 
{
    //羁绊数据
    public GameData gameData;

    //游戏控制器
    public GamePlayController playController;

    //当前释放技能的棋子控制器
    private ChessController currentChess;

    private bool canCritical;

    private void Start()
    {
        canCritical = false;
    }

    private void Update()
    {
        
    }


    public void ReleaseSkill(ChessController ChessController)
    {
        switch (ChessController.Chess.uiname)
        {
            #region 一费
            case " 丛林史莱姆":break;
            case "诅咒骷髅头": break;
            case "沙漠史莱姆": break;
            case "滴滴怪": break;
            case "流星头": break;
            case "装甲骷髅": break;
            case "愤怒的蒲公英": break;
            case "冰雪蝙蝠": break;
            case "蚁狮": break;
            case "愤怒雨云怪": break;
            case "德拉克龙": break;
            case "丛林蜘蛛": break;
            case "鬼魂": break;
            #endregion

            #region 二费
            case "冰雪精": break;
            case "拉弥亚": break;
            case "狼人": break;
            case "不死矿工": break;
            case "骷髅法师": break;
            case "冰雪陆龟": break;
            case "史莱姆之母": break;
            case "丛林陆龟": break;
            case "食人鱼": break;
            case "星云浮怪": break;
            case "游荡眼球怪鱼": break;
            case "骷髅射手": break;
            case "毒兔兔": break;
            #endregion

            #region 三费
            case "粉史莱姆": break;
            case "木乃伊": break;
            case "苔藓黄蜂": break;
            case "幻灵": break;
            case "漩泥怪": break;
            case "沙虫": break;
            case "装甲幻影魔": break;
            case "丛林蜥蜴": break;
            case "冰雪巨人": break;
            case "戳刺先生": break;
            case "骷髅狙击手": break;
            case "装甲维京海盗": break;
            case "血浆哥布林鲨鱼": break;
            #endregion

            #region 四费
            case "雪兽": break;
            case "礼物宝箱怪": break;
            case "岩石巨人": break;
            case "蛾": break;
            case "小丑": break;
            case "变态人": break;
            case "火龙战士": break;
            case "冰雪人鱼": break;
            case "星细胞": break;
            case "沙漠幽魂": break;
            case "精灵直升机": break;
            case "光明史莱姆": break;
            case "骷髅李小龙": break;
            #endregion

            #region 五费
            case "圣骑士": break;
            case "恐怖鹦鹉螺": break;
            case "钉头": break;
            case "史莱姆之王": break;
            case "沙尘精": break;
            case "蜂王": break;
            case "冰雪女王": break;
            case "肉山": break;
            #endregion

            default:
                return;
        }
    }

    public void YesForCanCritical()
    {
        canCritical = true;
    } 
}