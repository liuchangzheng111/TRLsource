using UnityEngine;

/// <summary>
/// 棋子数据配置 - ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "NewChessData", menuName = "AutoChess/Chess Data")]
public class ChessData : ScriptableObject
{
    [Header("基础信息")]
    public string chessName;                     // 棋子名称
    public string description;                   // 棋子描述
    public Sprite icon;                          // 棋子图标
    public GameObject prefab;                    // 棋子预制体
    
    [Header("费用")]
    public int cost = 1;                         // 购买价格
    
    [Header("基础属性")]
    public float maxHealth = 100f;               // 最大生命值
    public float physicalAttack = 50f;           // 物理攻击力
    public float magicPower = 50f;               // 法强
    public float physicalArmor = 10f;            // 物理护甲
    public float magicResist = 0f;               // 魔法抗性
    [Range(0f, 1f)]
    public float reduction = 0f;                 // 伤害减免
    [Range(1, 5)]
    public float attackSpeed = 1f;               // 攻击速度（每秒攻击次数）
    public float moveSpeed = 3f;                 // 移动速度
    public float attackRange = 2f;               // 攻击范围
    
    [Header("法力值")]
    public float maxMana = 100f;                 // 最大法力值
    public float startingMana = 0f;              // 初始法力值
    
    [Header("暴击和增幅")]
    [Range(0f, 1f)]
    public float criticalChance = 0.25f;          // 暴击几率
    public float criticalMultiplier = 1.5f;      // 暴击倍率
    public float amplificationMultiplier = 1f;   // 伤害增幅

    [Header("吸血")]
    [Range(0f, 1f)]
    public float bloodSuckingMultiplier = 0f;   // 吸血倍率

    [Header("职业")]
    public ChessProfession profession = ChessProfession.PhysicalTank;          // 职业
    
    [Header("羁绊类型")]
    [Tooltip("第一个羁绊类型（可选）")]
    public ChessChainType type1;
    
    [Tooltip("第二个羁绊类型（可选）")]
    public ChessChainType type2;
    
    [Tooltip("第三个羁绊类型（可选）")]
    public ChessChainType type3;
}
