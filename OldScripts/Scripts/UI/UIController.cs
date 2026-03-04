using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 更新和控制UI元素
/// </summary>
public class UIController : MonoBehaviour
{
    public ChessShop ChessShop;
    public GamePlayController gamePlayController;

    public GameObject[] ChesssFrameArray;
    public GameObject[] bonusPanels;

    //可滚动羁绊栏引用
    public ScrollableBonusBar scrollableBonusBar;

    //装备槽引用
    public EquipmentUI equipment;

    public Text timerText;
    public Text ChessCountText;
    public Text goldText;
    public Text hpText;
    public Text battleCountText;
    public TextMeshProUGUI RonudStreak;

    public Image StreakIcon;
    public Sprite Win;
    public Sprite Lose;

    public GameObject shop;
    public GameObject restartButton;
    public GameObject placementText;
    public GameObject gold;
    public GameObject bonusContainer;
    public GameObject bonusUIPrefab;

    //战场物体
    public GameObject Party;
    public TextMeshPro PartyValue;


    #region 商店UI

    /// <summary>
    /// 当商店面板的棋子被点击时调用
    /// </summary>
    public void OnChessClicked()
    {
        //获取被点击的棋子名称
        string name = EventSystem.current.currentSelectedGameObject.transform.parent.name;

        //计算购买的序号
        string defaultName = "Chess container ";
        int ChessFrameIndex = int.Parse(name.Substring(defaultName.Length, 1));

        //管理商店的点击
        ChessShop.OnChessFrameClicked(ChessFrameIndex);
    }

    /// <summary>
    /// 刷新商店按钮
    /// </summary>
    public void Refresh_Click()
    {
        ChessShop.RefreshShop(false);   
    }

    /// <summary>
    /// 购买经验按钮
    /// </summary>
    public void BuyXP_Click()
    {
        ChessShop.BuyLevel();
    }

    /// <summary>
    /// 关闭商店中的指定棋子UI显示
    /// </summary>
    public void HideChessFrame(int index)
    {
        ChesssFrameArray[index].transform.Find("Chess").gameObject.SetActive(false);
    }

    /// <summary>
    /// 使商店棋子可见
    /// </summary>
    public void ShowShopItems()
    {
        //显示所有商店棋子
        for (int i = 0; i < ChesssFrameArray.Length; i++)
        {
            ChesssFrameArray[i].transform.Find("Chess").gameObject.SetActive(true);
        }
    }

    /// <summary>
    /// 在UI上将棋子信息显示到给定的索引到商店
    /// </summary>
    /// <param name="Chess"></param>
    /// <param name="index"></param>
    public void LoadShopItem(Chess Chess, int index)
    {
        //获取UI组件
        Transform ChessUI = ChesssFrameArray[index].transform.Find("Chess");
        Transform top = ChessUI.Find("top");
        Transform bottom = ChessUI.Find("bottom");
        Transform type1 = top.Find("type 1");
        Transform type2 = top.Find("type 2");
        Transform type3 = top.Find("type 3");
        Transform name = bottom.Find("Name");
        Transform cost = bottom.Find("Cost");
        Transform icon1 = top.Find("icon 1");
        Transform icon2 = top.Find("icon 2");
        Transform icon3 = top.Find("icon 3");
        Transform image = top.Find("Image");

        //更新UI
        switch (Chess.cost)
        {
            case 1: ChessUI.GetComponent<Image>().color = new Color32(255, 255, 255, 50); break;
            case 2: ChessUI.GetComponent<Image>().color = new Color32(100, 255, 100, 50); break;
            case 3: ChessUI.GetComponent<Image>().color = new Color32(0, 171, 255, 50); break;
            case 4: ChessUI.GetComponent<Image>().color = new Color32(200, 0, 255, 50); break;
            case 5: ChessUI.GetComponent<Image>().color = new Color32(255, 175, 0, 50); break;
            case 7: ChessUI.GetComponent<Image>().color = new Color32(255, 0, 0, 50); break;
            default: ChessUI.GetComponent<Image>().color = new Color32(255, 255, 255, 0); break;
        }
    
        name.GetComponent<Text>().text = Chess.uiname;
        cost.GetComponent<Text>().text = Chess.cost.ToString();
        image.GetComponent<Image>().sprite = Chess.icon;
        if (Chess.type1 != null)
        {
            type1.GetComponent<Text>().text = Chess.type1.displayName;
            icon1.GetComponent<Image>().sprite = Chess.type1.icon;
            icon1.GetComponent<Image>().enabled = true;
        }
        else
        {
            type1.GetComponent<Text>().text = "";
            icon1.GetComponent<Image>().enabled = false;
        }
        if (Chess.type2 != null)
        {
            type2.GetComponent<Text>().text = Chess.type2.displayName;
            icon2.GetComponent<Image>().sprite = Chess.type2.icon;
            icon2.GetComponent<Image>().enabled = true;
        }
        else
        {
            type2.GetComponent<Text>().text = "";
            icon2.GetComponent<Image>().enabled = false;
        }
        if (Chess.type3 != null)
        {
            type3.GetComponent<Text>().text = Chess.type3.displayName;
            icon3.GetComponent<Image>().sprite = Chess.type3.icon;
            icon3.GetComponent<Image>().enabled = true; 
        }
        else { 
            type3.GetComponent<Text>().text = "";
            icon3.GetComponent<Image>().enabled = false;
        }
    }

    #endregion
    
    /// <summary>
    /// 更新UI函数
    /// </summary>
    public void UpdateUI()
    {
        goldText.text = gamePlayController.currentGold.ToString();
        ChessCountText.text = gamePlayController.currentChessCount.ToString() + " / " + gamePlayController.currentChessLimit.ToString();
        hpText.text = "HP " + gamePlayController.currentHP.ToString();

        //使用可滚动羁绊栏
        if (scrollableBonusBar != null)
        {
            scrollableBonusBar.UpdateBonuses();
        }

        //装备槽更新
        if (equipment != null)
        {
            equipment.UpdateEquipment();
        }

        //战斗次数更新
        battleCountText.text = $"{gamePlayController.battleCount}";

        //连胜（败）
        RonudStreak.text = gamePlayController.dataRecording.isWin ? gamePlayController.dataRecording.winningStreak.ToString() : gamePlayController.dataRecording.loseStreak.ToString();

        StreakIcon.sprite = gamePlayController.dataRecording.isWin ? Win : Lose;

        //派对羁绊
        if (gamePlayController.activeBonusList.Exists(n => n.ChessBonusType == ChessBonusType.party))
        {
            Party.SetActive(true);
            PartyValue.text = gamePlayController.ChessBonusEffect.partyValue.ToString();
        }
        else
        {
            Party.SetActive(false);
            PartyValue.text = "";
        }

    }

    /// <summary>
    /// 更新时间UI
    /// </summary>
    public void UpdateTimerText()
    {
        timerText.text = gamePlayController.timerDisplay.ToString() + "s";
    }

    /// <summary>
    /// 设置计时器UI可见
    /// </summary>
    /// <param name="b"></param>
    public void SetTimerTextActive(bool b)
    {
        timerText.gameObject.SetActive(b);

        placementText.SetActive(b);
    }

    /// <summary>
    /// 显示输掉游戏界面
    /// </summary>
    public void ShowLossScreen()
    {
        SetTimerTextActive(false);
        shop.SetActive(false);
        gold.SetActive(false);
        

        restartButton.SetActive(true);
    }

    /// <summary>
    /// 当游戏开始时显示游戏画面
    /// </summary>
    public void ShowGameScreen()
    {
        SetTimerTextActive(true);
        shop.SetActive(true);
        gold.SetActive(true);


        restartButton.SetActive(false);
    }


    /// <summary>
    /// 重新开始按钮
    /// </summary>
    public void Restart_Click()
    {
        gamePlayController.RestartGame();
    }
}
