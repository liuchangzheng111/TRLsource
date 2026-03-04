using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 敌人管理器 - 管理敌人部署和战斗逻辑
/// </summary>
public class EnemyManager : MonoBehaviour
{
    private static EnemyManager _instance;
    public static EnemyManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EnemyManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("EnemyManager");
                    _instance = go.AddComponent<EnemyManager>();
                }
            }
            return _instance;
        }
    }
    
    [Header("敌人配置")]
    [SerializeField] private int _championDamage = 2; // 每个存活的敌人对玩家造成的伤害
    
    // 敌人棋子地图数组
    private ChessPiece[,] _enemyGridArray;
    
    // 敌人棋子列表（用于快速访问）
    private List<ChessPiece> _enemyChesses = new List<ChessPiece>();
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }
    
    private void Start()
    {
        InitializeEnemyGrid();
        
        // 订阅事件
        EventSystem.Instance.Subscribe(GameEventType.PreparationPhaseStart, PreparationPhaseStart);
        EventSystem.Instance.Subscribe(GameEventType.ChessPieceDeath, OnChessPieceDeath);
    }
    
    private void OnDestroy()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.UIUpdate, PreparationPhaseStart);
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceDeath, OnChessPieceDeath);
        }
    }
    
    /// <summary>
    /// 棋子死亡事件回调
    /// </summary>
    private void OnChessPieceDeath(object data)
    {
        if (data is ChessPiece chess)
        {
            // 检查是否是敌人棋子
            if (!chess.IsPlayerSide)
            {
                OnEnemyDeath(chess);
            }
        }
    }
    
    /// <summary>
    /// 准备阶段开始事件回调
    /// </summary>
    private void PreparationPhaseStart(object data)
    {
        // 添加初始随机敌人
        AddRandomEnemy();
        // 重置敌人
        ResetEnemies();
    }
    
    /// <summary>
    /// 初始化敌人网格数组
    /// </summary>
    private void InitializeEnemyGrid()
    {
        if (MapManager.Instance == null) return;
        
        int width = MapManager.Instance.HexMapSizeX;
        int height = MapManager.Instance.HexMapSizeZ / 2; // 敌人使用上半部分
        
        _enemyGridArray = new ChessPiece[width, height];
    }
    
    /// <summary>
    /// 阶段完成时调用
    /// </summary>
    public void OnGameStageComplete(GameState stage)
    {
        if (stage == GameState.Preparation)
        {
            // 准备阶段结束，开始战斗
            StartCombat();
        }
        else if (stage == GameState.Battle)
        {
            // 战斗阶段结束，计算伤害并重置
            CalculatePlayerDamage();
        }
    }
    
    /// <summary>
    /// 开始战斗（调用所有敌人棋子的OnCombatStart）
    /// </summary>
    private void StartCombat()
    {
        if (_enemyGridArray == null) return;
        
        int width = _enemyGridArray.GetLength(0);
        int height = _enemyGridArray.GetLength(1);
        
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (_enemyGridArray[x, z] != null)
                {
                    ChessPiece chess = _enemyGridArray[x, z];
                    OnCombatStart(chess);
                }
            }
        }
    }
    
    /// <summary>
    /// 棋子战斗开始
    /// </summary>
    private void OnCombatStart(ChessPiece chess)
    {
        if (chess == null) return;
        
        // 确保棋子在正确位置
        if (MapManager.Instance != null)
        {
            Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(chess.GridPosition);
            chess.transform.position = worldPos;
        }
        
        // 启用NavMeshAgent（如果存在）
        if (chess.NavMeshAgent != null)
        {
            chess.NavMeshAgent.enabled = true;
        }
        
        // 启用战斗AI（如果存在）
        if (chess.CombatAI != null)
        {
            chess.CombatAI.EnterCombat();
        }
        
        // TODO: 获取邻格友军
        // TODO: 应用装备效果
        
        // 发布战斗开始事件
        EventSystem.Instance.Publish(GameEventType.ChessPieceCombatStart, chess);
    }
    
    /// <summary>
    /// 添加随机敌人
    /// </summary>
    public void AddRandomEnemy()
    {
        if (MapManager.Instance == null || EconomyManager.Instance == null) return;
        
        // 获取空位
        Vector2Int? emptySlot = GetEmptySlot();
        if (emptySlot == null) return;
        
        // 从棋子池获取随机棋子数据（使用当前商店等级）
        ChessData randomChessData = null;
        if (EconomyManager.Instance != null)
        {
            var chessPool = EconomyManager.Instance.GetChessPool();
            if (chessPool != null && EconomyManager.Instance.ShopSystem != null)
            {
                // 使用当前商店等级获取随机棋子
                int shopLevel = EconomyManager.Instance.ShopSystem.ShopLevel;
                randomChessData = chessPool.GetRandomChess(shopLevel);
            }
            else
            {
                // 如果ChessPool不可用，尝试从CurrentShop获取
                var shop = EconomyManager.Instance.ShopSystem;
                if (shop != null && shop.CurrentShop != null && shop.CurrentShop.Count > 0)
                {
                    randomChessData = shop.CurrentShop[Random.Range(0, shop.CurrentShop.Count)];
                }
            }
        }
        
        if (randomChessData == null)
        {
            Debug.LogWarning("Failed to get random chess data! EnemyManager needs EconomyManager and ChessPool.");
            return;
        }
        
        // 创建敌人棋子
        ChessPiece enemyChess = CreateEnemyChess(randomChessData, emptySlot.Value);
        if (enemyChess == null) return;
        
        // 检查并处理自动升级（3个1级合成2级，2个2级合成3级）
        // CheckAndUpgradeEnemies(randomChessData);
    }
    
    /// <summary>
    /// 获取空位
    /// </summary>
    private Vector2Int? GetEmptySlot()
    {
        if (_enemyGridArray == null) return null;
        
        int width = _enemyGridArray.GetLength(0);
        int height = _enemyGridArray.GetLength(1);
        
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (_enemyGridArray[x, z] == null)
                {
                    return new Vector2Int(x, z);
                }
            }
        }
        
        return null;
    }
    
    /// <summary>
    /// 创建敌人棋子
    /// </summary>
    private ChessPiece CreateEnemyChess(ChessData chessData, Vector2Int gridPos)
    {
        if (chessData.prefab == null)
        {
            Debug.LogError($"ChessData {chessData.chessName} has no prefab!");
            return null;
        }
        
        // 实例化棋子
        GameObject chessGO = Instantiate(chessData.prefab);
        
        // 初始化棋子组件
        ChessPiece chess = ChessPieceHelper.InitializeChessPiece(chessGO, chessData, false);
        if (chess == null)
        {
            Debug.LogError("Failed to initialize enemy chess!");
            Destroy(chessGO);
            return null;
        }
        
        // 设置为敌人
        chess.IsPlayerSide = false;
        
        // 计算敌人侧的实际网格位置（z需要加上Map.hexMapSizeZ / 2）
        Vector2Int enemyGridPos = new Vector2Int(gridPos.x, gridPos.y + MapManager.Instance.HexMapSizeZ / 2);
        chess.GridPosition = enemyGridPos;
        
        // 设置世界位置
        if (MapManager.Instance != null)
        {
            Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(enemyGridPos);
            chess.transform.position = worldPos;
        }
        
        // 设置旋转（敌人面向玩家）
        chess.transform.rotation = Quaternion.Euler(0, 20, 0);
        
        // 添加到数组
        _enemyGridArray[gridPos.x, gridPos.y] = chess;
        _enemyChesses.Add(chess);
        
        // 添加到战斗场地
        if (BattleManager.Instance != null)
        {
            var battleField = BattleManager.Instance.GetBattleField();
            if (battleField != null)
            {
                battleField.PlaceChess(chess, enemyGridPos);
            }
        }
        
        return chess;
    }
    
    ///// <summary>
    ///// 检查并处理自动升级
    ///// </summary>
    //private void CheckAndUpgradeEnemies(ChessData chessData)
    //{
    //    if (_enemyGridArray == null) return;
        
    //    // 收集相同棋子的列表
    //    List<ChessPiece> level1Chesses = new List<ChessPiece>();
    //    List<ChessPiece> level2Chesses = new List<ChessPiece>();
        
    //    int width = _enemyGridArray.GetLength(0);
    //    int height = _enemyGridArray.GetLength(1);
        
    //    for (int x = 0; x < width; x++)
    //    {
    //        for (int z = 0; z < height; z++)
    //        {
    //            ChessPiece chess = _enemyGridArray[x, z];
    //            if (chess != null && chess.Data == chessData)
    //            {
    //                if (chess.StarLevel == 1)
    //                {
    //                    level1Chesses.Add(chess);
    //                }
    //                else if (chess.StarLevel == 2)
    //                {
    //                    level2Chesses.Add(chess);
    //                }
    //            }
    //        }
    //    }
        
    //    // 3个1级合成2级
    //    if (level1Chesses.Count >= 3)
    //    {
    //        ChessPiece target = level1Chesses[2];
    //        UpgradeChess(target);
            
    //        // 销毁其他两个
    //        DestroyEnemyChess(level1Chesses[0]);
    //        DestroyEnemyChess(level1Chesses[1]);
            
    //        // 如果还有2个2级，合成3级
    //        if (level2Chesses.Count >= 2)
    //        {
    //            UpgradeChess(target);
    //            DestroyEnemyChess(level2Chesses[0]);
    //            DestroyEnemyChess(level2Chesses[1]);
    //        }
    //    }
    //}
    
    ///// <summary>
    ///// 升级棋子
    ///// </summary>
    //private void UpgradeChess(ChessPiece chess)
    //{
    //    if (chess == null) return;
        
    //    // TODO: 实现升级逻辑（增加星级、属性等）
    //    // 暂时只增加星级
    //    // chess.StarLevel++;
        
    //    Debug.Log($"Enemy chess upgraded: {chess.Data.chessName}");
    //}
    
    ///// <summary>
    ///// 销毁敌人棋子
    ///// </summary>
    //private void DestroyEnemyChess(ChessPiece chess)
    //{
    //    if (chess == null) return;
        
    //    Vector2Int gridPos = GetGridPosition(chess);
    //    if (gridPos.x >= 0 && gridPos.y >= 0)
    //    {
    //        int localZ = gridPos.y - MapManager.Instance.HexMapSizeZ / 2;
    //        if (localZ >= 0 && localZ < _enemyGridArray.GetLength(1))
    //        {
    //            _enemyGridArray[gridPos.x, localZ] = null;
    //        }
    //    }
        
    //    _enemyChesses.Remove(chess);
        
    //    if (BattleManager.Instance != null)
    //    {
    //        var battleField = BattleManager.Instance.GetBattleField();
    //        if (battleField != null)
    //        {
    //            battleField.RemoveChess(chess.GridPosition);
    //        }
    //    }
        
    //    Destroy(chess.gameObject);
    //}
    
    /// <summary>
    /// 获取棋子在网格中的位置
    /// </summary>
    private Vector2Int GetGridPosition(ChessPiece chess)
    {
        if (_enemyGridArray == null) return new Vector2Int(-1, -1);
        
        int width = _enemyGridArray.GetLength(0);
        int height = _enemyGridArray.GetLength(1);
        
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (_enemyGridArray[x, z] == chess)
                {
                    return new Vector2Int(x, z + MapManager.Instance.HexMapSizeZ / 2);
                }
            }
        }
        
        return new Vector2Int(-1, -1);
    }
    
    /// <summary>
    /// 重置所有敌人
    /// </summary>
    public void ResetEnemies()
    {
        if (_enemyGridArray == null) return;
        
        int width = _enemyGridArray.GetLength(0);
        int height = _enemyGridArray.GetLength(1);
        
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                if (_enemyGridArray[x, z] != null)
                {
                    ChessPiece chess = _enemyGridArray[x, z];
                    chess.ResetChess(chess);
                }
            }
        }
    }
    
    /// <summary>
    /// 计算玩家受到的伤害
    /// </summary>
    private void CalculatePlayerDamage()
    {
        if (_enemyGridArray == null) return;
        
        int damage = 0;
        int width = _enemyGridArray.GetLength(0);
        int height = _enemyGridArray.GetLength(1);
        
        // 计算存活的敌人数量
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                ChessPiece chess = _enemyGridArray[x, z];
                if (chess != null && chess.gameObject.activeSelf && chess.IsAlive)
                {
                    damage += _championDamage;
                }
            }
        }
        
        // 对玩家造成伤害
        if (damage > 0 && EconomyManager.Instance != null)
        {
            EconomyManager.Instance.TakeDamage(damage);
        }
    }
    
    /// <summary>
    /// 检查所有敌人是否都已死亡
    /// </summary>
    public bool IsAllEnemiesDead()
    {
        if (_enemyGridArray == null) return true;
        
        int width = _enemyGridArray.GetLength(0);
        int height = _enemyGridArray.GetLength(1);
        
        int enemyCount = 0;
        int deadCount = 0;
        
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < height; z++)
            {
                ChessPiece chess = _enemyGridArray[x, z];
                if (chess != null)
                {
                    enemyCount++;
                    // 检查是否死亡：GameObject未激活或IsAlive为false
                    if (!chess.gameObject.activeSelf || !chess.IsAlive)
                    {
                        deadCount++;
                    }
                }
            }
        }
        
        return enemyCount > 0 && deadCount == enemyCount;
    }
    
    /// <summary>
    /// 敌人死亡时调用
    /// </summary>
    public void OnEnemyDeath(ChessPiece chess)
    {
        if (IsAllEnemiesDead())
        {
            // 所有敌人死亡，结束战斗
            if (BattleManager.Instance != null)
            {
                BattleManager.Instance.EndBattle(true); // 玩家胜利
            }
        }
    }
    
    /// <summary>
    /// 获取所有敌人棋子
    /// </summary>
    public List<ChessPiece> GetAllEnemyChesses()
    {
        return new List<ChessPiece>(_enemyChesses);
    }
    
    /// <summary>
    /// 获取指定位置的敌人棋子
    /// </summary>
    public ChessPiece GetEnemyAt(Vector2Int gridPos)
    {
        if (_enemyGridArray == null) return null;
        
        int localZ = gridPos.y - MapManager.Instance.HexMapSizeZ / 2;
        if (localZ < 0 || localZ >= _enemyGridArray.GetLength(1)) return null;
        if (gridPos.x < 0 || gridPos.x >= _enemyGridArray.GetLength(0)) return null;
        
        return _enemyGridArray[gridPos.x, localZ];
    }
}

