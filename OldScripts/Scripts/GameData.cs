using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 存储基本游戏数据
/// </summary>
public class GameData : MonoBehaviour
{
    ///存储所有可用的棋子，所有棋子必须从编辑器分配给脚本游戏对象
    public Chess[] ChesssArray;

    ///存储所有可用的羁绊，所有羁绊必须从编辑器分配给脚本游戏对象
    public ChessType[] ChessTypesArray;

    ///存储所有可用的Debuff，所有Debuff在DebuffLibrary中维护，必须从编辑器分配给脚本游戏对象
    public DebuffLibrary debuffLibrary;    

    ///装备库引用
    public EquipmentLibrary equipmentLibrary;
}
