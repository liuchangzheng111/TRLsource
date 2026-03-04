using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 棋子商店，刷新和购买经验
/// </summary>
public class ChessShop : MonoBehaviour
{
    public UIController uIController;
    public GamePlayController gamePlayController;
    public GameData gameData;

    ///存储可被购买棋子的数组
    private Chess[] availableChessArray;


    void Start()
    {
        RefreshShop(true);
    }

    void Update()
    {
        
    }

    /// <summary>
    /// 购买经验
    /// </summary>
    public void BuyLevel()
    {
        gamePlayController.BuyLevel();
    }

    /// <summary>
    /// 刷新商店
    /// </summary>
    public void RefreshShop(bool isFree)
    {
        //没有足够的金币
        if (gamePlayController.currentGold < 2 && isFree == false)
            return;


        //初始化数组
        availableChessArray = new Chess[5];

        //填充数组
        for (int i = 0; i < availableChessArray.Length; i++)
        {
            //获取随机棋子
            Chess Chess = GetRandomChessInfo();

            availableChessArray[i] = Chess;

            //加载棋子UI
            uIController.LoadShopItem(Chess, i);

            //展示
            uIController.ShowShopItems();
        }

        //金币减少2
        if(isFree == false)
            gamePlayController.currentGold -= 2;

        //更新UI
        uIController.UpdateUI();
    }

    /// <summary>
    /// 点击购买
    /// </summary>
    /// <param name="index"></param>
    public void OnChessFrameClicked(int index)
    {    
        bool isSucces = gamePlayController.BuyChessFromShop(availableChessArray[index]);

        if(isSucces)
            uIController.HideChessFrame(index);
    }

    /// <summary>
    /// 随机棋子
    /// </summary>
    public Chess GetRandomChessInfo()
    {
        int rand = Random.Range(0, gameData.ChesssArray.Length);

        return gameData.ChesssArray[rand];
    }


}
