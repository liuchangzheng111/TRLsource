using System;

/// <summary>
/// 修改器来源行为 - 控制同一来源的修改器如何处理
/// </summary>
public enum ModifierSourceBehavior
{
    /// <summary>
    /// 叠加（默认）：保留旧修改器，新增新修改器（多实例共存）
    /// </summary>
    Stack,
    
    /// <summary>
    /// 覆盖：移除所有同来源旧修改器，仅保留新修改器（单实例更新）
    /// </summary>
    Overwrite,
    
    /// <summary>
    /// 刷新持续时间：保留旧修改器，但更新其持续时间为新修改器的时间（数值不变）
    /// </summary>
    RefreshDuration
}

/// <summary>
/// 修改器类型
/// </summary>
public enum ModifierType
{
    Additive,       // 加法修改器
    Multiplicative, // 乘法修改器
    Override        // 覆盖修改器（直接设置值）
}

/// <summary>
/// 属性修改器基类 - 所有修改器的基础类
/// </summary>
public abstract class StatModifier
{
    /// <summary>
    /// 修改值
    /// </summary>
    public float Value { get; protected set; }
    
    /// <summary>
    /// 持续时间（秒），-1表示永久
    /// </summary>
    public float Duration { get; set; }
    
    /// <summary>
    /// 优先级（决定应用顺序，数值越小越先应用）
    /// </summary>
    public float Priority { get; protected set; }
    
    /// <summary>
    /// 修改器类型
    /// </summary>
    public ModifierType Type { get; protected set; }
    
    /// <summary>
    /// 修改来源（用于追踪和移除）
    /// </summary>
    public string Source { get; protected set; }
    
    /// <summary>
    /// 修改器ID（用于唯一标识）
    /// </summary>
    public Guid Id { get; protected set; }
    
    /// <summary>
    /// 是否已过期
    /// </summary>
    public bool IsExpired => Duration >= 0 && Duration <= 0;
    
    protected StatModifier(float value, float duration, float priority, ModifierType type, string source = "")
    {
        Value = value;
        Duration = duration;
        Priority = priority;
        Type = type;
        Source = source;
        Id = Guid.NewGuid();
    }
    
    /// <summary>
    /// 应用修改器到属性值
    /// </summary>
    /// <param name="baseValue">基础值</param>
    /// <param name="currentValue">当前值</param>
    /// <returns>修改后的值</returns>
    public abstract float Apply(float baseValue, float currentValue);
    
    /// <summary>
    /// 更新持续时间
    /// </summary>
    /// <param name="deltaTime">时间增量</param>
    public void UpdateDuration(float deltaTime)
    {
        if (Duration > 0)
        {
            Duration -= deltaTime;
        }
    }
    
    /// <summary>
    /// 创建修改器的副本
    /// </summary>
    public abstract StatModifier Clone();
}

/// <summary>
/// 加法修改器 - 在基础值上增加固定值
/// </summary>
public class AdditiveModifier : StatModifier
{
    public AdditiveModifier(float value, float duration = -1f, float priority = 0f, string source = "")
        : base(value, duration, priority, ModifierType.Additive, source)
    {
    }
    
    public override float Apply(float baseValue, float currentValue)
    {
        return currentValue + Value;
    }
    
    public override StatModifier Clone()
    {
        return new AdditiveModifier(Value, Duration, Priority, Source) { Id = this.Id };
    }
}

/// <summary>
/// 乘法修改器 - 在基础值上乘以倍数
/// </summary>
public class MultiplicativeModifier : StatModifier
{
    public MultiplicativeModifier(float multiplier, float duration = -1f, float priority = 0f, string source = "")
        : base(multiplier, duration, priority, ModifierType.Multiplicative, source)
    {
    }
    
    public override float Apply(float baseValue, float currentValue)
    {
        return currentValue * Value;
    }
    
    public override StatModifier Clone()
    {
        return new MultiplicativeModifier(Value, Duration, Priority, Source) { Id = this.Id };
    }
}

/// <summary>
/// 覆盖修改器 - 直接设置属性值（优先级最高）
/// </summary>
public class OverrideModifier : StatModifier
{
    public OverrideModifier(float value, float duration = -1f, float priority = 0f, string source = "")
        : base(value, duration, priority, ModifierType.Override, source)
    {
    }
    
    public override float Apply(float baseValue, float currentValue)
    {
        return Value; // 直接返回设置的值
    }
    
    public override StatModifier Clone()
    {
        return new OverrideModifier(Value, Duration, Priority, Source) { Id = this.Id };
    }
}
