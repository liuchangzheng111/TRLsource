using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 羁绊类型
/// </summary>
[CreateAssetMenu(fileName = "DefaultChessType", menuName = "AutoChess/ChessType", order = 2)]
public class ChessType : ScriptableObject
{
    ///羁绊名
    public string displayName = "name";

    ///羁绊图标
    public Sprite icon;

    ///羁绊控制
    public ChessBonus ChessBonus;

}
