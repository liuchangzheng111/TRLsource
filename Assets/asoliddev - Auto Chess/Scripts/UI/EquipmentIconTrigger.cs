using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 装备图标触发器 - 处理鼠标悬停显示装备详情
/// </summary>
[RequireComponent(typeof(UnityEngine.UI.Image))]
public class EquipmentIconTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("装备数据引用")]
    [Tooltip("装备数据（优先使用）")]
    [HideInInspector] 
    public EquipmentData equipmentData;
    
    [Header("Tooltip UI引用")]
    [Tooltip("装备详情Tooltip UI组件")]
    [HideInInspector] 
    public EquipmentDetailUI equipmentDetailUI;
    
    [Header("设置")]
    [Tooltip("是否启用触发器")]
    [HideInInspector] 
    public bool isTrigger = false;
    
    /// <summary>
    /// 鼠标进入时显示装备详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isTrigger) return;
        
        EquipmentData targetEquipment = equipmentData;
        
        if (targetEquipment != null && equipmentDetailUI != null)
        {
            equipmentDetailUI.ShowTooltip(targetEquipment, eventData.position);
        }
    }
    
    /// <summary>
    /// 鼠标离开时隐藏装备详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isTrigger) return;
        
        if (equipmentDetailUI != null)
        {
            equipmentDetailUI.HideTooltip();
        }
    }
}
