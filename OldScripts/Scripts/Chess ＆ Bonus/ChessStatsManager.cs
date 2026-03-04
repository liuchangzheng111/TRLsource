using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.Purchasing.Extension;

public enum StatType
{
    Health,
    Damage,
    Defense,
    SpellPower,
    Reduction,
    AttackSpeed,
    MoveSpeed,
    CriticalChance,
    CriticalDamage,
    StealHP,
    DamageIncrease,
    AttackRange
}

/// <summary>
/// 属性修饰器基类
/// </summary>
public abstract class StatModifier 
{
    public float value;           //修饰值
    public float time;            //持续时间
    public float priority;        //优先级（决定应用顺序）
    public bool isMultiplicative; //是否为乘法修饰（否则为加法）
    public string source;         //修改来源

    public StatModifier(float value, float time, float priority, bool isMultiplicative, string source = "")
    {
        this.value = value;
        this.time = time;
        this.priority = priority;
        this.isMultiplicative = isMultiplicative;
        this.source = source;
    }

    //应用修饰器到属性值
    public abstract float Apply(float baseValue, float currentValue);
}

/// <summary>
/// 加法属性修饰器
/// </summary>
public class AdditiveModifier : StatModifier
{
    public AdditiveModifier(float value, float time, float priority = 0, string source = "")
        : base(value, time, priority, false, source) { }

    public override float Apply(float baseValue, float currentValue)
    {
        return currentValue + value;
    }
}

/// <summary>
/// 乘法属性修饰器
/// </summary>
public class MultiplicativeModifier : StatModifier
{
    public MultiplicativeModifier(float value, float time, float priority = 0, string source = "")
        : base(value, time, priority, true, source) { }

    public override float Apply(float baseValue, float currentValue)
    {
        return currentValue * value;
    }
}

/// <summary>
/// 集中管理棋子的大部分属性及其修饰器
/// </summary>
public class ChessStatsManager
{
    public ChessController Chess;

    private Dictionary<StatType, List<StatModifier>> statModifiers = new Dictionary<StatType, List<StatModifier>>();
    
    //存储基础值（独立于修饰器）
    private Dictionary<StatType, float> baseStats = new Dictionary<StatType, float>();

    //存储当前值（用于避免重复计算）
    private Dictionary<StatType, float> currentStats = new Dictionary<StatType, float>();

    public ChessStatsManager(ChessController Chess)
    {
        this.Chess = Chess;
        InitializeBaseStats();
        InitializeCurrentStats();
    }

    /// <summary>
    /// 初始化基础值
    /// </summary>
    private void InitializeBaseStats()
    {
        baseStats[StatType.Health] = Chess.maxHealth;
        baseStats[StatType.Damage] = Chess.currentDamage;
        baseStats[StatType.Defense] = Chess.defense;
        baseStats[StatType.SpellPower] = Chess.spellPower;
        baseStats[StatType.AttackRange] = Chess.attackRange;
        baseStats[StatType.Reduction] = Chess.reduction;
        baseStats[StatType.AttackSpeed] = Chess.attackSpeed;
        baseStats[StatType.MoveSpeed] = Chess.moveSpeed;
        baseStats[StatType.CriticalChance] = Chess.criticalChance;
        baseStats[StatType.CriticalDamage] = Chess.criticalDamage;
        baseStats[StatType.StealHP] = Chess.stealHP;
        baseStats[StatType.DamageIncrease] = Chess.damageIncrease;
    }

    /// <summary>
    /// 初始化当前值
    /// </summary>
    private void InitializeCurrentStats()
    {
        foreach (var stat in baseStats)
        {
            currentStats[stat.Key] = stat.Value;
        }
    }

    /// <summary>
    /// 添加修饰器（支持相同来源的覆盖/叠加/刷新）
    /// </summary>
    /// <param name="statName">目标属性类型</param>
    /// <param name="modifier">新修饰器实例</param>
    /// <param name="behavior">同一来源修饰器的处理行为（默认叠加）</param>
    public void AddModifier(StatType statName, StatModifier modifier, ModifierSourceBehavior behavior = ModifierSourceBehavior.Stack)
    {
        //1.确保目标属性的修饰器列表存在
        if (!statModifiers.ContainsKey(statName))
            statModifiers[statName] = new List<StatModifier>();

        var targetModifiers = statModifiers[statName];
        bool hasOldModifier = !string.IsNullOrEmpty(modifier.source); // 来源为空时，不处理覆盖/刷新

        //2.处理同一来源的旧修饰器（根据行为规则）
        if (hasOldModifier)
        {
            //查找所有同来源的旧修饰器（来源字段完全匹配）
            var oldModifiers = targetModifiers.Where(m => m.source == modifier.source).ToList();

            switch (behavior)
            {
                case ModifierSourceBehavior.Overwrite:
                    //覆盖：移除所有同来源旧修饰器（确保仅保留新修饰器）
                    foreach (var oldMod in oldModifiers)
                    {
                        targetModifiers.Remove(oldMod);
                    }
                    break;

                case ModifierSourceBehavior.RefreshDuration:
                    //刷新持续时间：更新旧修饰器的时间（数值/优先级不变），不添加新修饰器
                    if (oldModifiers.Count > 0)
                    {
                        foreach (var oldMod in oldModifiers)
                        {
                            oldMod.time = modifier.time; //仅刷新持续时间                                                        
                        }
                        //刷新后直接排序+更新属性，无需添加新修饰器
                        targetModifiers.Sort((a, b) => a.priority.CompareTo(b.priority));
                        UpdateStat(statName);
                        return; //退出函数，避免重复添加
                    }
                    break;

                case ModifierSourceBehavior.Stack:
                    //叠加：不处理旧修饰器，直接保留并新增（多实例共存）
                    break;
            }
        }

        //3.添加新修饰器（覆盖/刷新场景已处理旧的，叠加场景直接新增）
        targetModifiers.Add(modifier);

        //4.按优先级排序（确保修饰器应用顺序正确）
        targetModifiers.Sort((a, b) => a.priority.CompareTo(b.priority));

        //5.更新属性值（同步到ChessController）
        UpdateStat(statName);
    }

    /// <summary>
    /// 移除修饰器
    /// </summary>
    /// <param name="statName"></param>
    /// <param name="modifier"></param>
    public void RemoveModifier(StatType statName, StatModifier modifier)
    {
        if (statModifiers.ContainsKey(statName) && statModifiers[statName].Contains(modifier))
        {
            statModifiers[statName].Remove(modifier);

            //更新属性值
            UpdateStat(statName);
        }
    }

    /// <summary>
    /// 移除所有修饰器
    /// </summary>
    public void ClearModifier()
    {
        statModifiers.Clear();
        RefreshAllStats();
    }

    /// <summary>
    /// 更新所有修饰器的持续时间
    /// </summary>
    public void UpdateModifiers()
    {
        float deltaTime = Time.deltaTime;
        bool needsUpdate = false;

        foreach (var kvp in statModifiers.ToList())
        {
            for (int i = kvp.Value.Count - 1; i >= 0; i--)
            {
                var modifier = kvp.Value[i];
                modifier.time -= deltaTime;

                if (modifier.time <= 0)
                {
                    kvp.Value.RemoveAt(i);
                    needsUpdate = true;
                }
            }

            if (needsUpdate)
            {
                UpdateStat(kvp.Key);
                needsUpdate = false;
            }
        }
    }

    /// <summary>
    /// 计算最终属性值
    /// </summary>
    /// <param name="statName"></param>
    private void UpdateStat(StatType statName)
    {
        float baseValue = baseStats[statName];
        float finalValue = baseValue;

        // 如果该属性没有修饰器，则使用基础值
        if (!statModifiers.ContainsKey(statName) || statModifiers[statName].Count == 0)
        {
            currentStats[statName] = finalValue;
            SetFinalValue(statName, finalValue);
            return;
        }

        switch (statName) {
            case StatType.CriticalChance:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.CriticalDamage:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.StealHP:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.DamageIncrease:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.Health:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.Damage:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.SpellPower:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.AttackRange:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.Defense:
                finalValue = IncreaseFun1(baseValue, statName);
                break;

            case StatType.Reduction:
                finalValue = IncreaseFun3(baseValue, statName);
                break;

            case StatType.MoveSpeed:
                finalValue = IncreaseFun2(baseValue, statName);
                break;

            case StatType.AttackSpeed:
                finalValue = IncreaseFun2(baseValue, statName);
                break;
            default: return;
        }

        //更新到ChessController
        currentStats[statName] = finalValue;

        SetFinalValue(statName, finalValue);
    }

    #region 增益公式
    /// <summary>
    /// 公式1：（base + a1 + a2 +...) * (1 + (m1 + m2 + ...))
    /// </summary>
    /// <param name="baseValue"></param>
    /// <returns></returns>
    private float IncreaseFun1(float baseValue, StatType statName)
    {
        float AddResult = baseValue;

        //先应用所有加法修饰器
        foreach (var modifier in statModifiers[statName].Where(m => !m.isMultiplicative))
        {
            AddResult = modifier.Apply(baseValue, AddResult);
        }

        float finalValue = AddResult;

        //再根据公式应用所有乘法修饰器
        foreach (var modifier in statModifiers[statName].Where(m => m.isMultiplicative))
        {
            finalValue += modifier.Apply(baseValue, AddResult);
        }

        return finalValue;
    }

    /// <summary>
    /// 公式2：（base + a1 + a2 +...) + base * (m1 + m2 + ...)
    /// </summary>
    /// <param name="baseValue"></param>
    /// <returns></returns>
    private float IncreaseFun2(float baseValue, StatType statName)
    {
        float AddResult = baseValue;

        //先应用所有加法修饰器
        foreach (var modifier in statModifiers[statName].Where(m => !m.isMultiplicative))
        {
            AddResult = modifier.Apply(baseValue, AddResult);
        }

        float finalValue = AddResult;

        //再根据公式应用所有乘法修饰器
        foreach (var modifier in statModifiers[statName].Where(m => m.isMultiplicative))
        {
            finalValue += modifier.Apply(baseValue, baseValue);
        }

        return finalValue;
    }

    /// <summary>
    /// 公式3：1 - (1 - x1) * (1 - x2) * ... 
    /// </summary>
    /// <param name="baseValue"></param>
    /// <returns></returns>
    private float IncreaseFun3(float baseValue, StatType statName)
    {
        float MulResult = 1;

        foreach (var modifier in statModifiers[statName].Where(m => !m.isMultiplicative))
        {
            MulResult *= (1 - modifier.value);
        }

        float finalValue = 1;

        return finalValue - MulResult;
    }
    #endregion

    /// <summary>
    /// 设置最终属性值
    /// </summary>
    /// <param name="statName"></param>
    /// <param name="value"></param>
    private void SetFinalValue(StatType statName, float value)
    {
        switch (statName)
        {
            case StatType.Health:
               
                float oldMaxHealth = Chess.maxHealth; //最大生命值更新时，当前生命值按比例保留（避免瞬间满血/超上限）

                Chess.maxHealth = Mathf.Max(1, value); //最大生命值至少为1（避免死亡后无法恢复）
                                                         
                float healthRatio = oldMaxHealth > 0 ? Chess.currentHealth / oldMaxHealth : 0f; //计算当前生命值比例

                Chess.currentHealth = Mathf.Clamp(Chess.maxHealth * healthRatio, 1, Chess.maxHealth);
               
                break;

            case StatType.Damage: 

                Chess.currentDamage = Mathf.Max(0, value); break;

            case StatType.Defense: 
                
                Chess.defense = Mathf.Max(0, value); break;

            case StatType.SpellPower: 
                
                Chess.spellPower = Mathf.Max(0, value); break;

            case StatType.AttackRange: 
                
                Chess.attackRange = Mathf.Clamp(value, 2f, float.MaxValue); break;

            case StatType.Reduction:

                Chess.reduction = Mathf.Clamp01(value); break;

            case StatType.AttackSpeed:

                Chess.attackSpeed = Mathf.Clamp(value, 0.1f, 5); break;

            case StatType.MoveSpeed:

                Chess.moveSpeed = Mathf.Clamp(value, 0.1f, 4); break;

            case StatType.CriticalChance:

                Chess.criticalChance = Mathf.Clamp01(value); break;

            case StatType.CriticalDamage: 
                
                Chess.criticalDamage = Mathf.Max(1, value); break;

            case StatType.StealHP:  

                Chess.stealHP = Mathf.Clamp01(value); break;

            case StatType.DamageIncrease: 
                
                Chess.damageIncrease = Mathf.Max(0, value); break;

        }
    }

    /// <summary>
    /// 获取当前属性值（带修饰器效果）
    /// </summary>
    public float GetCurrentStat(StatType statType)
    {
        return currentStats.ContainsKey(statType) ? currentStats[statType] : baseStats[statType];
    }

    /// <summary>
    /// 获取基础属性值
    /// </summary>
    /// <returns></returns>
    public Dictionary<StatType, float> GetBaseStat()
    {
        return baseStats;
    }

    /// <summary>
    /// 根据特定属性类型和来源，删除所有匹配的属性修饰器
    /// </summary>
    /// <param name="statType">目标属性类型</param>
    /// <param name="source">要匹配的修饰器来源</param>
    public void RemoveModifiersBySource(StatType statType, string source)
    {
        //检查当前属性类型是否存在修饰器列表，避免键不存在异常
        if (statModifiers.TryGetValue(statType, out var modifiers))
        {
            //先收集所有需要删除的修饰器（避免遍历中修改集合）
            var toRemove = modifiers.Where(m => m.source == source).ToList();

            //批量删除
            foreach (var modifier in toRemove)
            {
                modifiers.Remove(modifier);
            }

            //删除后更新属性值，确保数据同步
            UpdateStat(statType);
        }
    }

    /// <summary>
    /// 还原为基础属性
    /// </summary>
    public void ReturnBaseStat()
    {
        Chess.maxHealth = baseStats[StatType.Health];
        Chess.currentDamage = baseStats[StatType.Damage];
        Chess.defense = baseStats[StatType.Defense];
        Chess.spellPower = baseStats[StatType.SpellPower];
        Chess.attackRange = baseStats[StatType.AttackRange];
        Chess.reduction = baseStats[StatType.Reduction];
        Chess.attackSpeed = baseStats[StatType.AttackSpeed];
        Chess.moveSpeed = baseStats[StatType.MoveSpeed];
        Chess.criticalChance = baseStats[StatType.CriticalChance];
        Chess.criticalDamage = baseStats[StatType.CriticalDamage];
        Chess.stealHP = baseStats[StatType.StealHP];
        Chess.damageIncrease = baseStats[StatType.DamageIncrease];
    }

    /// <summary>
    /// 刷新所有属性值
    /// </summary>
    public void RefreshAllStats()
    {
        foreach (var statType in baseStats.Keys)
        {
            UpdateStat(statType); // 重新计算每个属性的值
        }
    }

    /// <summary>
    /// 同一来源修饰器的处理行为（用于AddModifier时控制逻辑）
    /// </summary>
    public enum ModifierSourceBehavior
    {
        /// <summary>叠加（默认）：保留旧修饰器，新增新修饰器（多实例共存）</summary>
        Stack,
        /// <summary>覆盖：移除所有同来源旧修饰器，仅保留新修饰器（单实例更新）</summary>
        Overwrite,
        /// <summary>刷新持续时间：保留旧修饰器，但更新其持续时间为新修饰器的时间（数值不变）</summary>
        RefreshDuration
    }
}