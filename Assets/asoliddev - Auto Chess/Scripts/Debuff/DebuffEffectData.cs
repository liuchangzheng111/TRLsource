using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Debuff效果数据（序列化数据）
/// </summary>
[System.Serializable]
public class DebuffEffectData
{
    [Header("效果类型")]
    [Tooltip("效果类型")]
    public DebuffEffectType effectType;
    
    [Header("效果参数")]
    [Tooltip("效果数值（根据effectType不同含义不同）")]
    public float value;
    
    [Tooltip("是否为百分比效果（true=百分比，false=固定值）")]
    public bool isPercentage = false;
    
    [Tooltip("效果间隔时间（秒，用于持续效果，0表示立即生效）")]
    public float interval = 0f;
    
    [Header("条件")]
    [Tooltip("触发条件（可选）")]
    public DebuffTriggerCondition triggerCondition = DebuffTriggerCondition.Always;
}
