using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// 可拖拽的装备项 - 处理装备的拖拽操作
/// </summary>
[RequireComponent(typeof(Image))]
public class EquipmentDraggableItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("组件引用")]
    [SerializeField] private Image _iconImage;
    [SerializeField] private CanvasGroup _canvasGroup;
    
    [Header("装备数据")]
    [Tooltip("装备数据")]
    [HideInInspector]
    public EquipmentData equipmentData;
    
    [Header("父级引用")]
    [Tooltip("父级UI容器（用于拖拽后返回）")]
    [HideInInspector]
    public GameObject parentUI;
    
    [Header("设置")]
    [Tooltip("拖拽时的透明度")]
    [SerializeField] private float _dragAlpha = 0.6f;
    
    private Vector3 _originalPosition;
    private Transform _originalParent;
    private Canvas _rootCanvas;
    
    private void Awake()
    {
        // 自动获取或添加CanvasGroup
        if (_canvasGroup == null)
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            if (_canvasGroup == null)
            {
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
        }
        
        // 自动获取Image组件
        if (_iconImage == null)
        {
            _iconImage = GetComponent<Image>();
        }
        
        // 自动设置父级UI
        if (parentUI == null && transform.parent != null)
        {
            parentUI = transform.parent.gameObject;
        }
    }
    
    /// <summary>
    /// 开始拖拽
    /// </summary>
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (parentUI == null || equipmentData == null) return;
        
        // 记录原始位置和父级
        _originalPosition = transform.position;
        _originalParent = transform.parent;
        
        // 设置拖拽时的视觉效果
        _canvasGroup.alpha = _dragAlpha;
        _canvasGroup.blocksRaycasts = false;
        
        // 将拖拽对象移到Canvas根节点，避免被其他UI遮挡
        _rootCanvas = GetComponentInParent<Canvas>();
        if (_rootCanvas != null)
        {
            transform.SetParent(_rootCanvas.transform);
        }
        
        // 设置到最底层，避免遮挡其他UI
        transform.SetAsLastSibling();
        
        // 禁用背景按钮的射线检测（避免误触关闭）
        DisableBackgroundButtonRaycast();
    }
    
    /// <summary>
    /// 拖拽中
    /// </summary>
    public void OnDrag(PointerEventData eventData)
    {
        if (_iconImage == null) return;
        
        // 跟随鼠标位置
        transform.position = eventData.position;
    }
    
    /// <summary>
    /// 结束拖拽
    /// </summary>
    public void OnEndDrag(PointerEventData eventData)
    {
        if (parentUI == null) return;
        
        // 恢复视觉效果
        _canvasGroup.alpha = 1f;
        _canvasGroup.blocksRaycasts = true;
        
        // 检查是否放置到世界空间的棋子
        ChessPiece targetChess = GetChessPieceUnderPointer(eventData);
        
        if (targetChess != null && equipmentData != null)
        {
            // 检查是否是拆卸器
            if (IsDisassembler(equipmentData))
            {
                // 使用拆卸器卸下装备
                bool success = TryUnequipWithDisassembler(targetChess);
                if (!success)
                {
                    ReturnToOriginalPosition();
                }
            }
            else
            {
                // 尝试装备到棋子
                bool success = TryEquipToChess(targetChess);
                if (!success)
                {
                    ReturnToOriginalPosition();
                }
            }
        }
        else
        {
            // 没有放置到有效目标，返回原位置
            ReturnToOriginalPosition();
        }
        
        // 恢复背景按钮的射线检测
        EnableBackgroundButtonRaycast();
    }
    
    /// <summary>
    /// 获取指针下的棋子（世界空间）
    /// </summary>
    private ChessPiece GetChessPieceUnderPointer(PointerEventData eventData)
    {
        // 使用3D射线检测世界空间的棋子
        if (Camera.main == null)
        {
            Debug.LogWarning("EquipmentDraggableItem: Main Camera not found!");
            return null;
        }
        
        Ray ray = Camera.main.ScreenPointToRay(eventData.position);
        RaycastHit[] hits = Physics.RaycastAll(ray, Mathf.Infinity);
        
        // 按距离排序，优先选择最近的
        System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
        
        foreach (var hit in hits)
        {
            // 检查是否有ChessDropTarget组件
            ChessDropTarget dropTarget = hit.collider.GetComponent<ChessDropTarget>();
            if (dropTarget != null)
            {
                ChessPiece chess = dropTarget.GetChessPiece();
                if (chess != null && chess.EquipmentComponent != null)
                {
                    return chess;
                }
            }
            
            // 或者直接检查ChessPiece组件
            ChessPiece chessPiece = hit.collider.GetComponent<ChessPiece>();
            if (chessPiece == null)
            {
                chessPiece = hit.collider.GetComponentInParent<ChessPiece>();
            }
            
            if (chessPiece != null && chessPiece.EquipmentComponent != null)
            {
                return chessPiece;
            }
        }
        
        return null;
    }
    
    /// <summary>
    /// 尝试装备到世界空间的棋子
    /// </summary>
    private bool TryEquipToChess(ChessPiece chess)
    {
        if (chess == null || equipmentData == null)
        {
            Debug.LogWarning("EquipmentDraggableItem: Cannot equip - chess or equipmentData is null.");
            return false;
        }
        
        if (chess.EquipmentComponent == null)
        {
            Debug.LogWarning($"EquipmentDraggableItem: ChessPiece {chess.name} does not have EquipmentComponent!");
            return false;
        }
        
        // 尝试装备
        bool success = EquipmentManager.Instance.EquipToChess(chess, equipmentData);
        
        if (success)
        {
            Debug.Log($"EquipmentDraggableItem: Successfully equipped {equipmentData.equipmentName} to {chess.name}");
            
            // 装备成功，从背包中删除装备
            RemoveEquipmentFromInventory(equipmentData);
            
            // 更新血条上的装备显示
            UpdateChessHealthBarEquipment(chess);
            
            // 从背包拖拽过来的，装备已从背包删除，销毁UI
            Destroy(gameObject);
            
            return true;
        }
        else
        {
            Debug.LogWarning($"EquipmentDraggableItem: Failed to equip {equipmentData.equipmentName} to {chess.name}");
        }
        
        return false;
    }
    
    /// <summary>
    /// 从背包中移除装备
    /// </summary>
    private void RemoveEquipmentFromInventory(EquipmentData equipment)
    {
        if (equipment == null) return;
        
        // 检查是否是从背包拖拽的
        EquipmentInventoryUI inventoryUI = parentUI?.GetComponentInParent<EquipmentInventoryUI>();
        if (inventoryUI == null)
        {
            inventoryUI = FindObjectOfType<EquipmentInventoryUI>();
        }
        
        if (inventoryUI != null)
        {
            bool removed = inventoryUI.RemoveEquipment(equipment);
            if (removed)
            {
                Debug.Log($"EquipmentDraggableItem: Removed {equipment.equipmentName} from inventory.");
            }
            else
            {
                Debug.LogWarning($"EquipmentDraggableItem: Failed to remove {equipment.equipmentName} from inventory (may not exist).");
            }
        }
        else
        {
            Debug.LogWarning("EquipmentDraggableItem: EquipmentInventoryUI not found, cannot remove equipment from inventory.");
        }
    }
    
    /// <summary>
    /// 检查是否是拆卸器
    /// </summary>
    private bool IsDisassembler(EquipmentData equipment)
    {
        if (equipment == null) return false;
        
        // 检查装备名称或特殊标识（可以根据实际需求修改）
        // 例如：装备名称包含"拆卸器"或"Disassembler"
        return equipment.equipmentName.Contains("拆卸器") || 
               equipment.equipmentName.Contains("Disassembler") ||
               equipment.equipmentName.Contains("拆卸");
    }
    
    /// <summary>
    /// 使用拆卸器卸下装备
    /// </summary>
    private bool TryUnequipWithDisassembler(ChessPiece chess)
    {
        if (chess == null || chess.EquipmentComponent == null) return false;
        
        var equippedItems = chess.EquipmentComponent.EquippedItems;
        
        if (equippedItems == null || equippedItems.Count == 0)
        {
            Debug.Log("该棋子没有装备可以卸下");
            return false;
        }
        
        // 卸下第一个装备（可以根据需求修改为卸下所有装备或指定装备）
        EquipmentData equipmentToRemove = equippedItems[0];
        bool success = chess.EquipmentComponent.Unequip(equipmentToRemove);
        
        if (success)
        {
            Debug.Log($"EquipmentDraggableItem: Successfully unequipped {equipmentToRemove.equipmentName} from {chess.name} using disassembler");
            
            // 卸下成功，更新血条上的装备显示
            UpdateChessHealthBarEquipment(chess);
            
            // 将卸下的装备添加到玩家装备栏
            AddUnequippedEquipmentToInventory(equipmentToRemove);
            
            // 拆卸器不消耗，保留在背包中
            // 从背包拖拽的，返回原位置（不销毁）
            ReturnToOriginalPosition();
            
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// 将卸下的装备添加到玩家装备栏
    /// </summary>
    private void AddUnequippedEquipmentToInventory(EquipmentData equipment)
    {
        if (equipment == null) return;
        
        // 查找装备背包UI
        EquipmentInventoryUI inventoryUI = FindObjectOfType<EquipmentInventoryUI>();
        if (inventoryUI != null)
        {
            if (inventoryUI.CanAddEquipment())
            {
                bool added = inventoryUI.AddEquipment(equipment);
                if (added)
                {
                    Debug.Log($"EquipmentDraggableItem: Added unequipped {equipment.equipmentName} back to inventory.");
                }
                else
                {
                    Debug.LogWarning($"EquipmentDraggableItem: Failed to add {equipment.equipmentName} to inventory (may be full or duplicate).");
                }
            }
            else
            {
                Debug.LogWarning($"EquipmentDraggableItem: Inventory is full, cannot add {equipment.equipmentName} back.");
            }
        }
        else
        {
            Debug.LogWarning("EquipmentDraggableItem: EquipmentInventoryUI not found, cannot return equipment to inventory.");
        }
    }
    
    /// <summary>
    /// 更新棋子血条上的装备显示
    /// </summary>
    private void UpdateChessHealthBarEquipment(ChessPiece chess)
    {
        if (chess == null) return;
        
        // 优先使用ChessPiece的HealthBar引用
        if (chess.HealthBar != null)
        {
            chess.HealthBar.UpdateEquipmentBar();
            return;
        }
        // 方法3：如果血条不存在，尝试创建（可能血条还没创建）
        Debug.LogWarning($"EquipmentDraggableItem: HealthBar not found for {chess.name}, equipment equipped but may not display correctly.");
    }
    
    /// <summary>
    /// 返回原位置
    /// </summary>
    private void ReturnToOriginalPosition()
    {
        if (_originalParent != null)
        {
            transform.SetParent(_originalParent);
        }
        transform.position = _originalPosition;

        EquipmentInventoryUI equipmentInventoryUI = parentUI.GetComponentInParent<EquipmentInventoryUI>();

        if (equipmentInventoryUI != null)
        {
            equipmentInventoryUI.UpdateVisibleEquipment();
        }
    }
    
    /// <summary>
    /// 禁用背景按钮的射线检测
    /// </summary>
    private void DisableBackgroundButtonRaycast()
    {
        // 查找ChessDetailUI的背景按钮
        ChessDetailUI detailUI = FindObjectOfType<ChessDetailUI>();
        if (detailUI != null)
        {
            Button bgButton = detailUI.GetComponentInChildren<Button>();
            if (bgButton != null)
            {
                Image buttonImage = bgButton.GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.raycastTarget = false;
                }
            }
        }
    }
    
    /// <summary>
    /// 启用背景按钮的射线检测
    /// </summary>
    private void EnableBackgroundButtonRaycast()
    {
        ChessDetailUI detailUI = FindObjectOfType<ChessDetailUI>();
        if (detailUI != null)
        {
            Button bgButton = detailUI.GetComponentInChildren<Button>();
            if (bgButton != null)
            {
                Image buttonImage = bgButton.GetComponent<Image>();
                if (buttonImage != null)
                {
                    buttonImage.raycastTarget = true;
                }
            }
        }
    }
    
    /// <summary>
    /// 获取原始位置
    /// </summary>
    public Vector3 GetOriginalPosition()
    {
        return _originalPosition;
    }
}
