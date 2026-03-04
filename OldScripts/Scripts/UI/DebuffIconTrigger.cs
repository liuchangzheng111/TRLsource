using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Playables;
using UnityEngine.UI;

/// <summary>
/// Debuff图标事件触发器
/// </summary>
public class DebuffIconTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    //外部传入的Debuff类型和详情UI引用
    [HideInInspector] public DebuffType debuff;
    [HideInInspector] public DebuffUI debuffUI;
    [HideInInspector] public bool isTrigger = false;

    void Start()
    {

    }

    /// <summary>
    /// 鼠标进入时显示Debuff详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (isTrigger)
        {
            DebuffType targetDebuff = null;

            if (debuff != null)
            {
                targetDebuff = debuff;
            }

            if (targetDebuff != null)
            {
                if (debuffUI != null)
                {
                    debuffUI.ShowPanel(targetDebuff);
                }
            }
        }
    }

    /// <summary>
    /// 鼠标离开时隐藏Debuff详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerExit(PointerEventData eventData)
    {
        if (isTrigger)
        {
            if (debuffUI != null)
            {
                debuffUI.HidePanel();
            }
        }
    }
}