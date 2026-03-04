using System.Collections.Generic;
using System.Linq;
using System.Collections.ObjectModel;
using UnityEngine;

/// <summary>
/// 羁绊管理器 - 管理羁绊的计算和应用
/// </summary>
public class ChainManager : MonoBehaviour
{
    private static ChainManager _instance;
    public static ChainManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<ChainManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("ChainManager");
                    _instance = go.AddComponent<ChainManager>();
                }
            }
            return _instance;
        }
    }
    
    // 玩家方的羁绊计数（Key: ChessChainType, Value: 数量）
    private Dictionary<ChessChainType, int> _playerChainCounts = new Dictionary<ChessChainType, int>();
    
    // 敌方羁绊计数
    private Dictionary<ChessChainType, int> _enemyChainCounts = new Dictionary<ChessChainType, int>();
    
    // 玩家方已激活的羁绊（Key: ChessChainType, Value: 激活等级）
    private Dictionary<ChessChainType, int> _playerActiveChains = new Dictionary<ChessChainType, int>();
    
    // 敌方已激活的羁绊
    private Dictionary<ChessChainType, int> _enemyActiveChains = new Dictionary<ChessChainType, int>();
    
    // 玩家方未激活的羁绊（Key: ChessChainType, Value: 当前计数）
    private Dictionary<ChessChainType, int> _playerInactiveChains = new Dictionary<ChessChainType, int>();
    
    // 敌方未激活的羁绊
    private Dictionary<ChessChainType, int> _enemyInactiveChains = new Dictionary<ChessChainType, int>();
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeChainSystem();
    }
    
    private void Start()
    {
        SubscribeToEvents();
    }
    
    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }
    
    /// <summary>
    /// 初始化羁绊系统
    /// </summary>
    private void InitializeChainSystem()
    {
        _playerChainCounts.Clear();
        _enemyChainCounts.Clear();
        _playerActiveChains.Clear();
        _enemyActiveChains.Clear();
        _playerInactiveChains.Clear();
        _enemyInactiveChains.Clear();
    }
    
    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        EventSystem.Instance.Subscribe(GameEventType.ChessPieceDeployed, OnChessPieceDeployed);
        EventSystem.Instance.Subscribe(GameEventType.ChessPieceUndeployed, OnChessPieceUndeployed);
        EventSystem.Instance.Subscribe(GameEventType.BattleStart, OnBattleStart);
        EventSystem.Instance.Subscribe(GameEventType.PreparationPhaseStart, OnPreparationPhaseStart);
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance == null) return;
        
        EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceDeployed, OnChessPieceDeployed);
        EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceUndeployed, OnChessPieceUndeployed);
        EventSystem.Instance.Unsubscribe(GameEventType.BattleStart, OnBattleStart);
        EventSystem.Instance.Unsubscribe(GameEventType.PreparationPhaseStart, OnPreparationPhaseStart);
    }
    
    #region 事件回调
    
    /// <summary>
    /// 棋子部署事件回调
    /// </summary>
    private void OnChessPieceDeployed(object data)
    {
        if (data is DeploymentData deploymentData && deploymentData.chess != null)
        {
            UpdateChainCounts(deploymentData.chess, true);
        }
    }
    
    /// <summary>
    /// 棋子撤回事件回调
    /// </summary>
    private void OnChessPieceUndeployed(object data)
    {
        if (data is ChessPiece chess && chess != null)
        {
            UpdateChainCounts(chess, false);
        }
    }
   
    /// <summary>
    /// 战斗开始事件回调
    /// </summary>
    private void OnBattleStart(object data)
    {        
        // 应用羁绊效果（开战前）
        ApplyChainEffectsBeforeBattle(true);  // 玩家方
        ApplyChainEffectsBeforeBattle(false); // 敌方
    }
    
    /// <summary>
    /// 准备阶段开始事件回调
    /// </summary>
    private void OnPreparationPhaseStart(object data)
    {
        // 准备阶段开始时重新计算羁绊
        // RecalculateAllChains();
    }
    
    #endregion
    
    #region 羁绊计数管理
    
    /// <summary>
    /// 更新羁绊计数
    /// </summary>
    /// <param name="chess">棋子</param>
    /// <param name="isAdded">是否添加（true=添加，false=移除）</param>
    private void UpdateChainCounts(ChessPiece chess, bool isAdded)
    {
        if (chess == null || chess.Data == null) return;

        //如果场上已有同种棋子，则不更新羁绊计数
        if (BattleManager.Instance.IsChessOnBattleField(chess)) return;

        bool isPlayerSide = chess.IsPlayerSide;

        RecalculateChainsForSide(isPlayerSide);
    }
    
    /// <summary>
    /// 重新计算所有羁绊
    /// </summary>
    private void RecalculateAllChains()
    {
        // 重新计算玩家方羁绊
        RecalculateChainsForSide(true);
        
        // 重新计算敌方羁绊
        RecalculateChainsForSide(false);
    }
    
    /// <summary>
    /// 重新计算指定方的羁绊
    /// </summary>
    private void RecalculateChainsForSide(bool isPlayerSide)
    {
        // 清空计数
        var chainCounts = isPlayerSide ? _playerChainCounts : _enemyChainCounts;
        chainCounts.Clear();
        
        // 获取所有已部署的棋子
        List<ChessPiece> deployedChesses = GetDeployedChesses(isPlayerSide);

        // 按羁绊类型分组，统计每个羁绊类型有多少种不同的棋子
        Dictionary<ChessChainType, HashSet<ChessData>> chainTypeToChessData = new Dictionary<ChessChainType, HashSet<ChessData>>();

        // 遍历所有已部署的棋子
        foreach (var chess in deployedChesses)
        {
            if (chess == null || chess.Data == null || !chess.IsAlive) continue;
            
            ChessData chessData = chess.Data;
            
            // 统计每个羁绊类型，使用HashSet确保同种棋子（相同的ChessData引用）只计算一次
            if (chessData.type1 != null)
            {
                AddChessDataToChainType(chessData.type1, chessData, chainTypeToChessData);
            }
            if (chessData.type2 != null)
            {
                AddChessDataToChainType(chessData.type2, chessData, chainTypeToChessData);
            }
            if (chessData.type3 != null)
            {
                AddChessDataToChainType(chessData.type3, chessData, chainTypeToChessData);
            }
        }
        
        // 将HashSet的大小转换为计数（不同种类的棋子数量）
        foreach (var kvp in chainTypeToChessData)
        {
            chainCounts[kvp.Key] = kvp.Value.Count;
        }
        
        // 重新计算激活的羁绊
        RecalculateActiveChains(isPlayerSide);
    }
    
    /// <summary>
    /// 将棋子数据添加到指定羁绊类型的集合中（用于去重）
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    /// <param name="chessData">棋子数据（ScriptableObject引用）</param>
    /// <param name="chainTypeToChessData">羁绊类型到棋子数据集合的映射</param>
    /// <remarks>
    /// 使用HashSet确保相同种类的棋子（相同的ChessData引用）只计算一次。
    /// ScriptableObject使用引用比较，所以相同资源的不同实例会被正确去重。
    /// </remarks>
    private void AddChessDataToChainType(ChessChainType chainType, ChessData chessData, Dictionary<ChessChainType, HashSet<ChessData>> chainTypeToChessData)
    {
        if (chainType == null || chessData == null) return;
        
        if (!chainTypeToChessData.ContainsKey(chainType))
        {
            chainTypeToChessData[chainType] = new HashSet<ChessData>();
        }
        
        // HashSet会自动去重，相同种类的棋子（相同的ChessData引用）只会添加一次
        chainTypeToChessData[chainType].Add(chessData);
    }
    
    /// <summary>
    /// 重新计算激活的羁绊
    /// </summary>
    private void RecalculateActiveChains(bool isPlayerSide)
    {
        var chainCounts = isPlayerSide ? _playerChainCounts : _enemyChainCounts;
        var activeChains = isPlayerSide ? _playerActiveChains : _enemyActiveChains;
        var inactiveChains = isPlayerSide ? _playerInactiveChains : _enemyInactiveChains;
        
        // 保存之前的激活状态，用于检测变化
        Dictionary<ChessChainType, int> previousActiveChains = new Dictionary<ChessChainType, int>(activeChains);
        
        activeChains.Clear();
        inactiveChains.Clear();
        
        foreach (var kvp in chainCounts)
        {
            ChessChainType type = kvp.Key;
            int count = kvp.Value;
            
            if (type != null && type.chain != null)
            {
                int activeLevel = type.GetActiveLevel(count);
                if (activeLevel > 0)
                {
                    // 已激活的羁绊
                    activeChains[type] = activeLevel;
                    
                    // 检测羁绊状态变化并发布相应事件
                    if (previousActiveChains.ContainsKey(type))
                    {
                        int previousLevel = previousActiveChains[type];
                        if (previousLevel != activeLevel)
                        {
                            // 羁绊等级变化
                            PublishChainLevelChanged(type, previousLevel, activeLevel, isPlayerSide);
                        }
                    }
                    else
                    {
                        // 新激活的羁绊
                        PublishChainActivated(type, activeLevel, isPlayerSide);
                    }
                }
                else
                {
                    // 未激活的羁绊（计数大于0但未达到激活条件）
                    if (count > 0)
                    {
                        inactiveChains[type] = count;
                    }
                }
            }
        }
        
        // 检测失效的羁绊
        foreach (var kvp in previousActiveChains)
        {
            if (!activeChains.ContainsKey(kvp.Key))
            {
                // 羁绊失效
                PublishChainDeactivated(kvp.Key, kvp.Value, isPlayerSide);
            }
        }
        
        // 发布羁绊更新事件（用于UI更新）
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Publish(GameEventType.UIUpdate, "ChainUpdate");
        }
    }

    /// <summary>
    /// 发布羁绊激活事件
    /// </summary>
    private void PublishChainActivated(ChessChainType chainType, int level, bool isPlayerSide)
    {
        if (EventSystem.Instance != null)
        {
            ChainEventData eventData = new ChainEventData
            {
                chainType = chainType,
                level = level,
                isPlayerSide = isPlayerSide
            };
            EventSystem.Instance.Publish(GameEventType.ChainActivated, eventData);
        }
    }

    /// <summary>
    /// 发布羁绊失效事件
    /// </summary>
    private void PublishChainDeactivated(ChessChainType chainType, int previousLevel, bool isPlayerSide)
    {
        if (EventSystem.Instance != null)
        {
            ChainEventData eventData = new ChainEventData
            {
                chainType = chainType,
                level = previousLevel,
                isPlayerSide = isPlayerSide
            };
            EventSystem.Instance.Publish(GameEventType.ChainDeactivated, eventData);
        }
    }

    /// <summary>
    /// 发布羁绊等级变化事件
    /// </summary>
    private void PublishChainLevelChanged(ChessChainType chainType, int previousLevel, int newLevel, bool isPlayerSide)
    {
        if (EventSystem.Instance != null)
        {
            ChainLevelChangedData eventData = new ChainLevelChangedData
            {
                chainType = chainType,
                previousLevel = previousLevel,
                newLevel = newLevel,
                isPlayerSide = isPlayerSide
            };
            EventSystem.Instance.Publish(GameEventType.ChainLevelChanged, eventData);
        }
    }
    
    #endregion
    
    #region 公共接口
    
    /// <summary>
    /// 获取指定羁绊类型的棋子数量
    /// </summary>
    /// <param name="type">羁绊类型</param>
    /// <param name="isPlayerSide">是否玩家方</param>
    /// <returns>棋子数量</returns>
    public int GetChainCount(ChessChainType type, bool isPlayerSide)
    {
        var chainCounts = isPlayerSide ? _playerChainCounts : _enemyChainCounts;
        
        if (type == null || !chainCounts.ContainsKey(type))
        {
            return 0;
        }
        
        return chainCounts[type];
    }
    
    /// <summary>
    /// 获取指定羁绊类型的激活等级
    /// </summary>
    /// <param name="type">羁绊类型</param>
    /// <param name="isPlayerSide">是否玩家方</param>
    /// <returns>激活等级（0表示未激活）</returns>
    public int GetActiveChainLevel(ChessChainType type, bool isPlayerSide)
    {
        var activeChains = isPlayerSide ? _playerActiveChains : _enemyActiveChains;
        
        if (type == null || !activeChains.ContainsKey(type))
        {
            return 0;
        }
        
        return activeChains[type];
    }
    
    /// <summary>
    /// 获取指定方的羁绊计数字典
    /// </summary>
    /// <param name="isPlayerSide">是否玩家方（true=玩家方，false=敌方）</param>
    /// <returns>羁绊计数字典（Key: ChessChainType, Value: 计数）</returns>
    public Dictionary<ChessChainType, int> GetChainCountsBySide(bool isPlayerSide)
    {
        return isPlayerSide ? _playerChainCounts : _enemyChainCounts;
    }

    /// <summary>
    /// 获取所有已激活的羁绊
    /// </summary>
    /// <param name="isPlayerSide">是否玩家方</param>
    /// <returns>已激活的羁绊字典（Key: ChessChainType, Value: 激活等级）</returns>
    public Dictionary<ChessChainType, int> GetActiveChains(bool isPlayerSide)
    {
        var activeChains = isPlayerSide ? _playerActiveChains : _enemyActiveChains;
        return new Dictionary<ChessChainType, int>(activeChains);
    }
    
    /// <summary>
    /// 获取所有未激活的羁绊
    /// </summary>
    /// <param name="isPlayerSide">是否玩家方</param>
    /// <returns>未激活的羁绊字典（Key: ChessChainType, Value: 当前计数）</returns>
    public Dictionary<ChessChainType, int> GetInactiveChains(bool isPlayerSide)
    {
        var inactiveChains = isPlayerSide ? _playerInactiveChains : _enemyInactiveChains;
        return new Dictionary<ChessChainType, int>(inactiveChains);
    }
    
    /// <summary>
    /// 检查指定羁绊类型是否未激活
    /// </summary>
    /// <param name="type">羁绊类型</param>
    /// <param name="isPlayerSide">是否玩家方</param>
    /// <returns>是否未激活（true=未激活，false=已激活或不存在）</returns>
    public bool IsChainInactive(ChessChainType type, bool isPlayerSide)
    {
        if (type == null) return false;
        
        var inactiveChains = isPlayerSide ? _playerInactiveChains : _enemyInactiveChains;
        return inactiveChains.ContainsKey(type);
    }
    
    /// <summary>
    /// 获取指定羁绊类型的未激活计数
    /// </summary>
    /// <param name="type">羁绊类型</param>
    /// <param name="isPlayerSide">是否玩家方</param>
    /// <returns>未激活计数（如果已激活或不存在则返回0）</returns>
    public int GetInactiveChainCount(ChessChainType type, bool isPlayerSide)
    {
        if (type == null) return 0;
        
        var inactiveChains = isPlayerSide ? _playerInactiveChains : _enemyInactiveChains;
        
        if (inactiveChains.ContainsKey(type))
        {
            return inactiveChains[type];
        }
        
        return 0;
    }
    
    /// <summary>
    /// 获取指定羁绊类型的所有成员棋子
    /// </summary>
    /// <param name="type">羁绊类型</param>
    /// <param name="isPlayerSide">是否玩家方</param>
    /// <returns>成员棋子列表</returns>
    public List<ChessPiece> GetChainMembers(ChessChainType type, bool isPlayerSide)
    {
        List<ChessPiece> members = new List<ChessPiece>();
        List<ChessPiece> deployedChesses = GetDeployedChesses(isPlayerSide);
        
        foreach (var chess in deployedChesses)
        {
            if (chess == null || chess.Data == null || !chess.IsAlive) continue;
            
            if (chess.Data.type1 == type || chess.Data.type2 == type || chess.Data.type3 == type)
            {
                members.Add(chess);
            }
        }
        
        return members;
    }
    
    /// <summary>
    /// 检查棋子是否属于指定羁绊类型
    /// </summary>
    /// <param name="chess">棋子</param>
    /// <param name="type">羁绊类型</param>
    /// <returns>是否属于</returns>
    public bool IsChessMemberOfChain(ChessPiece chess, ChessChainType type)
    {
        if (chess == null || chess.Data == null || type == null)
        {
            return false;
        }
        
        return chess.Data.type1 == type || chess.Data.type2 == type || chess.Data.type3 == type;
    }
    
    #endregion
    
    #region 羁绊效果应用（待实现）
    
    /// <summary>
    /// 应用羁绊效果（开战前）
    /// </summary>
    /// <param name="isPlayerSide">是否玩家方</param>
    private void ApplyChainEffectsBeforeBattle(bool isPlayerSide)
    {
        var activeChains = GetActiveChains(isPlayerSide);
        
        foreach (var kvp in activeChains)
        {
            ChessChainType type = kvp.Key;
            int level = kvp.Value;
            
            // TODO: 调用具体的羁绊效果应用逻辑
            // ApplyChainEffect_Stat(type, level, isPlayerSide);
        }
    }
    
    /// <summary>
    /// 应用羁绊效果（战斗中）
    /// </summary>
    /// <param name="isPlayerSide">是否玩家方</param>
    private void ApplyChainEffectsInBattle(bool isPlayerSide)
    {
        var activeChains = GetActiveChains(isPlayerSide);
        
        foreach (var kvp in activeChains)
        {
            ChessChainType type = kvp.Key;
            int level = kvp.Value;
            
            // TODO: 调用具体的羁绊效果应用逻辑
            // ApplyChainEffect_Battle(type, level, isPlayerSide);
        }
    }
    
    /// <summary>
    /// 应用羁绊效果（攻击后）
    /// </summary>
    /// <param name="attacker">攻击者</param>
    public void ApplyChainEffectsAfterAttack(ChessPiece attacker)
    {
        if (attacker == null || attacker.Data == null) return;
        
        bool isPlayerSide = attacker.IsPlayerSide;
        
        // 检查攻击者的所有羁绊类型
        if (attacker.Data.type1 != null)
        {
            int level = GetActiveChainLevel(attacker.Data.type1, isPlayerSide);
            if (level > 0)
            {
                // TODO: 调用具体的羁绊效果应用逻辑
                // ApplyChainEffect_Attack(attacker.Data.type1, level, attacker);
            }
        }
        
        if (attacker.Data.type2 != null)
        {
            int level = GetActiveChainLevel(attacker.Data.type2, isPlayerSide);
            if (level > 0)
            {
                // TODO: 调用具体的羁绊效果应用逻辑
                // ApplyChainEffect_Attack(attacker.Data.type2, level, attacker);
            }
        }
        
        if (attacker.Data.type3 != null)
        {
            int level = GetActiveChainLevel(attacker.Data.type3, isPlayerSide);
            if (level > 0)
            {
                // TODO: 调用具体的羁绊效果应用逻辑
                // ApplyChainEffect_Attack(attacker.Data.type3, level, attacker);
            }
        }
    }
    
    #endregion
    
    #region 辅助方法
    
    /// <summary>
    /// 获取已部署的棋子列表
    /// </summary>
    private List<ChessPiece> GetDeployedChesses(bool isPlayerSide)
    {
        List<ChessPiece> chesses = new List<ChessPiece>();
        
        if (isPlayerSide)
        {
            // 获取玩家方已部署的棋子
            if (DeploymentManager.Instance != null)
            {
                chesses.AddRange(DeploymentManager.Instance.GetDeployedChesses());
            }
        }
        else
        {
            // 获取敌方棋子
            if (EnemyManager.Instance != null)
            {
                chesses.AddRange(EnemyManager.Instance.GetAllEnemyChesses());
            }
        }
        
        return chesses;
    }
    
    #endregion
}

/// <summary>
/// 羁绊事件数据
/// </summary>
public class ChainEventData
{
    public ChessChainType chainType;
    public int level;
    public bool isPlayerSide;
}

/// <summary>
/// 羁绊等级变化事件数据
/// </summary>
public class ChainLevelChangedData
{
    public ChessChainType chainType;
    public int previousLevel;
    public int newLevel;
    public bool isPlayerSide;
}
