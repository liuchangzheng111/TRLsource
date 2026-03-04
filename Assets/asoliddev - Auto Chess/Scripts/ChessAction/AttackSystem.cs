using System;
using UnityEngine;

/// <summary>
/// 攻击系统 - 管理攻击计算、伤害处理等
/// </summary>
public class AttackSystem
{
    // 攻击者属性
    private ChessStats _attackerStats;
    
    // 事件
    public event EventHandler<AttackEventArgs> OnAttack;
    public event EventHandler<DamageDealtEventArgs> OnDamageDealt;
    
    /// <summary>
    /// 构造函数
    /// </summary>
    public AttackSystem(ChessStats attackerStats)
    {
        _attackerStats = attackerStats;
    }

    #region 攻击计算

    /// <summary>
    /// 执行物理攻击
    /// </summary>
    /// <param name="target">目标棋子</param>
    /// <returns>攻击结果</returns>
    public AttackResult PerformPhysicalAttack(ChessPiece target)
    {
        if (target == null || !target.IsAlive)
        {
            return AttackResult.Failed;
        }
        
        // 计算基础伤害
        float baseDamage = _attackerStats.PhysicalAttack;

        // 伤害增幅
        baseDamage *= _attackerStats.AmplificationMultiplier;
        
        // 暴击判定
        bool isCritical = UnityEngine.Random.value < _attackerStats.CriticalChance;
        if (isCritical)
        {
            baseDamage *= _attackerStats.CriticalMultiplier;
        }
        
        // 计算最终伤害（考虑目标防御）
        float finalDamage = CalculatePhysicalDamage(baseDamage, target.Stats);
        
        // 创建攻击结果
        var result = new AttackResult
        {
            Success = true,
            DamageType = Action.PhysicalDamage,
            BaseDamage = _attackerStats.PhysicalAttack,
            FinalDamage = finalDamage,
            IsCritical = isCritical,
            Target = target
        };
        
        // 应用伤害到目标
        ApplyDamageToTarget(target, result);
        
        // 触发事件
        OnAttack?.Invoke(this, new AttackEventArgs(result));
        OnDamageDealt?.Invoke(this, new DamageDealtEventArgs(result));
        
        return result;
    }
    
    /// <summary>
    /// 执行魔法攻击
    /// </summary>
    /// <param name="target">目标棋子</param>
    /// <returns>攻击结果</returns>
    public AttackResult PerformMagicalAttack(ChessPiece target)
    {
        if (target == null || !target.IsAlive)
        {
            return AttackResult.Failed;
        }
        
        // 计算基础伤害
        float baseDamage = _attackerStats.MagicPower;
        
        // 伤害增幅
        baseDamage *= _attackerStats.AmplificationMultiplier;
        
        // 暴击判定
        bool isCritical = UnityEngine.Random.value < _attackerStats.CriticalChance;
        if (isCritical)
        {
            baseDamage *= _attackerStats.CriticalMultiplier;
        }
        
        // 计算最终伤害（考虑目标魔法抗性）
        float finalDamage = CalculateMagicalDamage(baseDamage, target.Stats);
        
        // 创建攻击结果
        var result = new AttackResult
        {
            Success = true,
            DamageType = Action.MagicalDamage,
            BaseDamage = _attackerStats.MagicPower,
            FinalDamage = finalDamage,
            IsCritical = isCritical,
            Target = target
        };
        
        // 应用伤害到目标
        ApplyDamageToTarget(target, result);
        
        // 触发事件
        OnAttack?.Invoke(this, new AttackEventArgs(result));
        OnDamageDealt?.Invoke(this, new DamageDealtEventArgs(result));
        
        return result;
    }
    
    /// <summary>
    /// 执行真实伤害攻击（无视防御）
    /// </summary>
    /// <param name="target">目标棋子</param>
    /// <param name="trueDamage">真实伤害值</param>
    /// <returns>攻击结果</returns>
    public AttackResult PerformTrueDamage(ChessPiece target, float trueDamage)
    {
        if (target == null || !target.IsAlive)
        {
            return AttackResult.Failed;
        }

        // 伤害增幅
        trueDamage *= _attackerStats.AmplificationMultiplier;

        // 真实伤害无视所有防御和减免
        float finalDamage = trueDamage;
        
        // 创建攻击结果
        var result = new AttackResult
        {
            Success = true,
            DamageType = Action.TrueDamage,
            BaseDamage = trueDamage,
            FinalDamage = trueDamage,
            IsCritical = false,
            Target = target
        };
        
        // 应用伤害到目标
        ApplyDamageToTarget(target, result);
        
        // 触发事件
        OnAttack?.Invoke(this, new AttackEventArgs(result));
        OnDamageDealt?.Invoke(this, new DamageDealtEventArgs(result));
        
        return result;
    }
    
    /// <summary>
    /// 计算物理伤害（考虑护甲）
    /// </summary>
    private float CalculatePhysicalDamage(float baseDamage, ChessStats targetStats)
    {
        float damage = baseDamage;
        
        // 护甲减免（目标护甲/（目标护甲+100））
        float armorReduction = targetStats.PhysicalArmor / (targetStats.PhysicalArmor + 100);
        damage *= (1 - armorReduction);
        
        // 伤害减免
        damage *= (1 - targetStats.Reduction);
        
        // 至少造成1点伤害
        return Mathf.Max(1, damage);
    }
    
    /// <summary>
    /// 计算魔法伤害（考虑魔法抗性）
    /// </summary>
    private float CalculateMagicalDamage(float baseDamage, ChessStats targetStats)
    {
        float damage = baseDamage;

        // 魔法抗性减免（目标魔法抗性/（目标魔法抗性+100））
        float magicResistReduction = targetStats.MagicResist / (targetStats.MagicResist + 100);
        damage *= (1 - magicResistReduction);
        
        // 伤害减免
        damage *= (1 - targetStats.Reduction);
        
        // 至少造成1点伤害
        return Mathf.Max(1, damage);
    }

    #endregion

    /// <summary>
    /// 应用伤害到目标
    /// </summary>
    private void ApplyDamageToTarget(ChessPiece target, AttackResult result)
    {
        if (target.HealthComponent == null) return;
        
        // 记录护盾值（用于结果统计）
        float oldShield = target.HealthComponent.HealthSystem.CurrentShield;
        
        // 通过HealthSystem应用伤害（HealthSystem内部会处理护盾）
        target.HealthComponent.HealthSystem.ApplyDamage(result.FinalDamage);
        
        // 计算护盾和生命值伤害
        float shieldDamage = Mathf.Min(oldShield, result.FinalDamage);
        result.ShieldDamage = shieldDamage;
        result.HealthDamage = result.FinalDamage - shieldDamage;
    }
    
    /// <summary>
    /// 更新攻击者属性（用于动态属性变化）
    /// </summary>
    public void UpdateAttackerStats(ChessStats newStats)
    {
        _attackerStats = newStats;
    }
}

