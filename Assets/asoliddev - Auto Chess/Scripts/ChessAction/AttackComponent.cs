using UnityEngine;

/// <summary>
/// 攻击组件 - Unity组件，用于挂载到棋子对象上
/// </summary>
[RequireComponent(typeof(ChessPiece))]
public class AttackComponent : MonoBehaviour
{
    // 攻击系统
    private AttackSystem _attackSystem;
    
    // 关联的棋子
    private ChessPiece _chessPiece;
    
    // 攻击系统属性封装
    public AttackSystem AttackSystem
    {
        get
        {
            if (_attackSystem == null && _chessPiece != null)
            {
                _attackSystem = new AttackSystem(_chessPiece.Stats);
            }
            return _attackSystem;
        }
    }
    
    private void Awake()
    {
        // 获取ChessPiece组件
        _chessPiece = GetComponent<ChessPiece>();
        
        if (_chessPiece == null)
        {
            Debug.LogError($"AttackComponent on {gameObject.name} requires ChessPiece component!");
            return;
        }
    }
    
    private void Start()
    {
        // 延迟初始化，确保ChessPiece已初始化
        if (_attackSystem == null && _chessPiece.Stats != null)
        {
            _attackSystem = new AttackSystem(_chessPiece.Stats);
            // 订阅攻击系统事件
            SubscribeToAttackEvents();
        }
    }
    
    /// <summary>
    /// 订阅攻击系统事件
    /// </summary>
    private void SubscribeToAttackEvents()
    {
        if (_attackSystem != null)
        {
            _attackSystem.OnDamageDealt += OnDamageDealt;
        }
    }
    
    /// <summary>
    /// 取消订阅攻击系统事件
    /// </summary>
    private void UnsubscribeFromAttackEvents()
    {
        if (_attackSystem != null)
        {
            _attackSystem.OnDamageDealt -= OnDamageDealt;
        }
    }
    
    /// <summary>
    /// 伤害造成事件回调
    /// </summary>
    private void OnDamageDealt(object sender, DamageDealtEventArgs e)
    {
        // 发布到EventSystem，供其他系统监听（如FloatingTextManager）
        if (EventSystem.Instance != null && e.Result != null && e.Result.Success)
        {
            EventSystem.Instance.Publish(GameEventType.DamageDealt, e.Result);
            EventSystem.Instance.Publish(GameEventType.UIUpdate, e.Result);
        }
    }
    
    private void OnDestroy()
    {
        UnsubscribeFromAttackEvents();
    }
    
    /// <summary>
    /// 初始化攻击系统（从外部设置）
    /// </summary>
    public void Initialize(ChessStats attackerStats)
    {
        // 先取消旧的事件订阅
        UnsubscribeFromAttackEvents();
        
        _attackSystem = new AttackSystem(attackerStats);
        
        // 订阅新的事件
        SubscribeToAttackEvents();
    }
    
    /// <summary>
    /// 执行物理攻击
    /// </summary>
    public AttackResult AttackPhysical(ChessPiece target)
    {
        if (AttackSystem == null) return AttackResult.Failed;
        return AttackSystem.PerformPhysicalAttack(target);
    }
    
    /// <summary>
    /// 执行魔法攻击
    /// </summary>
    public AttackResult AttackMagical(ChessPiece target)
    {
        if (AttackSystem == null) return AttackResult.Failed;
        return AttackSystem.PerformMagicalAttack(target);
    }
    
    /// <summary>
    /// 执行真实伤害
    /// </summary>
    public AttackResult AttackTrueDamage(ChessPiece target, float damage)
    {
        if (AttackSystem == null) return AttackResult.Failed;
        return AttackSystem.PerformTrueDamage(target, damage);
    }
}

