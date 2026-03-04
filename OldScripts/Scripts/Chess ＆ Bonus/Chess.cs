using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// 棋盘站位
public enum Position { Front, Back, General }
public enum Career { Warrior, Mage, Shooter, Summoner }

/// <summary>
/// 存储棋子的属性和信息
/// </summary>
[CreateAssetMenu(fileName = "DefaultChess", menuName = "AutoChess/Chess", order = 1)]
public class Chess : ScriptableObject
{
    ///物理模型
    public GameObject prefab;

    ///射弹
    public GameObject attackProjectile;

    ///UI名
    public string uiname;

    ///花费
    public int cost;

    ///第一羁绊
    public ChessType type1;

    ///第二羁绊
    public ChessType type2;

    ///第三羁绊
    public ChessType type3;

    ///棋盘定位
    public Position position;

    ///职业
    public Career career;

    ///血量
    public float health = 800;

    ///攻击力
    public float damage = 50;

    ///法强
    public float spellPower = 50;

    ///攻击范围
    public float attackRange = 1;

    ///防御
    public float defense = 20;

    ///减伤
    public float reduction = 0;

    ///攻击速度
    public float attackSpeed = 1;

    ///移动速度
    public float moveSpeed = 1;

    ///暴击率
    public float criticalChance = 0.25F;

    ///暴击伤害
    public float criticalDamage = 1;

    ///吸血
    public float stealHP = 0;

    ///伤害提升
    public float damageIncrease = 0;
    
    ///棋子图标
    public Sprite icon;
}


