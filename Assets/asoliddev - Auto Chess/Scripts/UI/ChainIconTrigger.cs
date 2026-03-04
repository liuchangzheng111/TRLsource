using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// 羁绊图标事件触发器 - 处理鼠标悬停显示羁绊详情
/// </summary>
public class ChainIconTrigger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("UI引用")]
    [Tooltip("羁绊名称文本（可选，用于查找羁绊类型）")]
    public TextMeshProUGUI textMeshPro;
    
    [Header("羁绊详情UI引用")]
    [Tooltip("羁绊详情Tooltip UI组件")]
    public ChainTooltipUI chainTooltipUI;

    [Header("数据引用")]
    [Tooltip("游戏数据（可选，用于通过名称查找羁绊类型）")]
    public GameData gameData;
    
    /// <summary>
    /// 外部传入的羁绊类型（优先使用）
    /// </summary>
    [HideInInspector] 
    public ChessChainType chainType;

    /// <summary>
    /// 鼠标进入时显示羁绊详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerEnter(PointerEventData eventData)
    {
        ChessChainType targetChainType = chainType;
        
        // 如果没有直接设置chainType，尝试通过文本查找
        if (targetChainType == null && textMeshPro != null && gameData != null)
        {
            // 通过名称查找羁绊类型
            // 注意：需要从所有棋子数据中提取唯一的羁绊类型
            targetChainType = FindChainTypeByName(textMeshPro.text);
        }

        // 显示Tooltip
        if (targetChainType != null && chainTooltipUI != null)
        {
            chainTooltipUI.ShowTooltip(targetChainType, eventData.position);
        }
        else if (targetChainType == null)
        {
            Debug.LogWarning($"ChainIconTrigger: Cannot find chain type for {gameObject.name}");
        }
    }
    
    /// <summary>
    /// 鼠标离开时隐藏羁绊详情
    /// </summary>
    /// <param name="eventData">事件数据</param>
    public void OnPointerExit(PointerEventData eventData)
    {
        // 隐藏羁绊浮动窗口
        if (chainTooltipUI != null)
        {
            chainTooltipUI.HideTooltip();
        }
    }
    
    /// <summary>
    /// 通过名称查找羁绊类型
    /// </summary>
    /// <param name="chainName">羁绊名称</param>
    /// <returns>找到的羁绊类型，如果未找到返回null</returns>
    private ChessChainType FindChainTypeByName(string chainName)
    {
        if (string.IsNullOrEmpty(chainName) || gameData == null) return null;
        
        // 从所有棋子数据中提取羁绊类型
        var allChessData = gameData.GetAllChessData();
        foreach (var chessData in allChessData)
        {
            if (chessData == null) continue;
            
            // 检查三个羁绊类型字段
            if (chessData.type1 != null && chessData.type1.displayName == chainName)
            {
                return chessData.type1;
            }
            if (chessData.type2 != null && chessData.type2.displayName == chainName)
            {
                return chessData.type2;
            }
            if (chessData.type3 != null && chessData.type3.displayName == chainName)
            {
                return chessData.type3;
            }
        }
        
        return null;
    }
}
