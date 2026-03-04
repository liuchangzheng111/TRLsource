using System;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 羁绊图标事件触发器
/// </summary>
public class BonusIconTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public GameData gamedata;

    public TextMeshProUGUI textMeshPro;
    
    //外部传入的羁绊类型和详情UI引用
    [HideInInspector] public ChessType ChessType;
    [HideInInspector] public BonusTooltipUI bonusTooltipUI; 

    void Start()
    {
        
    }
    
    /// <summary>
    /// 鼠标进入时显示羁绊详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        ChessType targetChessType = ChessType;
        
        if (targetChessType == null && textMeshPro != null)
        {
            targetChessType = Array.Find<ChessType>(gamedata.ChessTypesArray, n => n.displayName == textMeshPro.text);
        }

        if (targetChessType != null)
        {
            if (bonusTooltipUI != null)
            {
                bonusTooltipUI.ShowTooltip(targetChessType);
            }
        }
    }
    
    /// <summary>
    /// 鼠标离开时隐藏羁绊详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerExit(PointerEventData eventData)
    {
        //优先隐藏羁绊浮动窗口
        if (bonusTooltipUI != null)
        {
            bonusTooltipUI.HideTooltip();
        }
    }
} 