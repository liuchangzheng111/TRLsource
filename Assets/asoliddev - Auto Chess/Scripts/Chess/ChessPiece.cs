using UnityEngine;
using UnityEngine.AI;
using System.Collections;

/// <summary>
/// 棋子主类 - 管理棋子的所有组件和行为
/// </summary>
[RequireComponent(typeof(HealthComponent))]
public class ChessPiece : MonoBehaviour
{
    [Header("棋子数据")]
    [SerializeField] private ChessData _chessData;

    [Header("组件")]
    private HealthComponent _healthComponent;
    private AttackComponent _attackComponent;
    private NavMeshAgent _navMeshAgent;
    private EquipmentComponent _equipmentComponent;

    [Header("运行时属性")]
    private ChessStats _stats;
    private StatsModifierManager _statsModifierManager;
    // private SkillSystem _skillSystem;
    
    // 属性
    public ChessData Data => _chessData;
    public ChessStats Stats => _stats;
    public StatsModifierManager StatsModifierManager => _statsModifierManager;
    public HealthComponent HealthComponent => _healthComponent;
    public AttackComponent AttackComponent => _attackComponent;
    public NavMeshAgent NavMeshAgent => _navMeshAgent;
    public EquipmentComponent EquipmentComponent => _equipmentComponent;
    public int StarLevel { get; private set; } = 1;
    public bool IsAlive => _healthComponent.HealthSystem != null && !_healthComponent.HealthSystem.IsDead();
    
    // 位置信息
    public Vector2Int GridPosition { get; set; }
    public bool IsPlayerSide { get; set; } = true;
    
    // 战斗AI组件
    private CombatAI _combatAI;
    public CombatAI CombatAI => _combatAI;
    
    // 血条组件
    private ChessHealthBar _healthBar;
    public ChessHealthBar HealthBar => _healthBar;

    private void Awake()
    {
        // 初始化数据由ChessPieceHelper的InitializeChessPiece函数完成
        InitializeComponents();
    }
    
    private void Start()
    {
        InitializeChessPiece();
        _healthComponent.HealthSystem.OnDeath += OnDeath;
    }
    
    private void Update()
    {
        // 更新属性修改器的持续时间
        if (_statsModifierManager != null)
        {
            _statsModifierManager.UpdateModifiers(Time.deltaTime);
        }
    }

    /// <summary>
    /// 挂载组件
    /// </summary>
    private void InitializeComponents()
    {
        // 添加生命值组件
        _healthComponent = gameObject.GetComponent<HealthComponent>();
        
        // 添加攻击组件
        _attackComponent = gameObject.AddComponent<AttackComponent>();
        
        // 添加战斗AI组件
        _combatAI = gameObject.AddComponent<CombatAI>();
        
        // 添加装备组件
        _equipmentComponent = gameObject.AddComponent<EquipmentComponent>();
        
        // 添加拖拽目标组件（用于装备拖拽）
        if (GetComponent<ChessDropTarget>() == null)
        {
            gameObject.AddComponent<ChessDropTarget>();
        }
        
        //TODO：添加技能系统组件
    }
    
    /// <summary>
    /// 初始化棋子及其组件
    /// </summary>
    private void InitializeChessPiece()
    {
        // 创建运行时属性
        _stats = new ChessStats(_chessData);
        
        // 创建属性修改器管理器
        _statsModifierManager = new StatsModifierManager(this, _stats);
        
        // 初始化NavMeshAgent
        if (_navMeshAgent == null)
        {
            _navMeshAgent = GetComponent<NavMeshAgent>();
            if (_navMeshAgent != null)
            {
                // 配置NavMeshAgent属性
                _navMeshAgent.speed = _stats.MoveSpeed;
                _navMeshAgent.stoppingDistance = _stats.AttackRange * 0.8f;
                _navMeshAgent.enabled = false; // 默认禁用，战斗时启用
            }
        }
        
        // 初始化AttackComponent
        if (_attackComponent != null)
        {
            _attackComponent.Initialize(_stats);
        }
        else
        {
            Debug.LogWarning($"ChessPiece {gameObject.name}: AttackComponent is null!");
        }
        
        // 创建血条
        CreateHealthBar();
        
        // 发布生成事件
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Publish(GameEventType.ChessPieceSpawn, this);
        }
    }
    
    /// <summary>
    /// 创建血条UI
    /// </summary>
    private void CreateHealthBar()
    {
        if (WorldCanvasManager.Instance != null)
        {
            _healthBar = WorldCanvasManager.Instance.CreateHealthBar(this);
        }
        else
        {
            Debug.LogWarning($"ChessPiece {gameObject.name}: WorldCanvasManager not found, cannot create health bar.");
        }
    }
    
    /// <summary>
    /// 设置棋子数据
    /// </summary>
    public void SetChessData(ChessData data)
    {
        if (data != null)
        {
            _chessData = data;
        }
    }

    /// <summary>
    /// 死亡事件
    /// </summary>
    private void OnDeath(object sender, System.EventArgs e)
    {
        // 退出战斗状态
        if (_combatAI != null)
        {
            _combatAI.ExitCombat();
        }

        // 禁用Collider
        CapsuleCollider collider = GetComponent<CapsuleCollider>();
        if (collider != null)
        {
            collider.enabled = false;
        }

        // 隐藏棋子
        this.gameObject.SetActive(false);
        
        // 从BattleField移除（如果在战场上的话）
        if (BattleManager.Instance != null)
        {
            var battleField = BattleManager.Instance.GetBattleField();
            if (battleField != null)
            {
                battleField.RemoveChess(GridPosition);
            }
        }
        
    }

    /// <summary>
    /// 重置棋子
    /// </summary>
    public void ResetChess(ChessPiece chess)
    {
        if (chess == null) return;

        // 激活棋子
        chess.gameObject.SetActive(true);

        // 退出战斗状态
        if (chess.CombatAI != null)
        {
            chess.CombatAI.ExitCombat();
        }

        // 重置属性
        SetChessData(_chessData);
        
        // 更新基础属性值（如果ChessData变化了）
        if (chess.StatsModifierManager != null)
        {
            chess.StatsModifierManager.UpdateBaseStats();
        }

        // 重置生命值
        chess.HealthComponent.ResetHealth();
        
        // - 移除所有效果
        // - 重置技能相关状态
        // - 重置击杀统计
        // - 重置锁定者列表
        // - 清除所有增益器（但保留装备、羁绊等永久修改器）

        // 重置位置
        if (MapManager.Instance != null)
        {
            Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(chess.GridPosition);
            chess.transform.position = worldPos;
        }

        // 重置旋转
        chess.transform.rotation = Quaternion.Euler(0, 20, 0);

        // 启用Collider
        CapsuleCollider collider = GetComponent<CapsuleCollider>();
        if (collider != null)
        {
            collider.enabled = true;
        }

        // 发布重置事件（回合重置）
        EventSystem.Instance.Publish(GameEventType.ChessPieceReset, chess);
    }
}

