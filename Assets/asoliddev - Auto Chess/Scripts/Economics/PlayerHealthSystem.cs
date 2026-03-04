using UnityEngine;

/// <summary>
/// 玩家生命值系统 - 管理玩家生命值、伤害和回复
/// </summary>
public class PlayerHealthSystem
{
    private int _maxHP;
    private int _currentHP;
    private int _baseMaxHP = 100; // 基础最大生命值
    
    public int MaxHP => _maxHP;
    public int CurrentHP => _currentHP;
    public float HPPercentage => _maxHP > 0 ? (float)_currentHP / _maxHP : 0f;
    public bool IsDead => _currentHP <= 0;
    
    /// <summary>
    /// 初始化生命值系统
    /// </summary>
    /// <param name="initialHP">初始生命值（默认100）</param>
    public void Initialize(int initialHP = 100)
    {
        _baseMaxHP = initialHP;
        _maxHP = initialHP;
        _currentHP = initialHP;
        
        // 发布初始化事件
        EventSystem.Instance?.Publish(GameEventType.PlayerHPChanged, new PlayerHPData
        {
            current = _currentHP,
            max = _maxHP,
            previous = _currentHP
        });
    }
    
    /// <summary>
    /// 设置最大生命值
    /// </summary>
    public void SetMaxHP(int maxHP)
    {
        int oldMax = _maxHP;
        _maxHP = Mathf.Max(1, maxHP);
        
        // 如果最大生命值增加，按比例增加当前生命值
        if (_maxHP > oldMax && oldMax > 0)
        {
            float ratio = (float)_currentHP / oldMax;
            _currentHP = Mathf.RoundToInt(_maxHP * ratio);
        }
        // 如果最大生命值减少，确保当前生命值不超过新上限
        else if (_maxHP < oldMax)
        {
            _currentHP = Mathf.Min(_currentHP, _maxHP);
        }
        
        PublishHPChanged();
    }
    
    /// <summary>
    /// 受到伤害
    /// </summary>
    /// <param name="damage">伤害值</param>
    /// <returns>是否死亡</returns>
    public bool TakeDamage(int damage)
    {
        if (damage <= 0) return IsDead;
        
        int previousHP = _currentHP;
        _currentHP = Mathf.Max(0, _currentHP - damage);
        
        // 发布伤害事件
        EventSystem.Instance?.Publish(GameEventType.PlayerTakeDamage, new PlayerDamageData
        {
            damage = damage,
            currentHP = _currentHP,
            maxHP = _maxHP
        });
        
        PublishHPChanged(previousHP);
        
        // 检查是否死亡
        if (IsDead)
        {
            EventSystem.Instance?.Publish(GameEventType.GameOver, null);
        }
        
        return IsDead;
    }
    
    /// <summary>
    /// 回复生命值
    /// </summary>
    /// <param name="amount">回复量</param>
    /// <param name="canOverheal">是否可以超过最大生命值</param>
    /// <returns>实际回复量</returns>
    public int Heal(int amount, bool canOverheal = false)
    {
        if (amount <= 0) return 0;
        if (IsDead) return 0;
        
        int previousHP = _currentHP;
        int maxAllowedHP = canOverheal ? int.MaxValue : _maxHP;
        int actualHeal = Mathf.Min(amount, maxAllowedHP - _currentHP);
        
        if (actualHeal > 0)
        {
            _currentHP += actualHeal;
            PublishHPChanged(previousHP);
            
            // 发布回复事件
            EventSystem.Instance?.Publish(GameEventType.PlayerHealed, new PlayerHealData
            {
                healAmount = actualHeal,
                currentHP = _currentHP,
                maxHP = _maxHP
            });
        }
        
        return actualHeal;
    }
    
    /// <summary>
    /// 设置当前生命值（直接设置，不触发回复/伤害逻辑）
    /// </summary>
    public void SetHP(int hp)
    {
        int previousHP = _currentHP;
        _currentHP = Mathf.Clamp(hp, 0, _maxHP);
        PublishHPChanged(previousHP);
    }
    
    /// <summary>
    /// 增加最大生命值（并增加当前生命值）
    /// </summary>
    public void AddMaxHP(int amount)
    {
        if (amount <= 0) return;
        
        int previousHP = _currentHP;
        _maxHP += amount;
        _currentHP += amount; // 增加最大生命值时，同时增加当前生命值
        
        PublishHPChanged(previousHP);
    }
    
    /// <summary>
    /// 减少最大生命值（如果当前生命值超过新上限，则降低当前生命值）
    /// </summary>
    public void ReduceMaxHP(int amount)
    {
        if (amount <= 0) return;
        
        int previousHP = _currentHP;
        _maxHP = Mathf.Max(1, _maxHP - amount);
        _currentHP = Mathf.Min(_currentHP, _maxHP);
        
        PublishHPChanged(previousHP);
    }
    
    /// <summary>
    /// 百分比回复（基于最大生命值）
    /// </summary>
    public int HealPercentage(float percentage)
    {
        int healAmount = Mathf.RoundToInt(_maxHP * percentage);
        return Heal(healAmount);
    }
    
    /// <summary>
    /// 百分比伤害（基于最大生命值）
    /// </summary>
    public bool TakeDamagePercentage(float percentage)
    {
        int damage = Mathf.RoundToInt(_maxHP * percentage);
        return TakeDamage(damage);
    }
    
    /// <summary>
    /// 重置生命值（恢复到最大生命值）
    /// </summary>
    public void Reset()
    {
        int previousHP = _currentHP;
        _currentHP = _maxHP;
        PublishHPChanged(previousHP);
    }
    
    /// <summary>
    /// 完全恢复（恢复到初始最大生命值）
    /// </summary>
    public void FullRestore()
    {
        int previousHP = _currentHP;
        _maxHP = _baseMaxHP;
        _currentHP = _maxHP;
        PublishHPChanged(previousHP);
    }
    
    /// <summary>
    /// 发布生命值变化事件
    /// </summary>
    private void PublishHPChanged(int previousHP = -1)
    {
        if (previousHP == -1) previousHP = _currentHP;
        
        EventSystem.Instance?.Publish(GameEventType.PlayerHPChanged, new PlayerHPData
        {
            current = _currentHP,
            max = _maxHP,
            previous = previousHP
        });
    }
}

/// <summary>
/// 玩家生命值数据（用于事件传递）
/// </summary>
public class PlayerHPData
{
    public int current;
    public int max;
    public int previous;
}

/// <summary>
/// 玩家伤害数据（用于事件传递）
/// </summary>
public class PlayerDamageData
{
    public int damage;
    public int currentHP;
    public int maxHP;
}

/// <summary>
/// 玩家回复数据（用于事件传递）
/// </summary>
public class PlayerHealData
{
    public int healAmount;
    public int currentHP;
    public int maxHP;
}

