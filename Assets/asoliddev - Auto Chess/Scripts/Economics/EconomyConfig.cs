using UnityEngine;

/// <summary>
/// 经济系统配置数据
/// </summary>
[CreateAssetMenu(fileName = "EconomyConfig", menuName = "AutoChess/Economy Config")]
public class EconomyConfig : ScriptableObject
{
    [Header("基础经济")]
    [Tooltip("每回合基础金币")]
    public int baseGoldPerRound = 5;

    [Tooltip("每回合获得的经验数")]
    public int roundExperience = 2;

    [Tooltip("利息率（每10金币 = 1利息）")]
    [Range(0f, 1f)]
    public float interestRate = 0.1f;
    
    [Tooltip("最大利息")]
    public int maxInterest = 5;
    
    [Header("商店")]
    [Tooltip("刷新商店费用")]
    public int shopRefreshCost = 2;
    
    [Tooltip("商店初始等级")]
    [Range(1, 10)]
    public int initialShopLevel = 1;
    
    [Tooltip("商店最大等级")]
    [Range(1, 10)]
    public int maxShopLevel = 10;
    
    [Header("经验系统")]
    [Tooltip("购买经验的价格")]
    public int experienceCost = 4;
    
    [Tooltip("每次购买获得的经验值")]
    public int experiencePerPurchase = 4;
    
    [Header("初始值")]
    [Tooltip("初始金币")]
    public int initialGold = 0;
    
    [Tooltip("初始等级")]
    [Range(1, 10)]
    public int initialLevel = 1;
    
    [Tooltip("初始玩家生命值")]
    [Range(1, 200)]
    public int initialPlayerHP = 100;
}

