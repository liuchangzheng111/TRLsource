using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 战斗AI组件 - 处理棋子的目标寻找、移动和攻击逻辑
/// </summary>
[RequireComponent(typeof(ChessPiece))]
[RequireComponent(typeof(NavMeshAgent))]
public class CombatAI : MonoBehaviour
{
    // 关联的棋子
    private ChessPiece _chessPiece;
    private NavMeshAgent _navMeshAgent;
    private AttackComponent _attackComponent;
    
    // 当前目标
    private ChessPiece _currentTarget;
    
    // 战斗状态
    private bool _isInCombat = false;
    private bool _isAttacking = false;
    private bool _isStunned = false;
    
    // 攻击计时器
    private float _attackCooldown = 0f;
    private float _targetSearchCooldown = 0f;
    
    // 目标搜索间隔（秒）
    private const float TARGET_SEARCH_INTERVAL = 0.1f;
    
    // 优先索敌设置
    [Header("优先索敌设置")]
    [Tooltip("优先攻击目标类型")]
    public TargetPriority targetPriority = TargetPriority.Closest;
    
    [Tooltip("仇恨值（影响目标选择，值越大越容易被选中）")]
    public float enmityValue = 0f;
    
    // 状态标志
    private bool _isInvulnerable = false;
    private float _invulnerableTimer = 0f;
    private float _stunTimer = 0f;
    
    // 锁定者列表（用于统计有多少敌人正在攻击此棋子）
    private List<CombatAI> _targetingEnemies = new List<CombatAI>();
    
    // 属性
    public ChessPiece CurrentTarget => _currentTarget;
    public bool IsInCombat => _isInCombat;
    public bool IsAttacking => _isAttacking;
    public bool IsStunned => _isStunned;
    public bool IsInvulnerable => _isInvulnerable;
    public List<CombatAI> TargetingEnemies => _targetingEnemies;
    
    private void Awake()
    {
        _chessPiece = GetComponent<ChessPiece>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _attackComponent = GetComponent<AttackComponent>();
        
        if (_chessPiece == null)
        {
            Debug.LogError($"CombatAI on {gameObject.name} requires ChessPiece component!");
        }
        
        if (_navMeshAgent == null)
        {
            Debug.LogError($"CombatAI on {gameObject.name} requires NavMeshAgent component!");
        }
    }
    
    private void Start()
    {
        // 订阅战斗开始事件
        EventSystem.Instance.Subscribe(GameEventType.ChessPieceCombatStart, OnCombatStart);
        EventSystem.Instance.Subscribe(GameEventType.ChessPieceReset, OnCombatReset);
    }
    
    private void Update()
    {
        if (!_isInCombat) return;
        
        // 更新状态计时器
        UpdateStatusTimers();
        
        // 如果处于眩晕状态，不执行任何操作
        if (_isStunned)
        {
            if (_navMeshAgent != null && _navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.isStopped = true;
            }
            return;
        }
        
        // 更新攻击冷却
        if (_attackCooldown > 0f)
        {
            _attackCooldown -= Time.deltaTime;
        }
        
        // 更新目标搜索冷却
        if (_targetSearchCooldown > 0f)
        {
            _targetSearchCooldown -= Time.deltaTime;
        }
        
        // 检查目标是否有效（包括检查GameObject是否激活）
        if (_currentTarget == null || !_currentTarget.gameObject.activeSelf || !_currentTarget.IsAlive || IsTargetInvulnerable(_currentTarget))
        {
            _currentTarget = null;
            if (_navMeshAgent != null && _navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.isStopped = true;
            }
        }
        
        // 无目标时，尝试寻找新目标
        if (_currentTarget == null)
        {
            if (_targetSearchCooldown <= 0f)
            {
                _targetSearchCooldown = TARGET_SEARCH_INTERVAL;
                TryFindNewTarget();
            }
        }
        else
        {
            // 有目标时的战斗逻辑
            HandleCombatWithTarget();
        }
    }
    
    /// <summary>
    /// 更新状态计时器
    /// </summary>
    private void UpdateStatusTimers()
    {
        // 更新不可选中状态
        if (_isInvulnerable)
        {
            _invulnerableTimer -= Time.deltaTime;
            if (_invulnerableTimer <= 0f)
            {
                _isInvulnerable = false;
            }
        }
        
        // 更新眩晕状态
        if (_isStunned)
        {
            _stunTimer -= Time.deltaTime;
            if (_stunTimer <= 0f)
            {
                _isStunned = false;
            }
        }
    }
    
    /// <summary>
    /// 战斗开始事件回调
    /// </summary>
    private void OnCombatStart(object data)
    {
        if (data is ChessPiece chess && chess == _chessPiece)
        {
            EnterCombat();
        }
    }
    
    /// <summary>
    /// 战斗重置事件回调
    /// </summary>
    private void OnCombatReset(object data)
    {
        if (data is ChessPiece chess && chess == _chessPiece)
        {
            ExitCombat();
        }
    }
    
    /// <summary>
    /// 进入战斗状态
    /// </summary>
    public void EnterCombat()
    {
        _isInCombat = true;
        
        // 启用NavMeshAgent并配置属性
        if (_navMeshAgent != null)
        {
            _navMeshAgent.enabled = true;
            
            // 设置移动速度（从棋子属性获取）
            if (_chessPiece != null && _chessPiece.Stats != null)
            {
                _navMeshAgent.speed = _chessPiece.Stats.MoveSpeed;
            }
            
            // 设置停止距离（攻击范围的一半，避免过于靠近）
            if (_chessPiece != null && _chessPiece.Stats != null)
            {
                _navMeshAgent.stoppingDistance = _chessPiece.Stats.AttackRange * 0.8f;
            }
            
            // 等待一帧确保NavMeshAgent被正确放置在NavMesh上
            StartCoroutine(WaitForNavMeshAndStart());
        }
        
        // 初始化攻击冷却
        if (_chessPiece != null && _chessPiece.Stats != null)
        {
            _attackCooldown = 1f / _chessPiece.Stats.AttackSpeed;
        }
        
        // 注意：TryFindNewTarget() 会在协程 WaitForNavMeshAndStart() 中调用
    }
    
    /// <summary>
    /// 等待NavMeshAgent被正确放置在NavMesh上后开始移动
    /// </summary>
    private IEnumerator WaitForNavMeshAndStart()
    {
        // 等待一帧，确保NavMeshAgent被正确放置在NavMesh上
        yield return null;
        
        if (_navMeshAgent != null && _navMeshAgent.enabled)
        {
            // 确保Agent在NavMesh上
            if (!_navMeshAgent.isOnNavMesh)
            {
                // 尝试将Agent放置在当前位置的NavMesh上
                UnityEngine.AI.NavMeshHit hit;
                if (UnityEngine.AI.NavMesh.SamplePosition(transform.position, out hit, 5.0f, UnityEngine.AI.NavMesh.AllAreas))
                {
                    _navMeshAgent.Warp(hit.position);
                }
            }
            
            // 现在可以安全地设置isStopped
            if (_navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.isStopped = false;
            }
            
            // 立即寻找目标
            TryFindNewTarget();
        }
    }
    
    /// <summary>
    /// 退出战斗状态
    /// </summary>
    public void ExitCombat()
    {
        _isInCombat = false;
        _isAttacking = false;
        _currentTarget = null;
        
        // 禁用NavMeshAgent（先停止，再禁用）
        if (_navMeshAgent != null)
        {
            // 先停止移动（如果Agent是激活的且在NavMesh上）
            if (_navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.isStopped = true;
            }
            // 然后禁用
            _navMeshAgent.enabled = false;
        }
        
        // 清除锁定者列表
        ClearTargetingEnemies();
    }
    
    /// <summary>
    /// 尝试寻找新目标
    /// </summary>
    private void TryFindNewTarget()
    {
        if (_isStunned) return;
        
        ChessPiece newTarget = FindTarget();
        
        if (newTarget != null && newTarget != _currentTarget)
        {
            // 从旧目标的锁定者列表中移除自己
            ResetTarget();
            
            // 设置新目标
            SetTarget(newTarget);
        }
    }
    
    /// <summary>
    /// 设置目标
    /// </summary>
    private void SetTarget(ChessPiece target)
    {
        _currentTarget = target;
        
        if (_currentTarget != null && _navMeshAgent != null && _navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
        {
            _navMeshAgent.destination = _currentTarget.transform.position;
            _navMeshAgent.isStopped = false;
            
            // 向新目标的锁定者列表添加自己（仅当是敌方单位时）
            CombatAI targetCombatAI = _currentTarget.GetComponent<CombatAI>();
            if (targetCombatAI != null && targetCombatAI._chessPiece.IsPlayerSide != _chessPiece.IsPlayerSide)
            {
                if (!targetCombatAI._targetingEnemies.Contains(this))
                {
                    targetCombatAI._targetingEnemies.Add(this);
                }
            }
        }
    }
    
    /// <summary>
    /// 重置当前目标
    /// </summary>
    public void ResetTarget()
    {
        if (_currentTarget != null)
        {
            // 从旧目标的锁定者列表中移除自己
            CombatAI oldTargetCombatAI = _currentTarget.GetComponent<CombatAI>();
            if (oldTargetCombatAI != null && oldTargetCombatAI._targetingEnemies.Contains(this))
            {
                oldTargetCombatAI._targetingEnemies.Remove(this);
            }
        }
        
        _currentTarget = null;
    }
    
    /// <summary>
    /// 查找目标（根据优先索敌设置）
    /// </summary>
    private ChessPiece FindTarget()
    {
        // TODO: 优先处理特殊debuff目标（如水烛、困惑、热恋等）
        // 这里先实现基础的目标寻找逻辑
        
        List<ChessPiece> validTargets = GetValidTargets();
        
        if (validTargets.Count == 0) return null;
        
        // 根据优先索敌设置选择目标
        switch (targetPriority)
        {
            case TargetPriority.Closest:
                return FindClosestTarget(validTargets);
            
            case TargetPriority.LowestHealth:
                return FindLowestHealthTarget(validTargets);
            
            case TargetPriority.HighestThreat:
                return FindHighestThreatTarget(validTargets);
            
            case TargetPriority.Random:
                return validTargets[Random.Range(0, validTargets.Count)];
            
            default:
                return FindClosestTarget(validTargets);
        }
    }
    
    /// <summary>
    /// 获取所有有效目标（排除不可选中的）
    /// </summary>
    private List<ChessPiece> GetValidTargets()
    {
        List<ChessPiece> targets = new List<ChessPiece>();
        
        // 获取所有敌方棋子
        List<ChessPiece> enemyChesses = GetEnemyChesses();
        
        foreach (var enemy in enemyChesses)
        {
            // 检查棋子是否有效：不为null、GameObject激活、存活、不可选中
            if (enemy != null && enemy.gameObject.activeSelf && enemy.IsAlive && !IsTargetInvulnerable(enemy))
            {
                targets.Add(enemy);
            }
        }
        
        return targets;
    }
    
    /// <summary>
    /// 检查目标是否不可选中
    /// </summary>
    private bool IsTargetInvulnerable(ChessPiece target)
    {
        if (target == null) return true;
        CombatAI targetCombatAI = target.GetComponent<CombatAI>();
        return targetCombatAI != null && targetCombatAI.IsInvulnerable;
    }
    
    /// <summary>
    /// 获取所有敌方棋子
    /// </summary>
    private List<ChessPiece> GetEnemyChesses()
    {
        List<ChessPiece> enemies = new List<ChessPiece>();
        
        if (BattleManager.Instance == null) return enemies;
        
        // 根据己方阵营获取敌方棋子
        if (_chessPiece.IsPlayerSide)
        {
            // 玩家方，获取敌人棋子
            enemies = EnemyManager.Instance != null 
                ? EnemyManager.Instance.GetAllEnemyChesses() 
                : new List<ChessPiece>();
        }
        else
        {
            // 敌人方，获取玩家棋子
            enemies = DeploymentManager.Instance != null 
                ? DeploymentManager.Instance.GetDeployedChesses() 
                : new List<ChessPiece>();
        }
        
        return enemies;
    }
    
    /// <summary>
    /// 查找最近的目标
    /// </summary>
    private ChessPiece FindClosestTarget(List<ChessPiece> targets)
    {
        ChessPiece closest = null;
        float bestDistance = float.MaxValue;
        
        foreach (var target in targets)
        {
            float distance = Vector3.Distance(transform.position, target.transform.position) - enmityValue;
            if (distance < bestDistance)
            {
                bestDistance = distance;
                closest = target;
            }
        }
        
        return closest;
    }
    
    /// <summary>
    /// 查找生命值最低的目标
    /// </summary>
    private ChessPiece FindLowestHealthTarget(List<ChessPiece> targets)
    {
        ChessPiece lowest = null;
        float lowestHealth = float.MaxValue;
        
        foreach (var target in targets)
        {
            if (target.HealthComponent != null && target.HealthComponent.HealthSystem != null)
            {
                float health = target.HealthComponent.HealthSystem.CurrentHealth;
                if (health < lowestHealth)
                {
                    lowestHealth = health;
                    lowest = target;
                }
            }
        }
        
        return lowest ?? FindClosestTarget(targets); // 如果找不到，返回最近的
    }
    
    /// <summary>
    /// 查找威胁最高的目标（锁定者最多的）
    /// </summary>
    private ChessPiece FindHighestThreatTarget(List<ChessPiece> targets)
    {
        ChessPiece highest = null;
        int highestThreat = -1;
        
        foreach (var target in targets)
        {
            CombatAI targetCombatAI = target.GetComponent<CombatAI>();
            if (targetCombatAI != null)
            {
                int threat = targetCombatAI._targetingEnemies.Count;
                if (threat > highestThreat)
                {
                    highestThreat = threat;
                    highest = target;
                }
            }
        }
        
        return highest ?? FindClosestTarget(targets); // 如果找不到，返回最近的
    }
    
    /// <summary>
    /// 处理与目标的战斗逻辑
    /// </summary>
    private void HandleCombatWithTarget()
    {
        if (_currentTarget == null || !_currentTarget.gameObject.activeSelf || !_currentTarget.IsAlive) return;
        
        // 朝向目标旋转
        Vector3 direction = (_currentTarget.transform.position - transform.position).normalized;
        direction.y = 0; // 保持水平旋转
        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
        
        // 如果正在攻击，不执行其他操作
        if (_isAttacking) return;
        
        // 计算与目标的距离
        float distance = Vector3.Distance(transform.position, _currentTarget.transform.position);
        
        // 获取攻击范围（考虑debuff影响）
        float attackRange = GetEffectiveAttackRange();
        
        // 在攻击范围内则攻击，否则移动到可攻击到目标的地方
        if (distance <= attackRange)
        {
            // 在攻击范围内，执行攻击
            if (_attackCooldown <= 0f)
            {
                PerformAttack();
            }
            else
            {
                // 攻击冷却中，停止移动
                if (_navMeshAgent != null && _navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
                {
                    _navMeshAgent.isStopped = true;
                }
            }
        }
        else
        {
            // 不在攻击范围内，移动到目标位置
            if (_navMeshAgent != null && _navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
            {
                _navMeshAgent.destination = _currentTarget.transform.position;
                _navMeshAgent.isStopped = false;
            }
        }
    }
    
    /// <summary>
    /// 获取有效攻击范围（考虑debuff等影响）
    /// </summary>
    private float GetEffectiveAttackRange()
    {
        if (_chessPiece == null || _chessPiece.Stats == null)
        {
            return 1f; // 默认攻击范围
        }
        
        float baseRange = _chessPiece.Stats.AttackRange;
        
        // TODO: 应用debuff影响（如黑暗debuff减少攻击范围）
        // if (HasDebuff("黑暗1")) baseRange = Mathf.Max(1, baseRange - 1);
        // else if (HasDebuff("黑暗2")) baseRange = Mathf.Max(1, baseRange - 6);
        // else if (HasDebuff("黑暗3")) baseRange = 1;
        
        return baseRange;
    }
    
    /// <summary>
    /// 执行攻击
    /// </summary>
    private void PerformAttack()
    {
        if (_currentTarget == null || _attackComponent == null) return;
        
        _isAttacking = true;
        
        // 执行物理攻击（可以根据棋子类型选择物理或魔法攻击）
        AttackResult result = _attackComponent.AttackPhysical(_currentTarget);
        
        if (result.Success)
        {
            // 重置攻击冷却
            if (_chessPiece != null && _chessPiece.Stats != null)
            {
                _attackCooldown = 1f / _chessPiece.Stats.AttackSpeed;
            }
            
            // TODO: 播放攻击动画
            // TODO: 播放攻击音效
        }
        
        _isAttacking = false;
    }
    
    /// <summary>
    /// 设置不可选中状态
    /// </summary>
    public void SetInvulnerable(float duration)
    {
        _isInvulnerable = true;
        _invulnerableTimer = duration;
    }
    
    /// <summary>
    /// 设置眩晕状态
    /// </summary>
    public void SetStunned(float duration)
    {
        _isStunned = true;
        _stunTimer = duration;
        
        if (_navMeshAgent != null && _navMeshAgent.enabled && _navMeshAgent.isOnNavMesh)
        {
            _navMeshAgent.isStopped = true;
        }
    }
    
    /// <summary>
    /// 清除锁定者列表
    /// </summary>
    private void ClearTargetingEnemies()
    {
        // 使用ToArray()创建副本，避免在遍历时修改集合导致的异常
        CombatAI[] enemiesArray = _targetingEnemies.ToArray();
        
        foreach (var enemy in enemiesArray)
        {
            if (enemy != null)
            {
                enemy.ResetTarget();
            }
        }
        
        _targetingEnemies.Clear();
    }
    
    private void OnDestroy()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceCombatStart, OnCombatStart);
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceReset, OnCombatReset);
        }
        
        ResetTarget();
        ClearTargetingEnemies();
    }
}

/// <summary>
/// 目标优先级枚举
/// </summary>
public enum TargetPriority
{
    Closest,        // 最近的目标
    LowestHealth,   // 生命值最低的目标
    HighestThreat,  // 威胁最高的目标（被最多敌人锁定的）
    Random          // 随机目标
}

