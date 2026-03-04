using System.Collections.Generic;

/// <summary>
/// 免疫系统 - 检查棋子对特定Debuff的免疫（第三阶段实现）
/// </summary>
public class ImmunitySystem
{
    private ChessPiece _chessPiece;
    private HashSet<DebuffType> _immunities = new HashSet<DebuffType>();
    
    public ImmunitySystem(ChessPiece chessPiece)
    {
        _chessPiece = chessPiece;
        UpdateImmunities();
    }
    
    /// <summary>
    /// 检查是否对指定Debuff类型免疫
    /// </summary>
    public bool IsImmuneTo(DebuffType debuffType)
    {
        UpdateImmunities(); // 每次检查时更新（因为装备可能变化）
        return _immunities.Contains(debuffType);
    }
    
    /// <summary>
    /// 更新免疫列表（从装备、羁绊等获取）
    /// </summary>
    private void UpdateImmunities()
    {
        _immunities.Clear();
        
        if (_chessPiece == null) return;
        
        // 检查装备免疫（第三阶段实现）
        // CheckEquipmentImmunities();
        
        // 检查羁绊免疫（第三阶段实现）
        // CheckChainImmunities();
        
        // 检查其他来源的免疫（如技能、状态等）
        // CheckOtherImmunities();
    }
    
    /// <summary>
    /// 检查装备免疫（第三阶段实现）
    /// </summary>
    private void CheckEquipmentImmunities()
    {
        // TODO: 第三阶段实现
        // if (_chessPiece.EquipmentComponent == null) return;
        // 
        // var equippedItems = _chessPiece.EquipmentComponent.EquippedItems;
        // var specialEquipments = _chessPiece.EquipmentComponent.SpecialEquipments;
        // 
        // // 检查常规装备
        // foreach (var equipment in equippedItems)
        // {
        //     AddEquipmentImmunities(equipment);
        // }
        // 
        // // 检查特殊装备
        // foreach (var equipment in specialEquipments)
        // {
        //     AddEquipmentImmunities(equipment);
        // }
    }
    
    /// <summary>
    /// 添加装备提供的免疫（第三阶段实现）
    /// </summary>
    private void AddEquipmentImmunities(EquipmentData equipment)
    {
        // TODO: 第三阶段实现
        // if (equipment == null || equipment.immunities == null) return;
        // 
        // foreach (var immunity in equipment.immunities)
        // {
        //     _immunities.Add(immunity);
        // }
    }
    
    /// <summary>
    /// 检查羁绊免疫（第三阶段实现）
    /// </summary>
    private void CheckChainImmunities()
    {
        // TODO: 第三阶段实现
        // if (ChainManager.Instance == null) return;
        // 
        // bool isPlayerSide = _chessPiece.IsPlayerSide;
        // 
        // // 检查血月羁绊免疫流血
        // // TODO: 根据实际羁绊系统实现
    }
    
    /// <summary>
    /// 添加临时免疫（用于技能等）
    /// </summary>
    public void AddTemporaryImmunity(DebuffType debuffType, float duration)
    {
        // TODO: 实现临时免疫
    }
}
