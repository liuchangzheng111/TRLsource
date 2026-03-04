using UnityEngine;

/// <summary>
/// 装备数据配置 - ScriptableObject
/// </summary>
[CreateAssetMenu(fileName = "NewEquipment", menuName = "AutoChess/Equipment Data")]
public class EquipmentData : ScriptableObject
{
    [Header("基础信息")]
    public string equipmentName;              // 装备名称
    [TextArea(2, 4)]
    public string description;                 // 装备描述
    public Sprite icon;                        // 装备图标
    
    [Header("装备品质")]
    public EquipmentQuality quality = EquipmentQuality.Normal;
    
    [Header("装备限制")]
    [Tooltip("是否唯一（同一棋子只能装备一个）")]
    public bool isUnique = false;
    
    [Tooltip("是否占用装备槽位（false表示不占槽位，如特殊装备）")]
    public bool takesSlot = true;
    
    [Header("属性加成（基础属性）")]
    [Tooltip("生命值加成")]
    public float healthBonus = 0f;
    
    [Tooltip("物理攻击力加成")]
    public float physicalAttackBonus = 0f;
    
    [Tooltip("魔法强度加成")]
    public float magicPowerBonus = 0f;
    
    [Tooltip("物理护甲加成")]
    public float physicalArmorBonus = 0f;
    
    [Tooltip("魔法抗性加成")]
    public float magicResistBonus = 0f;
    
    [Tooltip("伤害减免加成（0-1）")]
    [Range(0f, 1f)]
    public float reductionBonus = 0f;
    
    [Tooltip("攻击速度加成")]
    public float attackSpeedBonus = 0f;
    
    [Tooltip("移动速度加成")]
    public float moveSpeedBonus = 0f;
    
    [Tooltip("攻击范围加成")]
    public float attackRangeBonus = 0f;
    
    [Header("暴击和增幅")]
    [Tooltip("暴击几率加成（0-1）")]
    [Range(0f, 1f)]
    public float criticalChanceBonus = 0f;
    
    [Tooltip("暴击倍率加成")]
    public float criticalMultiplierBonus = 0f;
    
    [Tooltip("伤害增幅加成")]
    public float amplificationMultiplierBonus = 0f;
    
    [Header("法力值")]
    [Tooltip("最大法力值加成")]
    public float maxManaBonus = 0f;
    
    [Tooltip("初始法力值加成")]
    public float startingManaBonus = 0f;
    
    [Header("特殊效果")]
    [Tooltip("装备效果脚本名称（用于动态加载效果，可选）")]
    public string effectScriptName = "";
    
    [Tooltip("是否允许技能暴击")]
    public bool allowSkillCritical = false;
    
    [Tooltip("吸血倍率加成（0-1）")]
    [Range(0f, 1f)]
    public float bloodSuckingMultiplierBonus = 0f;
}
