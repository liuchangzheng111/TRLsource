using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

[RequireComponent(typeof(Image))]
public class EquipmentIconTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    //外部传入的装备类型和详情UI引用
    [HideInInspector] public Equipment equipment;
    [HideInInspector] public EquipmentDetailUI equipmentDetailUI;
    [HideInInspector] public bool isTrigger = false;

    void Start()
    {

    }

    /// <summary>
    /// 鼠标进入时显示装备详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isTrigger)
        {
            Equipment targetEquipment = null;

            if (equipment != null)
            {
                targetEquipment = equipment;
            }

            if (targetEquipment != null)
            {
                if (equipmentDetailUI != null)
                {
                    equipmentDetailUI.ShowPanel(targetEquipment);
                }
            }
        }
    }

    /// <summary>
    /// 鼠标离开时隐藏装备详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerExit(PointerEventData eventData)
    {
        if (isTrigger)
        {
            if (equipmentDetailUI != null)
            {
                equipmentDetailUI.HidePanel();
            }
        }
    }
}