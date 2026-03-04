using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// 属性修改器管理器 - 统一管理棋子的所有属性修改器
/// </summary>
public class StatsModifierManager
{
    private ChessPiece _chessPiece;
    private ChessStats _stats;
    
    // 存储每个属性的修改器列表
    private Dictionary<StatType, List<StatModifier>> _modifiers = new Dictionary<StatType, List<StatModifier>>();
    
    // 存储基础属性值（不受修改器影响）
    private Dictionary<StatType, float> _baseStats = new Dictionary<StatType, float>();
    
    // 存储当前属性值（缓存计算结果）
    private Dictionary<StatType, float> _currentStats = new Dictionary<StatType, float>();
    
    // 是否需要重新计算所有属性
    private bool _needsRecalculation = true;
    
    /// <summary>
    /// 构造函数
    /// </summary>
    public StatsModifierManager(ChessPiece chessPiece, ChessStats stats)
    {
        _chessPiece = chessPiece;
        _stats = stats;
        InitializeBaseStats();
        InitializeCurrentStats();
    }
    
    /// <summary>
    /// 初始化基础属性值
    /// </summary>
    private void InitializeBaseStats()
    {
        _baseStats[StatType.MaxHealth] = _stats.MaxHealth;
        _baseStats[StatType.PhysicalAttack] = _stats.PhysicalAttack;
        _baseStats[StatType.MagicPower] = _stats.MagicPower;
        _baseStats[StatType.PhysicalArmor] = _stats.PhysicalArmor;
        _baseStats[StatType.MagicResist] = _stats.MagicResist;
        _baseStats[StatType.Reduction] = _stats.Reduction;
        _baseStats[StatType.AttackSpeed] = _stats.AttackSpeed;
        _baseStats[StatType.MoveSpeed] = _stats.MoveSpeed;
        _baseStats[StatType.AttackRange] = _stats.AttackRange;
        _baseStats[StatType.MaxMana] = _stats.MaxMana;
        _baseStats[StatType.StartingMana] = _stats.StartingMana;
        _baseStats[StatType.CriticalChance] = _stats.CriticalChance;
        _baseStats[StatType.CriticalMultiplier] = _stats.CriticalMultiplier;
        _baseStats[StatType.AmplificationMultiplier] = _stats.AmplificationMultiplier;
        _baseStats[StatType.BloodSuckingMultiplier] = _stats.BloodSuckingMultiplier;
    }
    
    /// <summary>
    /// 初始化当前属性值
    /// </summary>
    private void InitializeCurrentStats()
    {
        foreach (var kvp in _baseStats)
        {
            _currentStats[kvp.Key] = kvp.Value;
        }
    }
    
    /// <summary>
    /// 更新基础属性值（当ChessData变化时调用）
    /// </summary>
    public void UpdateBaseStats()
    {
        _baseStats[StatType.MaxHealth] = _stats.MaxHealth;
        _baseStats[StatType.PhysicalAttack] = _stats.PhysicalAttack;
        _baseStats[StatType.MagicPower] = _stats.MagicPower;
        _baseStats[StatType.PhysicalArmor] = _stats.PhysicalArmor;
        _baseStats[StatType.MagicResist] = _stats.MagicResist;
        _baseStats[StatType.Reduction] = _stats.Reduction;
        _baseStats[StatType.AttackSpeed] = _stats.AttackSpeed;
        _baseStats[StatType.MoveSpeed] = _stats.MoveSpeed;
        _baseStats[StatType.AttackRange] = _stats.AttackRange;
        _baseStats[StatType.MaxMana] = _stats.MaxMana;
        _baseStats[StatType.StartingMana] = _stats.StartingMana;
        _baseStats[StatType.CriticalChance] = _stats.CriticalChance;
        _baseStats[StatType.CriticalMultiplier] = _stats.CriticalMultiplier;
        _baseStats[StatType.AmplificationMultiplier] = _stats.AmplificationMultiplier;
        _baseStats[StatType.BloodSuckingMultiplier] = _stats.BloodSuckingMultiplier;
        
        _needsRecalculation = true;
        RefreshAllStats();
    }
    
    /// <summary>
    /// 添加修改器
    /// </summary>
    /// <param name="statType">目标属性类型</param>
    /// <param name="modifier">修改器</param>
    /// <param name="behavior">同一来源的处理行为</param>
    public void AddModifier(StatType statType, StatModifier modifier, ModifierSourceBehavior behavior = ModifierSourceBehavior.Stack)
    {
        if (modifier == null) return;
        
        // 确保修改器列表存在
        if (!_modifiers.ContainsKey(statType))
        {
            _modifiers[statType] = new List<StatModifier>();
        }
        
        var modifiers = _modifiers[statType];
        bool hasSource = !string.IsNullOrEmpty(modifier.Source);
        
        // 处理同一来源的旧修改器
        if (hasSource)
        {
            var oldModifiers = modifiers.Where(m => m.Source == modifier.Source).ToList();
            
            switch (behavior)
            {
                case ModifierSourceBehavior.Overwrite:
                    // 覆盖：移除所有同来源旧修改器
                    foreach (var oldMod in oldModifiers)
                    {
                        modifiers.Remove(oldMod);
                    }
                    break;
                    
                case ModifierSourceBehavior.RefreshDuration:
                    // 刷新持续时间：更新旧修改器的持续时间
                    if (oldModifiers.Count > 0)
                    {
                        foreach (var oldMod in oldModifiers)
                        {
                            oldMod.Duration = modifier.Duration;
                        }
                        modifiers.Sort((a, b) => a.Priority.CompareTo(b.Priority));
                        UpdateStat(statType);
                        return; // 不添加新修改器
                    }
                    break;
                    
                case ModifierSourceBehavior.Stack:
                    // 叠加：保留旧修改器，添加新修改器
                    break;
            }
        }
        
        // 添加新修改器
        modifiers.Add(modifier);
        
        // 按优先级排序
        modifiers.Sort((a, b) => a.Priority.CompareTo(b.Priority));
        
        // 更新属性值
        UpdateStat(statType);
    }
    
    /// <summary>
    /// 移除修改器
    /// </summary>
    public void RemoveModifier(StatType statType, StatModifier modifier)
    {
        if (_modifiers.ContainsKey(statType) && _modifiers[statType].Contains(modifier))
        {
            _modifiers[statType].Remove(modifier);
            UpdateStat(statType);
        }
    }
    
    /// <summary>
    /// 根据来源移除修改器
    /// </summary>
    public void RemoveModifiersBySource(StatType statType, string source)
    {
        if (_modifiers.TryGetValue(statType, out var modifiers))
        {
            var toRemove = modifiers.Where(m => m.Source == source).ToList();
            foreach (var modifier in toRemove)
            {
                modifiers.Remove(modifier);
            }
            UpdateStat(statType);
        }
    }
    
    /// <summary>
    /// 移除所有修改器
    /// </summary>
    public void ClearAllModifiers()
    {
        _modifiers.Clear();
        RefreshAllStats();
    }
    
    /// <summary>
    /// 移除指定来源的所有修改器（跨所有属性）
    /// </summary>
    public void RemoveAllModifiersBySource(string source)
    {
        bool needsUpdate = false;
        foreach (var kvp in _modifiers.ToList())
        {
            var toRemove = kvp.Value.Where(m => m.Source == source).ToList();
            if (toRemove.Count > 0)
            {
                foreach (var modifier in toRemove)
                {
                    kvp.Value.Remove(modifier);
                }
                needsUpdate = true;
            }
        }
        
        if (needsUpdate)
        {
            RefreshAllStats();
        }
    }
    
    /// <summary>
    /// 更新所有修改器的持续时间
    /// </summary>
    public void UpdateModifiers(float deltaTime)
    {
        bool needsUpdate = false;
        
        foreach (var kvp in _modifiers.ToList())
        {
            for (int i = kvp.Value.Count - 1; i >= 0; i--)
            {
                var modifier = kvp.Value[i];
                modifier.UpdateDuration(deltaTime);
                
                if (modifier.IsExpired)
                {
                    kvp.Value.RemoveAt(i);
                    needsUpdate = true;
                }
            }
        }
        
        if (needsUpdate)
        {
            RefreshAllStats();
        }
    }
    
    /// <summary>
    /// 更新单个属性值
    /// </summary>
    private void UpdateStat(StatType statType)
    {
        if (!_baseStats.ContainsKey(statType)) return;
        
        float baseValue = _baseStats[statType];
        float finalValue = baseValue;
        
        // 如果没有修改器，使用基础值
        if (!_modifiers.ContainsKey(statType) || _modifiers[statType].Count == 0)
        {
            _currentStats[statType] = finalValue;
            ApplyToStats(statType, finalValue);
            return;
        }
        
        // 根据属性类型使用不同的计算公式
        finalValue = CalculateFinalValue(statType, baseValue);
        
        // 更新缓存
        _currentStats[statType] = finalValue;
        
        // 应用到ChessStats
        ApplyToStats(statType, finalValue);
    }
    
    /// <summary>
    /// 计算最终属性值
    /// </summary>
    private float CalculateFinalValue(StatType statType, float baseValue)
    {
        var modifiers = _modifiers[statType];
        
        // 根据属性类型选择计算公式
        switch (statType)
        {
            // 使用公式1的属性：（base + a1 + a2 + ...) * (1 + (m1 + m2 + ...))
            case StatType.MaxHealth:
            case StatType.PhysicalAttack:
            case StatType.MagicPower:
            case StatType.PhysicalArmor:
            case StatType.MagicResist:
            case StatType.AttackRange:
            case StatType.MaxMana:
            case StatType.StartingMana:
            case StatType.CriticalMultiplier:
            case StatType.AmplificationMultiplier:
            case StatType.CriticalChance:
            case StatType.BloodSuckingMultiplier:
                return CalculateFormula1(baseValue, modifiers);
            
            // 使用公式2的属性：（base + a1 + a2 + ...) + base * (m1 + m2 + ...)
            case StatType.AttackSpeed:
            case StatType.MoveSpeed:
                return CalculateFormula2(baseValue, modifiers);
            
            // 使用公式3的属性：1 - (1 - x1) * (1 - x2) * ...
            case StatType.Reduction:
                return CalculateFormula3(baseValue, modifiers);
            
            default:
                return baseValue;
        }
    }
    
    /// <summary>
    /// 公式1：（base + a1 + a2 + ...) * (1 + (m1 + m2 + ...))
    /// 先应用所有加法修改器，再应用乘法修改器
    /// </summary>
    private float CalculateFormula1(float baseValue, List<StatModifier> modifiers)
    {
        float additiveResult = baseValue;
        
        // 先应用所有加法修改器
        foreach (var modifier in modifiers.Where(m => m.Type == ModifierType.Additive))
        {
            additiveResult = modifier.Apply(baseValue, additiveResult);
        }
        
        float finalValue = additiveResult;
        
        // 再应用所有乘法修改器
        float multiplicativeSum = 0f;
        foreach (var modifier in modifiers.Where(m => m.Type == ModifierType.Multiplicative))
        {
            multiplicativeSum += (modifier.Value - 1f); // 转换为增量形式
        }
        
        if (multiplicativeSum != 0f)
        {
            finalValue = additiveResult * (1f + multiplicativeSum);
        }
        
        // 最后应用覆盖修改器（优先级最高）
        var overrideModifier = modifiers.FirstOrDefault(m => m.Type == ModifierType.Override);
        if (overrideModifier != null)
        {
            finalValue = overrideModifier.Apply(baseValue, finalValue);
        }
        
        return finalValue;
    }
    
    /// <summary>
    /// 公式2：（base + a1 + a2 + ...) + base * (m1 + m2 + ...)
    /// </summary>
    private float CalculateFormula2(float baseValue, List<StatModifier> modifiers)
    {
        float additiveResult = baseValue;
        
        // 先应用所有加法修改器
        foreach (var modifier in modifiers.Where(m => m.Type == ModifierType.Additive))
        {
            additiveResult = modifier.Apply(baseValue, additiveResult);
        }
        
        float finalValue = additiveResult;
        
        // 再应用所有乘法修改器（基于基础值）
        float multiplicativeSum = 0f;
        foreach (var modifier in modifiers.Where(m => m.Type == ModifierType.Multiplicative))
        {
            multiplicativeSum += (modifier.Value - 1f);
        }
        
        if (multiplicativeSum != 0f)
        {
            finalValue += baseValue * multiplicativeSum;
        }
        
        // 最后应用覆盖修改器
        var overrideModifier = modifiers.FirstOrDefault(m => m.Type == ModifierType.Override);
        if (overrideModifier != null)
        {
            finalValue = overrideModifier.Apply(baseValue, finalValue);
        }
        
        return finalValue;
    }
    
    /// <summary>
    /// 公式3：1 - (1 - base) * (1 - m1) * (1 - m2) * ...
    /// 用于百分比属性（如伤害减免、暴击几率等）
    /// </summary>
    private float CalculateFormula3(float baseValue, List<StatModifier> modifiers)
    {
        float result = 1f - baseValue;
        
        // 应用所有加法修改器
        foreach (var modifier in modifiers.Where(m => m.Type == ModifierType.Additive))
        {
            result *= (1f - modifier.Value);
        }
        
        // 应用所有乘法修改器
        foreach (var modifier in modifiers.Where(m => m.Type == ModifierType.Multiplicative))
        {
            result *= modifier.Value;
        }
        
        float finalValue = 1f - result;
        
        // 最后应用覆盖修改器
        var overrideModifier = modifiers.FirstOrDefault(m => m.Type == ModifierType.Override);
        if (overrideModifier != null)
        {
            finalValue = overrideModifier.Apply(baseValue, finalValue);
        }
        
        return finalValue;
    }
    
    /// <summary>
    /// 应用到ChessStats
    /// </summary>
    private void ApplyToStats(StatType statType, float value)
    {
        if (_stats == null) return;
        
        switch (statType)
        {
            case StatType.MaxHealth:
                float oldMaxHealth = _stats.MaxHealth;
                _stats.MaxHealth = Mathf.Max(1f, value);
                // 按比例调整当前生命值
                if (oldMaxHealth > 0)
                {
                    float ratio = _stats.CurrentHealth / oldMaxHealth;
                    _stats.CurrentHealth = Mathf.Clamp(_stats.MaxHealth * ratio, 1f, _stats.MaxHealth);
                }
                break;
                
            case StatType.PhysicalAttack:
                _stats.PhysicalAttack = Mathf.Max(0f, value);
                break;
                
            case StatType.MagicPower:
                _stats.MagicPower = Mathf.Max(0f, value);
                break;
                
            case StatType.PhysicalArmor:
                _stats.PhysicalArmor = Mathf.Max(0f, value);
                break;
                
            case StatType.MagicResist:
                _stats.MagicResist = Mathf.Max(0f, value);
                break;
                
            case StatType.Reduction:
                _stats.Reduction = Mathf.Clamp01(value);
                break;
                
            case StatType.AttackSpeed:
                _stats.AttackSpeed = Mathf.Clamp(value, 0.1f, 10f);
                break;
                
            case StatType.MoveSpeed:
                _stats.MoveSpeed = Mathf.Clamp(value, 0.1f, 10f);
                // 更新NavMeshAgent速度
                if (_chessPiece != null && _chessPiece.NavMeshAgent != null)
                {
                    _chessPiece.NavMeshAgent.speed = _stats.MoveSpeed;
                }
                break;
                
            case StatType.AttackRange:
                _stats.AttackRange = Mathf.Max(0f, value);
                break;
                
            case StatType.MaxMana:
                _stats.MaxMana = Mathf.Max(0f, value);
                break;
                
            case StatType.StartingMana:
                _stats.StartingMana = Mathf.Max(0f, value);
                break;
                
            case StatType.CriticalChance:
                _stats.CriticalChance = Mathf.Clamp01(value);
                break;
                
            case StatType.CriticalMultiplier:
                _stats.CriticalMultiplier = Mathf.Max(1f, value);
                break;
                
            case StatType.AmplificationMultiplier:
                _stats.AmplificationMultiplier = Mathf.Max(0f, value);
                break;
                
            case StatType.BloodSuckingMultiplier:
                _stats.BloodSuckingMultiplier = Mathf.Clamp01(value);
                break;
        }
    }
    
    /// <summary>
    /// 刷新所有属性值
    /// </summary>
    public void RefreshAllStats()
    {
        foreach (var statType in _baseStats.Keys)
        {
            UpdateStat(statType);
        }
    }
    
    /// <summary>
    /// 获取当前属性值（带修改器效果）
    /// </summary>
    public float GetCurrentStat(StatType statType)
    {
        if (_needsRecalculation)
        {
            RefreshAllStats();
            _needsRecalculation = false;
        }
        
        return _currentStats.ContainsKey(statType) ? _currentStats[statType] : _baseStats[statType];
    }
    
    /// <summary>
    /// 获取基础属性值
    /// </summary>
    public float GetBaseStat(StatType statType)
    {
        return _baseStats.ContainsKey(statType) ? _baseStats[statType] : 0f;
    }
    
    /// <summary>
    /// 获取指定属性的所有修改器
    /// </summary>
    public List<StatModifier> GetModifiers(StatType statType)
    {
        return _modifiers.ContainsKey(statType) 
            ? new List<StatModifier>(_modifiers[statType]) 
            : new List<StatModifier>();
    }
    
    /// <summary>
    /// 获取指定来源的所有修改器
    /// </summary>
    public Dictionary<StatType, List<StatModifier>> GetModifiersBySource(string source)
    {
        var result = new Dictionary<StatType, List<StatModifier>>();
        
        foreach (var kvp in _modifiers)
        {
            var modifiers = kvp.Value.Where(m => m.Source == source).ToList();
            if (modifiers.Count > 0)
            {
                result[kvp.Key] = modifiers;
            }
        }
        
        return result;
    }
}
