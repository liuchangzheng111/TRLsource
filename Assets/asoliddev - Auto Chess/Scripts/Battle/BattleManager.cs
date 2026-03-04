using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 战斗管理器 - 管理战斗流程和战斗场地
/// </summary>
public class BattleManager : MonoBehaviour
{
    private static BattleManager _instance;
    public static BattleManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<BattleManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("BattleManager");
                    _instance = go.AddComponent<BattleManager>();
                }
            }
            return _instance;
        }
    }
    
    //战斗场地
    private BattleField _battleField;                                     
    //玩家棋子
    private List<ChessPiece> _playerChesses = new List<ChessPiece>();
    //敌人棋子
    private List<ChessPiece> _enemyChesses = new List<ChessPiece>();
    //战斗是否激活
    private bool _isBattleActive = false;
    
    //战斗计时器
    private float _battleTimer = 0f;
    
    /// <summary>
    /// 获取战斗场地（供外部访问）
    /// </summary>
    public BattleField GetBattleField()
    {
        return _battleField;
    }
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        // 等待MapManager初始化后再创建BattleField
        if (MapManager.Instance != null)
        {
            InitializeBattleField();
        }
    }
    
    private void Start()
    {
        // 确保MapManager已初始化
        if (_battleField == null && MapManager.Instance != null)
        {
            InitializeBattleField();
        }
        
        // 订阅事件
        EventSystem.Instance.Subscribe(GameEventType.ChessPieceDeath, OnChessPieceDeath);
    }

    /// <summary>
    /// 更新战斗与时刻判断
    /// </summary>
    private void Update()
    {
        if (!_isBattleActive) return;
        
        // 更新战斗计时器
        _battleTimer += Time.deltaTime;
        
        // 检查是否超过最大战斗时间
        if (GameManager.Instance.MaxBattleTime > 0 && _battleTimer >= GameManager.Instance.MaxBattleTime)
        {
            // 超时：根据存活棋子数量判断胜负
            bool playerAlive = _playerChesses.Exists(c => c != null && c.gameObject.activeSelf && c.IsAlive);
            bool enemyAlive = _enemyChesses.Exists(c => c != null && c.gameObject.activeSelf && c.IsAlive);
            
            if (playerAlive && !enemyAlive)
            {
                EndBattle(true); // 玩家胜利
            }
            else if (!playerAlive && enemyAlive)
            {
                EndBattle(false); // 玩家失败
            }
            else
            {
                // 双方都存活或都死亡，根据剩余棋子数量判断
                int playerAliveCount = _playerChesses.Count(c => c != null && c.gameObject.activeSelf && c.IsAlive);
                int enemyAliveCount = _enemyChesses.Count(c => c != null && c.gameObject.activeSelf && c.IsAlive);
                EndBattle(playerAliveCount >= enemyAliveCount);
            }
            return;
        }
        
        // 检查战斗是否结束
        CheckAndEndBattle();
    }

    private void OnDestroy()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceDeath, OnChessPieceDeath);
        }
    }
    
    /// <summary>
    /// 棋子死亡事件回调
    /// </summary>
    private void OnChessPieceDeath(object data)
    {
        if (!_isBattleActive) return; // 如果战斗未激活，不处理
        
        if (data is ChessPiece chess)
        {
            // 从列表中移除死亡的棋子
            _playerChesses.Remove(chess);
            _enemyChesses.Remove(chess);
            
            // 检查战斗是否结束
            CheckAndEndBattle();
        }
    }
    
    /// <summary>
    /// 初始化战斗场地
    /// </summary>
    private void InitializeBattleField()
    {
        if (MapManager.Instance != null)
        {
            _battleField = new BattleField(
                MapManager.Instance.HexMapSizeX,
                MapManager.Instance.HexMapSizeZ
            );
        }
        else
        {
            // 如果MapManager不存在，使用默认值
            _battleField = new BattleField(7, 8);
        }
    }
    
    /// <summary>
    /// 开始战斗
    /// </summary>
    public void StartBattle(List<ChessPiece> playerChesses, List<ChessPiece> enemyChesses)
    {
        _playerChesses = playerChesses ?? new List<ChessPiece>();
        _enemyChesses = enemyChesses ?? new List<ChessPiece>();
        _isBattleActive = true;
        
        // 重置战斗计时器
        _battleTimer = 0f;
        
        // 从 GameManager 获取最大战斗时间配置（如果可用）
        // 注意：如果 GameManager 没有提供公共属性，将使用默认值 60 秒
        
        // 检查是否空城（没有棋子）
        if (_playerChesses.Count == 0)
        {
            // 玩家没有棋子，直接失败
            EndBattle(false);
            return;
        }
        
        if (_enemyChesses.Count == 0)
        {
            // 敌人没有棋子，直接胜利
            EndBattle(true);
            return;
        }
        
        EventSystem.Instance.Publish(GameEventType.BattleStart, null);
    }
    
    /// <summary>
    /// 结束战斗（供外部调用）
    /// </summary>
    public void EndBattle(bool playerWin)
    {
        if (!_isBattleActive) return;
        
        _isBattleActive = false;
        
        // 让所有棋子退出战斗状态
        foreach (var chess in _playerChesses)
        {
            if (chess != null && chess.CombatAI != null)
            {
                chess.CombatAI.ExitCombat();
            }
        }
        
        foreach (var chess in _enemyChesses)
        {
            if (chess != null && chess.CombatAI != null)
            {
                chess.CombatAI.ExitCombat();
            }
        }
        
        EventSystem.Instance.Publish(GameEventType.BattleEnd, playerWin);
    }

    /// <summary>
    /// 布置棋子到战场的随机位置上
    /// </summary>
    private void DeployChesses(List<ChessPiece> chesses, bool isPlayerSide)
    {
        if (MapManager.Instance == null)
        {
            Debug.LogError("MapManager is not initialized!");
            return;
        }
        
        // 获取可用位置
        List<Vector2Int> availablePositions = isPlayerSide
            ? MapManager.Instance.GetPlayerSideBattleFieldPositions()
            : MapManager.Instance.GetEnemySideBattleFieldPositions();
        
        // 随机打乱位置（可选：可以改为更智能的布置策略）
        for (int i = availablePositions.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            Vector2Int temp = availablePositions[i];
            availablePositions[i] = availablePositions[j];
            availablePositions[j] = temp;
        }
        
        // 布置棋子
        for (int i = 0; i < chesses.Count && i < availablePositions.Count; i++)
        {
            var chess = chesses[i];
            if (chess == null) continue;
            
            chess.IsPlayerSide = isPlayerSide;
            Vector2Int gridPos = availablePositions[i];
            
            // 放置到战斗场地
            if (_battleField.PlaceChess(chess, gridPos))
            {
                // 设置世界位置
                Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(gridPos);
                chess.transform.position = worldPos;
            }
        }
    }

    /// <summary>
    /// 检查战斗是否结束
    /// </summary>
    private bool CheckBattleEnd()
    {
        // 过滤掉null和已死亡的棋子
        bool playerAlive = _playerChesses.Exists(c => c != null && c.gameObject.activeSelf && c.IsAlive);
        bool enemyAlive = _enemyChesses.Exists(c => c != null && c.gameObject.activeSelf && c.IsAlive);
        
        return !playerAlive || !enemyAlive;
    }
    
    /// <summary>
    /// 检查战斗是否结束（内部调用）
    /// </summary>
    private void CheckAndEndBattle()
    {
        if (!_isBattleActive) return; // 如果战斗已经结束，不再检查
        
        if (CheckBattleEnd())
        {
            // 检查玩家是否胜利（所有敌人死亡或不存在）
            bool playerWin = _enemyChesses.TrueForAll(c => c == null || !c.gameObject.activeSelf || !c.IsAlive);
            EndBattle(playerWin);
        }
    }

    /// <summary>
    /// 获取战场上的所有棋子
    /// </summary>
    public List<ChessPiece> GetAllChesses()
    {
        List<ChessPiece> chesses = new List<ChessPiece>();
        chesses.AddRange(_playerChesses);
        chesses.AddRange(_enemyChesses);
        return chesses;
    }

    /// <summary>
    /// 重置战场上的所有棋子
    /// </summary>
    public void ResetAllChesses()
    {
        foreach (var chess in GetAllChesses())
        {
            if (chess != null)
            {
                chess.ResetChess(chess);
            }
        }
    }
    
    /// <summary>
    /// 重置战场上的我方棋子
    /// </summary>
    public void ResetPlayerChesses()
    {
        foreach (var chess in GetPlayerChesses())
        {
            if (chess != null)
            {
                chess.ResetChess(chess);
            }
        }
    }

    /// <summary>
    /// 获取战场上的我方棋子
    /// </summary>
    public List<ChessPiece> GetPlayerChesses()
    {
        return _playerChesses;
    }

    /// <summary>
    /// 获取战场上的敌方棋子
    /// </summary>
    public List<ChessPiece> GetEnemyChesses()
    {
        return _enemyChesses;
    }

    /// <summary>
    /// 判断特定棋子是否在战场上
    /// </summary>
    public bool IsChessOnBattleField(ChessPiece chess)
    {
        if (chess == null) return false;
        if (chess.IsPlayerSide)
        {
            return _playerChesses.Contains(chess);
        }
        else
        {
            return _enemyChesses.Contains(chess);
        }
    }
    
    /// <summary>
    /// 获取战斗已过时间（秒）
    /// </summary>
    /// <returns>战斗已过时间</returns>
    public float GetBattleElapsedTime()
    {
        return _battleTimer;
    }
    
    /// <summary>
    /// 获取战斗已过时间（整数秒）
    /// </summary>
    /// <returns>战斗已过时间（整数）</returns>
    public int GetBattleElapsedTimeInt()
    {
        return Mathf.FloorToInt(_battleTimer);
    }
    
    /// <summary>
    /// 获取最大战斗时间
    /// </summary>
    /// <returns>最大战斗时间（秒）</returns>
    public float GetMaxBattleTime()
    {
        return GameManager.Instance.MaxBattleTime;
    }
}

/// <summary>
/// 战斗场地 - 管理7x8棋盘
/// </summary>
public class BattleField
{
    private int _width;
    private int _height;
    private ChessPiece[,] _grid;
    
    public BattleField(int width, int height)
    {
        _width = width;
        _height = height;
        _grid = new ChessPiece[width, height];
    }
    
    /// <summary>
    /// 检查位置是否有效
    /// </summary>
    public bool IsValidPosition(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < _width && pos.y >= 0 && pos.y < _height;
    }
    
    /// <summary>
    /// 获取位置上的棋子
    /// </summary>
    public ChessPiece GetChessAt(Vector2Int pos)
    {
        if (!IsValidPosition(pos)) return null;
        return _grid[pos.x, pos.y];
    }
    
    /// <summary>
    /// 放置棋子
    /// </summary>
    public bool PlaceChess(ChessPiece chess, Vector2Int pos)
    {
        if (!IsValidPosition(pos)) return false;
        if (_grid[pos.x, pos.y] != null) return false;
        
        _grid[pos.x, pos.y] = chess;
        chess.GridPosition = pos;
        return true;
    }
    
    /// <summary>
    /// 移除棋子
    /// </summary>
    public void RemoveChess(Vector2Int pos)
    {
        if (IsValidPosition(pos))
        {
            _grid[pos.x, pos.y] = null;
        }
    }
}

