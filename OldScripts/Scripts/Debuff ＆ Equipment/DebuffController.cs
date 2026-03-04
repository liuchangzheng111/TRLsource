using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;

public class DebuffType {

    public Debuff debuff;

    public float remainingTime;

    public DebuffType(Debuff debuff, float remainingTime)
    {
        this.debuff = debuff;
        this.remainingTime = remainingTime;
    }
}


public class DebuffController
{
    public Dictionary<string, DebuffType> activeDebuffs = new Dictionary<string, DebuffType>();

    public DebuffLibrary debuffLibrary = GameObject.Find("Scripts").GetComponent<DebuffLibrary>();

    private ChessController Chess;
    private GamePlayController gamePlayController;

    public DebuffController(ChessController champ, GamePlayController gp)
    {
        Chess = champ;
        gamePlayController = gp;
    }

    /// <summary>
    /// 添加Debuff
    /// </summary>
    public void AddDebuff(string debuffName, ChessController ChessController)
    {
        //是否免疫
        if (checkImmunity(debuffName, ChessController))
            return;

        //开始添加
        if (debuffLibrary.Library.ContainsKey(debuffName))
        {
            //点金石持续时间减半
            float TimeRate = 1f;

            if(ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "点金石"))
            {
                TimeRate = 0.5f;
            }

            //若为水烛debuff，加入全局目标列表
            if (debuffName == "水烛")
            {
                gamePlayController.AddWaterCandleTarget(Chess);
                
                //立即触发敌方目标重置（让敌方立即锁定自己）
                ForceEnemiesRetarget();
            }

            //如果Debuff已存在，刷新持续时间

            //debuff只有一级：
            if (debuffName.Length == 2)
            {
                if (activeDebuffs.ContainsKey(debuffName))
                {
                    activeDebuffs[debuffName].remainingTime = debuffLibrary.Library[debuffName].Duration * TimeRate;
                }
                else
                {
                    activeDebuffs.Add(debuffName, new DebuffType(debuffLibrary.Library[debuffName], debuffLibrary.Library[debuffName].Duration));
                }
            }
            //debuff有三级：
            else if (debuffName.Length == 3)
            {
                string level = debuffName.Substring(2, 1);
                string kind = debuffName.Substring(0, 2);

                if (level == "3")
                {
                    activeDebuffs.Remove(kind + "1");
                    activeDebuffs.Remove(kind + "2");
                }
                if (level == "2")
                {
                    activeDebuffs.Remove(kind + "1");
                }

                if (activeDebuffs.ContainsKey(debuffName))
                {
                    activeDebuffs[debuffName].remainingTime = debuffLibrary.Library[debuffName].Duration * TimeRate;
                }
                else
                {
                    activeDebuffs.Add(debuffName, new DebuffType(debuffLibrary.Library[debuffName], debuffLibrary.Library[debuffName].Duration));
                }
            }
        }
    }

    /// <summary>
    /// 移除Debuff
    /// </summary>
    public void RemoveDebuff(string debuffName)
    {
        if (activeDebuffs.ContainsKey(debuffName))
        {
            activeDebuffs.Remove(debuffName);

            //若为水烛debuff，从全局列表移除
            if (debuffName == "水烛")
            {
                gamePlayController.RemoveWaterCandleTarget(Chess);
                //立即触发敌方目标重置（恢复正常目标）
                ForceEnemiesRetarget();
            }
        }
    }

    /// <summary>
    /// 清除所有Debuff
    /// </summary>
    public void ClearAllDebuffs()
    {
        activeDebuffs.Clear();
    }

    /// <summary>
    /// 检查是否免疫
    /// </summary>
    /// <param name="debuffName"></param>
    /// <param name="ChessController"></param>
    public bool checkImmunity(string debuffName, ChessController ChessController)
    {
        //血月成员免疫流血
        if (debuffName.Substring(0, 2) == "流血" && ChessController.isBonusMember("血月"))
            return true;

        //粘性绷带免疫流血
        if (debuffName.Substring(0, 2) == "流血" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "粘性绷带"))
            return true;

        //盔甲抛光剂免疫碎甲
        if (debuffName.Substring(0, 2) == "碎甲" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "盔甲抛光剂"))
            return true;

        //牛黄免疫中毒
        if (debuffName.Substring(0, 2) == "中毒" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "牛黄"))
            return true;

        //蒙眼布免疫黑暗
        if (debuffName.Substring(0, 2) == "黑暗" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "蒙眼布"))
            return true;

        //快走时钟免疫带电
        if (debuffName.Substring(0, 2) == "带电" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "快走时钟"))
            return true;

        //暖手宝免疫寒冷
        if (debuffName.Substring(0, 2) == "寒冷" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "暖手宝"))
            return true;

        //丛林玫瑰免疫恶臭
        if (debuffName.Substring(0, 2) == "恶臭" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "丛林玫瑰"))
            return true;

        //扩音器免疫眩晕
        if (debuffName.Substring(0, 2) == "眩晕" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "扩音器"))
            return true;

        //邪眼免疫诅咒
        if (debuffName.Substring(0, 2) == "诅咒" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "邪眼"))
            return true;

        //袖珍镜免疫热恋
        if (debuffName.Substring(0, 2) == "热恋" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "袖珍镜"))
            return true;

        //三折地图免疫困惑
        if (debuffName.Substring(0, 2) == "困惑" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "三折地图"))
            return true;

        //维生素免疫虚弱
        if (debuffName.Substring(0, 2) == "虚弱" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "维生素"))
            return true;

        //点金石免疫耐药
        if (debuffName.Substring(0, 2) == "耐药" && ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "点金石"))
            return true;

        //十字章护盾免疫所有减益
        if (ChessController.equipmentManager.equippedItems.Exists(n => n.uiname == "十字章护盾"))
            return true;

        return false;
    }

    /// <summary>
    /// 强制棋子重新找目标（服务于水烛debuff）
    /// </summary>
    private void ForceEnemiesRetarget()
    {
        if (Chess.teamID == ChessController.TEAMID_PLAYER)
        {
            //玩家方的水烛目标变化，强制所有AI棋子重新找目标
            foreach (var aiChamp in gamePlayController.aIopponent.GetAllChesssOnOwn())
            {
                aiChamp.ResetTarget();
            }
        }
        else
        {
            //AI方的水烛目标变化，强制所有玩家棋子重新找目标
            foreach (var playerChamp in gamePlayController.GetAllChesssOnOwn())
            {
                playerChamp.ResetTarget();
            }
        }
    }
}

