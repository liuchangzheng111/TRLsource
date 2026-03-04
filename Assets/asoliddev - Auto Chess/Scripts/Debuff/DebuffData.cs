using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Debuff数据 - ScriptableObject定义
/// </summary>
[CreateAssetMenu(fileName = "NewDebuff", menuName = "AutoChess/Debuff", order = 3)]
public class DebuffData : ScriptableObject
{
    [Header("基础信息")]
    [Tooltip("Debuff显示名称")]
    public string displayName = "Debuff名称";
    
    [Tooltip("Debuff图标")]
    public Sprite icon;
    
    [Tooltip("Debuff描述")]
    [TextArea(2, 4)]
    public string description;
    
    [Header("持续时间配置")]
    [Tooltip("基础持续时间（秒）")]
    public float baseDuration = 5f;
    
    [Tooltip("是否可叠加（相同Debuff可叠加层数）")]
    public bool canStack = false;
    
    [Tooltip("最大叠加层数（如果canStack为true）")]
    public int maxStackCount = 1;
    
    [Tooltip("叠加时刷新持续时间（true=刷新，false=叠加时间）")]
    public bool refreshOnStack = true;
    
    [Header("Debuff类型")]
    [Tooltip("Debuff类型标识（用于免疫系统）")]
    public DebuffType debuffType;
    
    [Tooltip("Debuff等级（1-3，用于高级Debuff替换低级）")]
    public int debuffLevel = 1;
    
    [Header("效果配置")]
    [Tooltip("Debuff效果数据列表")]
    public List<DebuffEffectData> effects = new List<DebuffEffectData>();
    
    [Header("视觉效果")]
    [Tooltip("Debuff特效预制件（可选）")]
    public GameObject effectPrefab;
    
    [Tooltip("Debuff颜色（用于UI显示）")]
    public Color debuffColor = Color.red;
}
