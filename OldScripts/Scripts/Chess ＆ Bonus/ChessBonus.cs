using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ChessBonusType {
    armourer, assassinate, blizzard,
    bloodmoon, curse, desert,
    jungle, mage, localLegend,
    moon, newcomer_package, 
    pain, party, psychic, 
    shooter, slime, 
    speed, summoner, tank, 
    warrior, Nature_Wrath,
    Frost_Moon, Career,
    Bloodthirsty, Sand_Tornado
};

/// <summary>
/// 羁绊控制
/// </summary>
[System.Serializable]
public class ChessBonus
{
    ///羁绊层级数
    public int ChessLevel = 0;

    ///激活羁绊的层数
    public int[] ChessEnable;

    ///羁绊类型
    public ChessBonusType ChessBonusType;

    ///实例化效果预制件当羁绊的激活
    public GameObject effectPrefab;
}
