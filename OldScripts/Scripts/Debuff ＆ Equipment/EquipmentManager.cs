using static UnityEditor.Progress;
using UnityEngine.EventSystems;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;
using System.Collections.Generic;
using UnityEngine.UI;

public class EquipmentManager
{
    /// <summary>
    /// 玩家持有的在装备槽里的装备
    /// </summary>
    public static List<Equipment> equipmentList = new List<Equipment>();

    /// <summary>
    /// 玩家拥有的所有装备
    /// </summary>
    public static List<Equipment> AllEquipments = new List<Equipment>();

    [HideInInspector]
    ///3个装备槽
    public List<Equipment> equippedItems = new List<Equipment>();

    ///不占空间的装备
    public List<Equipment> Space_savingEquipments = new List<Equipment>();

    public EquipmentLibrary equipLibrary = GameObject.Find("Scripts").GetComponent<EquipmentLibrary>();

    //装备槽UI
    public EquipmentUI equipmentUI = GameObject.Find("EquipmentPanel").GetComponent<EquipmentUI>();

    public ChessController currentChess;

    public EquipmentManager(ChessController _Chess)
    {
        currentChess = _Chess;
    }

    public int GetEquipmentCount(ChessController ChessController)
    {
        return ChessController.equipmentManager.equippedItems.Count;
    }

    /// <summary>
    /// 尝试装备物品
    /// </summary>
    /// <param name="equipment"></param>
    /// <returns></returns>
    public bool TryEquipItem(Equipment equipment)
    {
        //是否只能装备一件
        if (equipment.isUnique && (equippedItems.Contains(equipment) || Space_savingEquipments.Contains(equipment)))
        {
            return false;
        }

        //常规装备
        if (equipment.id <= 3 && equipment.id >= 1)
        {
            //无额外装备栏
            if (equippedItems.Count > 2) return false;

            equippedItems.Add(equipment);

            return true;
        }
        //功能物件
        else if (equipment.id == 4)
        {
            //如果有装备且为准备阶段
            if (equippedItems.Count != 0 && currentChess.GetGamePlayController().currentGameStage == GameStage.Preparation)
            {
                //拆卸器
                if (equipment.uiname == "拆卸器")
                {
                    foreach (var item in equippedItems)
                    {
                        equipmentList.Add(item);
                    }
                    equippedItems.Clear();

                    return true;
                }

                //重铸器
                else if (equipment.uiname == "重铸器")
                {
                    foreach (var item in equippedItems)
                    {
                        equipmentList.Add(equipLibrary.GetRandomEquipmentInSameQuality(item));
                    }
                    equippedItems.Clear();

                    return true;
                }
            }
            //如果有棋子
            else if (currentChess != null)
            {
                //普通复制器
                if (equipment.uiname == "普通复制器")
                {
                    //仅能复制不大于三费的棋子
                    if (currentChess.Chess.cost > 3)
                        return false;

                    return currentChess.GetGamePlayController().TryGetNewChess(currentChess.Chess);
                }

                //高级复制器
                else if (equipment.uiname == "高级复制器")
                {
                    return currentChess.GetGamePlayController().TryGetNewChess(currentChess.Chess);
                }
            }

            return false;
        }
        //其他装备
        else if (equipment.id == 5)
        {
            //自然之力不占装备栏
            if (equipment.uiname == "自然之力")
            {
                //为羁绊成员且不在备战席
                if (currentChess.isBonusMember("密林") && currentChess.gridType == Map.GRIDTYPE_HEXA_MAP)
                {
                    Space_savingEquipments.Add(equipment);

                    return true;
                }
            }
            return false;
        }
        return false;
    }

}
