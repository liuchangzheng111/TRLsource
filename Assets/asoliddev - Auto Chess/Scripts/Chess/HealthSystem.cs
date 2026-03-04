using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 生命值系统 - 管理单位的生命值和护盾
/// </summary>
public class HealthSystem
{
    public float MaxHealth { get; private set; }
    public float CurrentHealth { get; private set; }
    public float CurrentShield { get; private set; }
    public float MaxShield { get; private set; }

    // 事件
    public event EventHandler<HealthChangedEventArgs> OnHealthChanged;
    public event EventHandler<HealthThresholdEventArgs> OnHealthThreshold;
    public event EventHandler OnShieldDestroyed;
    public event EventHandler OnDeath;
    
    // 阈值（提供接口用于外来设置阈值）
    private float _lowHealthThreshold;    // TODO：提供接口用于外来设置阈值

    private bool _isDead;

    private bool _isShielded;
    
    // 构造函数
    public HealthSystem(float maxHealth)
    {
        MaxHealth = maxHealth;
        CurrentHealth = maxHealth;
        CurrentShield = 0;
        MaxShield = 0;
        _isDead = false;
    }
    
    /// <summary>
    /// 应用伤害（先消耗护盾，再扣除生命值）
    /// </summary>
    public void ApplyDamage(float damage)
    {
        float oldHealth = CurrentHealth;
        float oldShield = CurrentShield;
        
        // 先消耗护盾
        float shieldDamage = Mathf.Min(CurrentShield, damage);
        CurrentShield -= shieldDamage;

        // 判断护盾是否破碎
        if (CurrentShield <= 0) 
        { 
            _isShielded = false;
            OnShieldDestroyed?.Invoke(this, EventArgs.Empty);
        }
        
        // 剩余伤害扣除生命值
        float healthDamage = damage - shieldDamage;
        CurrentHealth = Mathf.Max(0, CurrentHealth - healthDamage);
        
        OnHealthChanged?.Invoke(this, new HealthChangedEventArgs(
            oldHealth, CurrentHealth, healthDamage, Action.PhysicalDamage, null));
        
        if (CurrentHealth <= 0)
        {
            _isDead = true;
            OnDeath?.Invoke(this, EventArgs.Empty);
        }
    }
    
    /// <summary>
    /// 应用治疗
    /// </summary>
    /// <param name="amount">治疗量</param>
    /// <returns>实际治疗量（考虑最大生命值限制）</returns>
    public float ApplyHealing(float amount)
    {
        if (amount <= 0) return 0;
        
        float oldHealth = CurrentHealth;
        float actualHealAmount = Mathf.Min(MaxHealth - CurrentHealth, amount);
        CurrentHealth = Mathf.Min(MaxHealth, CurrentHealth + amount);
        
        OnHealthChanged?.Invoke(this, new HealthChangedEventArgs(
            oldHealth, CurrentHealth, actualHealAmount, Action.Healing, null));
        
        return actualHealAmount;
    }
    
    /// <summary>
    /// 应用护盾
    /// </summary>
    public void ApplyShield(float shield)
    {
        if (shield > 0) {
            _isShielded = true;
            CurrentShield = Mathf.Max(0, CurrentShield + shield);
            //更新护盾最大值
            MaxShield = Math.Max(MaxShield, CurrentShield);
        }
    }
    
    
    /// <summary>
    /// 检查生命值阈值
    /// </summary>
    private void CheckHealthThreshold(float oldHealth)
    {
        float oldPercent = oldHealth / MaxHealth;
        float newPercent = CurrentHealth / MaxHealth;
        
        if (oldPercent > _lowHealthThreshold && newPercent <= _lowHealthThreshold)
        {
            OnHealthThreshold?.Invoke(this, new HealthThresholdEventArgs(
                _lowHealthThreshold, true, newPercent));
        }
    }
    
    /// <summary>
    /// 获取当前生命值百分比
    /// </summary>
    public float GetHealthPercent()
    {
        return CurrentHealth / MaxHealth;
    }
    
    /// <summary>
    /// 是否死亡
    /// </summary>
    public bool IsDead()
    {
        return _isDead;
    }

    /// <summary>
    /// 是否有护盾
    /// </summary>
    public bool IsShielded()
    {
        return _isShielded;
    }


    /// <summary>
    /// 复活（用于某些技能）
    /// </summary>
    public void Revive(float healthPercent = 1f)
    {
        // TODO：实现复活
    }

    // 重置生命值
    public void ResetHealth()
    {
        CurrentHealth = MaxHealth;
        CurrentShield = 0;
        MaxShield = 0;
        _isDead = false;
    }
    
    /// <summary>
    /// 设置最大生命值（并更新当前生命值）
    /// </summary>
    public void SetMaxHealth(float newMaxHealth)
    {
        if (newMaxHealth <= 0) return;
        
        float healthRatio = MaxHealth > 0 ? CurrentHealth / MaxHealth : 1f;
        MaxHealth = newMaxHealth;
        CurrentHealth = MaxHealth * healthRatio;
        
        // 如果之前已死亡，重置死亡状态
        if (_isDead && CurrentHealth > 0)
        {
            _isDead = false;
        }
    }
}

