using System;

/// <summary>
/// 生命值变化事件参数
/// </summary>
public class HealthChangedEventArgs : EventArgs
{
    public float OldValue { get; }
    public float NewValue { get; }
    public float Delta { get; }
    public Action ChangeType { get; }
    public object Source { get; }
    
    public HealthChangedEventArgs(float oldValue, float newValue, float delta, 
                                 Action changeType, object source)
    {
        OldValue = oldValue;
        NewValue = newValue;
        Delta = delta;
        ChangeType = changeType;
        Source = source;
    }
}

/// <summary>
/// 生命值阈值事件参数
/// </summary>
public class HealthThresholdEventArgs : EventArgs
{
    public float Threshold { get; }      // 阈值百分比
    public bool IsBelow { get; }         // 是否低于阈值
    public float CurrentPercent { get; }  // 当前生命值百分比
    
    public HealthThresholdEventArgs(float threshold, bool isBelow, float currentPercent)
    {
        Threshold = threshold;
        IsBelow = isBelow;
        CurrentPercent = currentPercent;
    }
}

