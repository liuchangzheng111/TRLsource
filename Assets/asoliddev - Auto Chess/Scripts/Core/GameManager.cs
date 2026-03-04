using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// 游戏状态枚举
/// </summary>
public enum GameState
{
    MainMenu,
    Preparation,    // 准备阶段
    Battle,         // 战斗阶段
    Result,         // 结算阶段
    GameOver
}

/// <summary>
/// 游戏管理器 - 管理游戏整体流程和状态
/// </summary>
public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameManager>();
                if (_instance == null)
                {
                GameObject go = new GameObject("GameManager");
                _instance = go.AddComponent<GameManager>();
                }         
            }
            return _instance;
        }
    }
    
    [Header("游戏配置")]
    [SerializeField] private float preparationTime = 15f;  // 准备阶段时间
    [SerializeField] private float battleTime = 45f;       // 战斗阶段最大时间
    [SerializeField] private float resultTime = 4f;        // 结算阶段时间
    
    private GameState _currentState = GameState.MainMenu;
    private int _currentRound = 0;
    private float _phaseTimer = 0f;
    
    // 系统引用
    private BattleManager _battleManager;
    private EconomyManager _economyManager;
    //private UIManager _uiManager;
    
    public GameState CurrentState => _currentState;
    public int CurrentRound => _currentRound;
    public float PhaseTimer => _phaseTimer;

    public float MaxBattleTime => battleTime;


    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeSystems();
    }
    
    private void Start()
    {
        // 初始化事件订阅
        EventSystem.Instance.Subscribe(GameEventType.BattleEnd, OnBattleEnd);
        EventSystem.Instance.Subscribe(GameEventType.GameOver, OnGameOver);
        
        // 自动开始游戏（进入准备阶段）
        StartGame();
    }
    
    private void Update()
    {
        UpdateGameState();
        
        // 发布阶段计时器更新事件
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Publish(GameEventType.UIUpdate, "TimerUpdate");
        }
    }
    
    /// <summary>
    /// 初始化各个系统
    /// </summary>
    private void InitializeSystems()
    {
        // 确保EventSystem已创建
        var eventSystem = EventSystem.Instance;
        
        // 初始化其他系统（延迟初始化，避免循环依赖）
        // _battleManager = BattleManager.Instance;
        // _economyManager = EconomyManager.Instance;
        // _uiManager = UIManager.Instance;
    }
    
    /// <summary>
    /// 更新游戏状态
    /// </summary>
    private void UpdateGameState()
    {
        // 游戏结束时停止更新
        if (_currentState == GameState.GameOver)
        {
            return;
        }
        
        switch (_currentState)
        {
            case GameState.Preparation:
                _phaseTimer -= Time.deltaTime;
                if (_phaseTimer <= 0)
                {
                    StartBattlePhase();
                }
                break;
                
            case GameState.Battle:
                // 战斗阶段由BattleManager控制，计时器由BattleManager管理
                break;
                
            case GameState.Result:
                _phaseTimer -= Time.deltaTime;
                if (_phaseTimer <= 0)
                {
                    StartPreparationPhase(false);
                }
                break;
        }
    }
    
    /// <summary>
    /// 获取当前阶段剩余时间（秒）
    /// </summary>
    public int GetRemainingTime()
    {
        if (_currentState == GameState.Preparation || _currentState == GameState.Result)
        {
            return Mathf.Max(0, Mathf.CeilToInt(_phaseTimer));
        }
        return 0;
    }
    
    /// <summary>
    /// 获取当前阶段已过时间（秒）- 用于战斗阶段
    /// </summary>
    public int GetElapsedTime()
    {
        if (_currentState == GameState.Battle)
        {
            // 战斗阶段时间由BattleManager管理
            return 0;
        }
        return 0;
    }
    
    /// <summary>
    /// 开始游戏（包括重新开始）
    /// </summary>
    public void StartGame()
    {

        // TEST
        if (EquipmentTestGenerator.Instance._generateOnStart)
        {
            EquipmentTestGenerator.Instance.GenerateTestEquipments();
        }

        // 如果是从GameOver状态重新开始，需要重置状态
        if (_currentState == GameState.GameOver)
        {
            // 重置生命值系统
            if (EconomyManager.Instance != null && EconomyManager.Instance.HealthSystem != null)
            {
                EconomyManager.Instance.HealthSystem.FullRestore();
            }
            
            // 重置其他系统（连胜/连败会在新游戏开始时自动重置）
            
            // 清理战场
            if (DeploymentManager.Instance != null)
            {
                DeploymentManager.Instance.ClearDeployedChesses();
            }
            
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.ClearInventory();
            }
            
            if (EnemyManager.Instance != null)
            {
                EnemyManager.Instance.ResetEnemies();
            }
        }
        
        _currentRound = 0;
        StartPreparationPhase(true); // 使用StartPreparationPhase来统一处理
    }
    
    /// <summary>
    /// 开始准备阶段
    /// </summary>
    public void StartPreparationPhase(bool isStart)
    {
        // 重置已部署的玩家棋子
        if (DeploymentManager.Instance != null)
        {
            DeploymentManager.Instance.ResetDeployedChesses();
        }
        
        _currentRound++;
        _phaseTimer = preparationTime;
        ChangeState(GameState.Preparation);
        
        if (EventSystem.Instance != null)
        {
        EventSystem.Instance.Publish(GameEventType.PreparationPhaseStart, _currentRound);
        EventSystem.Instance.Publish(GameEventType.RoundStart, _currentRound);
        }

        // 商店自动刷新和两点经验
        if (EconomyManager.Instance != null && isStart == false)
        {
            EconomyManager.Instance.RefreshShop();
            EconomyManager.Instance.AcquireExperience(EconomyManager.Instance.Config.roundExperience);
        }
    }

    /// <summary>
    /// 开始战斗阶段
    /// </summary>
    public void StartBattlePhase()
    {
        ChangeState(GameState.Battle);
        
        // 通知EnemyManager准备阶段结束，开始战斗
        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.OnGameStageComplete(GameState.Preparation);
        }
        
        // 通知玩家棋子开始战斗
        StartPlayerCombat();
        
        if (EventSystem.Instance != null)
        {
        EventSystem.Instance.Publish(GameEventType.BattleStart, null);
        }
        
        // 通知BattleManager开始战斗
        if (BattleManager.Instance != null)
        {
            List<ChessPiece> playerChesses = GetPlayerChesses();
            List<ChessPiece> enemyChesses = EnemyManager.Instance != null 
                ? EnemyManager.Instance.GetAllEnemyChesses() 
                : new List<ChessPiece>();
            
            BattleManager.Instance.StartBattle(playerChesses, enemyChesses);
        }
    }
    
    /// <summary>
    /// 开始玩家棋子战斗（调用所有玩家棋子的OnCombatStart）
    /// </summary>
    private void StartPlayerCombat()
    {
        // 获取所有已部署的玩家棋子
        List<ChessPiece> playerChesses = GetPlayerChesses();
        
        foreach (var chess in playerChesses)
        {
            if (chess != null)
            {
                OnCombatStart(chess);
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
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Publish(GameEventType.ChessPieceCombatStart, chess);
        }
    }
    
    /// <summary>
    /// 获取所有玩家棋子
    /// </summary>
    private List<ChessPiece> GetPlayerChesses()
    {
        List<ChessPiece> playerChesses = new List<ChessPiece>();
        
        // 从DeploymentManager获取已部署的棋子
        if (DeploymentManager.Instance != null)
        {
            playerChesses.AddRange(DeploymentManager.Instance.GetDeployedChesses());
        }
        
        return playerChesses;
    }
    
    /// <summary>
    /// 开始结算阶段
    /// </summary>
    public void StartResultPhase()
    {
        _phaseTimer = resultTime;
        ChangeState(GameState.Result);
        if (EventSystem.Instance != null)
        {
        EventSystem.Instance.Publish(GameEventType.RoundEnd, _currentRound);
        }
    }
    
    /// <summary>
    /// 游戏结束
    /// </summary>
    public void GameOver()
    {
        if (_currentState == GameState.GameOver) return; // 防止重复调用
        
        ChangeState(GameState.GameOver);
        if (EventSystem.Instance != null)
        {
        EventSystem.Instance.Publish(GameEventType.RoundEnd, _currentRound);
        }
        
        Debug.Log("游戏结束！玩家生命值归零。");
    }
    
    /// <summary>
    /// 游戏结束事件回调
    /// </summary>
    private void OnGameOver(object data)
    {
        GameOver();
    }
    
    /// <summary>
    /// 改变游戏状态
    /// </summary>
    private void ChangeState(GameState newState)
    {
        if (_currentState == newState) return;
        
        Debug.Log($"Game State Changed: {_currentState} -> {newState}");
        _currentState = newState;
    }
    
    /// <summary>
    /// 战斗结束回调
    /// </summary>
    private void OnBattleEnd(object data)
    {
        bool playerWin = (bool)data;
        
        // 通知EnemyManager战斗阶段结束
        if (EnemyManager.Instance != null)
        {
            EnemyManager.Instance.OnGameStageComplete(GameState.Battle);
        }
        
        StartResultPhase();
    }
    
    private void OnDestroy()
    {
        if (_instance == this)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.BattleEnd, OnBattleEnd);
            EventSystem.Instance.Unsubscribe(GameEventType.GameOver, OnGameOver);
        }
    }
}

