using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 装备详情Tooltip UI - 显示装备的详细信息
/// </summary>
public class EquipmentDetailUI : MonoBehaviour
{
    [Header("Tooltip面板")]
    [SerializeField] private GameObject _tooltipPanel;
    
    [Header("基础信息")]
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _qualityText;
    [SerializeField] private Image _iconImage;
    
    [Header("位置设置")]
    [Tooltip("Tooltip是否跟随鼠标")]
    [SerializeField] private bool _followMouse = true;
    
    [Tooltip("Tooltip的RectTransform（用于位置设置）")]
    [SerializeField] private RectTransform _tooltipRectTransform;
    
    private bool _isVisible = false;
    private EquipmentData _currentEquipment;
    private Canvas _parentCanvas;
    private RectTransform _canvasRectTransform;
    
    private void Start()
    {
        // 初始化时隐藏Tooltip
        if (_tooltipPanel != null)
        {
            HideTooltip();
        }
        
        // 获取Canvas引用
        _parentCanvas = GetComponentInParent<Canvas>();
        if (_parentCanvas == null)
        {
            _parentCanvas = FindObjectOfType<Canvas>();
        }
        
        // 如果没有设置RectTransform，尝试获取
        if (_tooltipRectTransform == null && _tooltipPanel != null)
        {
            _tooltipRectTransform = _tooltipPanel.GetComponent<RectTransform>();
        }
        
        // 获取Canvas的RectTransform
        if (_parentCanvas != null)
        {
            _canvasRectTransform = _parentCanvas.transform as RectTransform;
        }
        
        // 设置Tooltip的pivot为左上角（0, 1），这样左上角会对齐到鼠标位置
        if (_tooltipRectTransform != null)
        {
            _tooltipRectTransform.pivot = new Vector2(0f, 1f);
        }
    }
    
    private void Update()
    {
        // 如果Tooltip可见且启用跟随鼠标，更新位置
        if (_isVisible && _followMouse && _tooltipRectTransform != null)
        {
            SetTooltipPosition(Input.mousePosition);
        }
    }
    
    /// <summary>
    /// 显示装备详情Tooltip
    /// </summary>
    /// <param name="equipmentData">装备数据</param>
    /// <param name="mousePosition">鼠标位置（屏幕坐标）</param>
    public void ShowTooltip(EquipmentData equipmentData, Vector2? mousePosition = null)
    {
        if (_tooltipPanel == null || equipmentData == null)
        {
            return;
        }
        
        _currentEquipment = equipmentData;
        
        // 更新内容
        UpdateContent(equipmentData);
        
        // 确保窗口显示在最上层
        BringToFront();
        
        // 设置位置（如果启用跟随鼠标）
        if (_followMouse && _tooltipRectTransform != null)
        {
            Vector2 screenPosition = mousePosition ?? Input.mousePosition;
            SetTooltipPosition(screenPosition);
        }
        
        // 显示Tooltip面板
        _tooltipPanel.SetActive(true);
        _isVisible = true;
    }
    
    /// <summary>
    /// 将Tooltip窗口置于最上层
    /// </summary>
    private void BringToFront()
    {
        if (_tooltipPanel == null) return;
        
        // 方法1：使用SetAsLastSibling将窗口置于同级最后（最上层）
        _tooltipPanel.transform.SetAsLastSibling();
        
        // 方法2：如果Canvas有sortingOrder，可以设置更高的值
        if (_parentCanvas != null)
        {
            // 确保Canvas的sortingOrder足够高（如果需要）
            // 注意：这会影响整个Canvas，所以优先使用方法1
        }
    }
    
    /// <summary>
    /// 隐藏装备详情Tooltip
    /// </summary>
    public void HideTooltip()
    {
        if (_tooltipPanel != null)
        {
            _tooltipPanel.SetActive(false);
        }
        
        _isVisible = false;
        _currentEquipment = null;
    }
    
    /// <summary>
    /// 更新Tooltip内容
    /// </summary>
    private void UpdateContent(EquipmentData equipmentData)
    {
        if (equipmentData == null) return;
        
        // 更新名称
        if (_nameText != null)
        {
            _nameText.text = equipmentData.equipmentName;
        }
        
        // 更新描述
        if (_descriptionText != null)
        {
            _descriptionText.text = equipmentData.description;
        }
        
        // 更新品质文本和颜色
        if (_qualityText != null)
        {
            _qualityText.text = GetQualityText(equipmentData.quality);
            _qualityText.color = GetQualityColor(equipmentData.quality);
        }
        
        // 更新图标
        if (_iconImage != null)
        {
            _iconImage.sprite = equipmentData.icon;
        }       
    }
    
    /// <summary>
    /// 获取品质文本
    /// </summary>
    private string GetQualityText(EquipmentQuality quality)
    {
        switch (quality)
        {
            case EquipmentQuality.Normal:
                return "普通装备";
            case EquipmentQuality.HighEnd:
                return "高端装备";
            case EquipmentQuality.Super:
                return "超级装备";
            case EquipmentQuality.Functional:
                return "功能性物品";
            case EquipmentQuality.Special:
                return "特殊装备";
            default:
                return "未知品质";
        }
    }
    
    /// <summary>
    /// 获取品质颜色
    /// </summary>
    private Color GetQualityColor(EquipmentQuality quality)
    {
        switch (quality)
        {
            case EquipmentQuality.Normal:
                return Color.white;
            case EquipmentQuality.HighEnd:
                return new Color32(0, 150, 255, 255); // 蓝色
            case EquipmentQuality.Super:
                return new Color32(255, 190, 0, 255); // 金色
            case EquipmentQuality.Functional:
                return new Color32(145, 255, 0, 255); // 绿色
            case EquipmentQuality.Special:
                return new Color32(0, 255, 255, 255); // 青色
            default:
                return Color.white;
        }
    }
    
    /// <summary>
    /// 设置Tooltip位置（左上角对齐到鼠标位置）
    /// </summary>
    private void SetTooltipPosition(Vector2 mouseScreenPosition)
    {
        if (_tooltipRectTransform == null || _parentCanvas == null) return;
        
        // 确保pivot设置为左上角（0, 1）
        if (_tooltipRectTransform.pivot != new Vector2(0f, 1f))
        {
            _tooltipRectTransform.pivot = new Vector2(0f, 1f);
        }
        
        Vector2 localPoint;
        RectTransform canvasRect = _canvasRectTransform ?? (_parentCanvas.transform as RectTransform);
        
        // 根据Canvas的渲染模式转换坐标
        // 注意：由于pivot是左上角，鼠标位置直接对应窗口左上角
        if (_parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                mouseScreenPosition,
                null,
                out localPoint
            );
        }
        else
        {
            Camera camera = _parentCanvas.worldCamera ?? Camera.main;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                canvasRect,
                mouseScreenPosition,
                camera,
                out localPoint
            );
        }
        
        _tooltipRectTransform.localPosition = localPoint;
        
        // 确保Tooltip不超出屏幕边界（调整位置以避免超出）
        ClampToScreen();
    }
    
    /// <summary>
    /// 限制Tooltip在屏幕内（确保窗口不超出屏幕边界）
    /// </summary>
    private void ClampToScreen()
    {
        if (_tooltipRectTransform == null || _parentCanvas == null) return;
        
        RectTransform canvasRect = _canvasRectTransform ?? (_parentCanvas.transform as RectTransform);
        
        // 获取Tooltip的尺寸
        Vector2 tooltipSize = _tooltipRectTransform.rect.size;
        
        // 获取Canvas的尺寸
        Vector2 canvasSize = canvasRect.rect.size;
        
        // 获取当前本地位置
        Vector2 currentLocalPos = _tooltipRectTransform.localPosition;
        
        // 计算屏幕边界（在Canvas的本地坐标系中）
        // Canvas的中心是(0, 0)，所以：
        // 左边界：-canvasSize.x / 2
        // 右边界：canvasSize.x / 2
        // 下边界：-canvasSize.y / 2
        // 上边界：canvasSize.y / 2
        
        float leftBound = -canvasSize.x * 0.5f;
        float rightBound = canvasSize.x * 0.5f;
        float bottomBound = -canvasSize.y * 0.5f;
        float topBound = canvasSize.y * 0.5f;
        
        // 由于pivot是左上角(0, 1)，所以：
        // 左边界：currentLocalPos.x >= leftBound
        // 右边界：currentLocalPos.x + tooltipSize.x <= rightBound
        // 上边界：currentLocalPos.y <= topBound
        // 下边界：currentLocalPos.y - tooltipSize.y >= bottomBound
        
        float clampedX = currentLocalPos.x;
        float clampedY = currentLocalPos.y;
        
        // 检查右边界
        if (currentLocalPos.x + tooltipSize.x > rightBound)
        {
            clampedX = rightBound - tooltipSize.x;
        }
        
        // 检查左边界
        if (clampedX < leftBound)
        {
            clampedX = leftBound;
        }
        
        // 检查下边界
        if (currentLocalPos.y - tooltipSize.y < bottomBound)
        {
            clampedY = bottomBound + tooltipSize.y;
        }
        
        // 检查上边界
        if (clampedY > topBound)
        {
            clampedY = topBound;
        }
        
        // 应用调整后的位置
        if (clampedX != currentLocalPos.x || clampedY != currentLocalPos.y)
        {
            _tooltipRectTransform.localPosition = new Vector2(clampedX, clampedY);
        }
    }
    
    /// <summary>
    /// 检查Tooltip是否可见
    /// </summary>
    public bool IsVisible()
    {
        return _isVisible;
    }
    
    /// <summary>
    /// 获取当前显示的装备数据
    /// </summary>
    public EquipmentData GetCurrentEquipment()
    {
        return _currentEquipment;
    }
}
