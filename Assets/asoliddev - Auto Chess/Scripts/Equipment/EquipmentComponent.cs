using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 装备组件 - 管理棋子的装备
/// </summary>
[RequireComponent(typeof(ChessPiece))]
public class EquipmentComponent : MonoBehaviour
{
    private ChessPiece _chessPiece;
    private ChessStats _stats;
    
    // 装备槽位（最多3个）
    private const int MAX_EQUIPMENT_SLOTS = 3;
    private List<EquipmentData> _equippedItems = new List<EquipmentData>();
    
    // 不占槽位的装备（特殊装备）
    private List<EquipmentData> _specialEquipments = new List<EquipmentData>();
    
    // 属性
    public int EquippedCount => _equippedItems.Count;
    public int SpecialEquippedCount => _specialEquipments.Count;
    public List<EquipmentData> EquippedItems => new List<EquipmentData>(_equippedItems);
    public List<EquipmentData> SpecialEquipments => new List<EquipmentData>(_specialEquipments);
    
    private void Awake()
    {
        _chessPiece = GetComponent<ChessPiece>();
    }
    
    private void Start()
    {
        if (_chessPiece != null)
        {
            _stats = _chessPiece.Stats;
        }
    }
    
    /// <summary>
    /// 尝试装备物品
    /// </summary>
    /// <param name="equipmentData">装备数据</param>
    /// <returns>是否成功装备</returns>
    public bool TryEquip(EquipmentData equipmentData)
    {
        if (equipmentData == null)
        {
            Debug.LogWarning("EquipmentData is null!");
            return false;
        }

        // 只允许为自己的棋子装装备
        if(!_chessPiece.IsPlayerSide) return false;
        
        // 检查是否唯一且已装备
        if (equipmentData.isUnique && (IsEquipped(equipmentData) || IsSpecialEquipped(equipmentData)))
        {
            Debug.LogWarning($"Equipment {equipmentData.equipmentName} is unique and already equipped!");
            return false;
        }
        
        // 根据装备类型处理
        if (equipmentData.takesSlot)
        {
            // 常规装备，占用槽位
            if (_equippedItems.Count >= MAX_EQUIPMENT_SLOTS)
            {
                Debug.LogWarning($"Cannot equip {equipmentData.equipmentName}: Equipment slots are full!");
                return false;
            }
            
            _equippedItems.Add(equipmentData);
            
            // 应用装备效果（基础架构已就绪，效果应用已实现但可根据需求启用/禁用）
            ApplyEquipmentEffects(equipmentData);
            
            // 发布装备事件
            if (EventSystem.Instance != null)
            {
                EventSystem.Instance.Publish(GameEventType.EquipmentEquipped, new EquipmentEventData
                {
                    ChessPiece = _chessPiece,
                    EquipmentData = equipmentData
                });
            }
            
            return true;
        }
        else
        {
            // 特殊装备，不占槽位
            _specialEquipments.Add(equipmentData);
            
            // 应用装备效果（基础架构已就绪，效果应用已实现但可根据需求启用/禁用）
            ApplyEquipmentEffects(equipmentData);
            
            // 发布装备事件
            if (EventSystem.Instance != null)
            {
                EventSystem.Instance.Publish(GameEventType.EquipmentEquipped, new EquipmentEventData
                {
                    ChessPiece = _chessPiece,
                    EquipmentData = equipmentData
                });
            }
            
            return true;
        }
    }
    
    /// <summary>
    /// 卸下装备
    /// </summary>
    /// <param name="equipmentData">装备数据</param>
    /// <returns>是否成功卸下</returns>
    public bool Unequip(EquipmentData equipmentData)
    {
        if (equipmentData == null) return false;
        
        bool removed = false;
        
        // 从常规装备槽位移除
        if (_equippedItems.Remove(equipmentData))
        {
            removed = true;
        }
        
        // 从特殊装备列表移除
        if (_specialEquipments.Remove(equipmentData))
        {
            removed = true;
        }
        
        if (removed)
        {
            RemoveEquipmentEffects(equipmentData);
            
            // 发布卸下事件
            if (EventSystem.Instance != null)
            {
                EventSystem.Instance.Publish(GameEventType.EquipmentUnequipped, new EquipmentEventData
                {
                    ChessPiece = _chessPiece,
                    EquipmentData = equipmentData
                });
            }
        }
        
        return removed;
    }
    
    /// <summary>
    /// 检查是否已装备
    /// </summary>
    public bool IsEquipped(EquipmentData equipmentData)
    {
        return _equippedItems.Contains(equipmentData);
    }
    
    /// <summary>
    /// 检查是否已装备特殊装备
    /// </summary>
    public bool IsSpecialEquipped(EquipmentData equipmentData)
    {
        return _specialEquipments.Contains(equipmentData);
    }
    
    /// <summary>
    /// 应用装备效果
    /// </summary>
    private void ApplyEquipmentEffects(EquipmentData equipmentData)
    {
        if (_stats == null || equipmentData == null) return;
        
        // 应用基础属性加成
        ApplyBaseStats(equipmentData);
        
        // 应用特殊效果（如果有）
        ApplySpecialEffects(equipmentData);
    }
    
    /// <summary>
    /// 移除装备效果
    /// </summary>
    private void RemoveEquipmentEffects(EquipmentData equipmentData)
    {
        if (_stats == null || equipmentData == null) return;
        
        // 移除基础属性加成
        RemoveBaseStats(equipmentData);
        
        // 移除特殊效果（如果有）
        RemoveSpecialEffects(equipmentData);
    }
    
    /// <summary>
    /// 应用基础属性加成（使用修改器系统）
    /// </summary>
    private void ApplyBaseStats(EquipmentData equipmentData)
    {
        if (_chessPiece == null || _chessPiece.StatsModifierManager == null) return;
        
        var modifierManager = _chessPiece.StatsModifierManager;
        string source = $"Equipment_{equipmentData.equipmentName}";
        
        // 使用修改器系统添加属性加成
        if (equipmentData.healthBonus != 0)
            modifierManager.AddModifier(StatType.MaxHealth, 
                new AdditiveModifier(equipmentData.healthBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.physicalAttackBonus != 0)
            modifierManager.AddModifier(StatType.PhysicalAttack, 
                new AdditiveModifier(equipmentData.physicalAttackBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.magicPowerBonus != 0)
            modifierManager.AddModifier(StatType.MagicPower, 
                new AdditiveModifier(equipmentData.magicPowerBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.physicalArmorBonus != 0)
            modifierManager.AddModifier(StatType.PhysicalArmor, 
                new AdditiveModifier(equipmentData.physicalArmorBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.magicResistBonus != 0)
            modifierManager.AddModifier(StatType.MagicResist, 
                new AdditiveModifier(equipmentData.magicResistBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.reductionBonus != 0)
            modifierManager.AddModifier(StatType.Reduction, 
                new AdditiveModifier(equipmentData.reductionBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.attackSpeedBonus != 0)
            modifierManager.AddModifier(StatType.AttackSpeed, 
                new AdditiveModifier(equipmentData.attackSpeedBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.moveSpeedBonus != 0)
            modifierManager.AddModifier(StatType.MoveSpeed, 
                new AdditiveModifier(equipmentData.moveSpeedBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.attackRangeBonus != 0)
            modifierManager.AddModifier(StatType.AttackRange, 
                new AdditiveModifier(equipmentData.attackRangeBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.criticalChanceBonus != 0)
            modifierManager.AddModifier(StatType.CriticalChance, 
                new AdditiveModifier(equipmentData.criticalChanceBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.criticalMultiplierBonus != 0)
            modifierManager.AddModifier(StatType.CriticalMultiplier, 
                new AdditiveModifier(equipmentData.criticalMultiplierBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.amplificationMultiplierBonus != 0)
            modifierManager.AddModifier(StatType.AmplificationMultiplier, 
                new AdditiveModifier(equipmentData.amplificationMultiplierBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.maxManaBonus != 0)
            modifierManager.AddModifier(StatType.MaxMana, 
                new AdditiveModifier(equipmentData.maxManaBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.startingManaBonus != 0)
            modifierManager.AddModifier(StatType.StartingMana, 
                new AdditiveModifier(equipmentData.startingManaBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
        
        if (equipmentData.bloodSuckingMultiplierBonus != 0)
            modifierManager.AddModifier(StatType.BloodSuckingMultiplier, 
                new AdditiveModifier(equipmentData.bloodSuckingMultiplierBonus, -1f, 0f, source), 
                ModifierSourceBehavior.Overwrite);
    }
    
    /// <summary>
    /// 移除基础属性加成（使用修改器系统）
    /// </summary>
    private void RemoveBaseStats(EquipmentData equipmentData)
    {
        if (_chessPiece == null || _chessPiece.StatsModifierManager == null) return;
        
        var modifierManager = _chessPiece.StatsModifierManager;
        string source = $"Equipment_{equipmentData.equipmentName}";
        
        // 移除该装备的所有修改器
        modifierManager.RemoveAllModifiersBySource(source);
    }
    
    /// <summary>
    /// 应用特殊效果（通过接口）
    /// </summary>
    private void ApplySpecialEffects(EquipmentData equipmentData)
    {
        if (string.IsNullOrEmpty(equipmentData.effectScriptName)) return;
        
        // TODO: 通过反射或工厂模式加载并应用特殊效果
        // 这里先预留接口，后续可以实现具体的效果系统
    }
    
    /// <summary>
    /// 移除特殊效果
    /// </summary>
    private void RemoveSpecialEffects(EquipmentData equipmentData)
    {
        if (string.IsNullOrEmpty(equipmentData.effectScriptName)) return;
        
        // TODO: 移除特殊效果
    }
    
    
    /// <summary>
    /// 重新应用所有装备效果（用于重置或刷新）
    /// </summary>
    public void ReapplyAllEffects()
    {
        // 先移除所有效果
        foreach (var equipment in _equippedItems)
        {
            RemoveEquipmentEffects(equipment);
        }
        foreach (var equipment in _specialEquipments)
        {
            RemoveEquipmentEffects(equipment);
        }
        
        // 再应用所有效果
        foreach (var equipment in _equippedItems)
        {
            ApplyEquipmentEffects(equipment);
        }
        foreach (var equipment in _specialEquipments)
        {
            ApplyEquipmentEffects(equipment);
        }
    }
    
    /// <summary>
    /// 清空所有装备
    /// </summary>
    public void ClearAllEquipment()
    {
        // 移除所有装备效果
        foreach (var equipment in _equippedItems)
        {
            RemoveEquipmentEffects(equipment);
        }
        foreach (var equipment in _specialEquipments)
        {
            RemoveEquipmentEffects(equipment);
        }
        
        _equippedItems.Clear();
        _specialEquipments.Clear();
    }
}

/// <summary>
/// 装备事件数据
/// </summary>
public class EquipmentEventData
{
    public ChessPiece ChessPiece;
    public EquipmentData EquipmentData;
}
