using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// 棋子拖拽处理器 - 处理棋子的拖拽逻辑
/// </summary>
[RequireComponent(typeof(ChessPiece))]
public class ChessDragHandler : MonoBehaviour
{
    private ChessPiece _chessPiece;
    private bool _isDragging = false;
    private Vector3 _originalPosition;
    private GridType _originalGridType;
    private Vector2Int _originalGridPosition;
    
    // 拖拽时的视觉反馈
    private float _dragHeight = 1f;
    private float _dragScale = 1.1f;
    private Vector3 _originalScale;
    
    // 指示器管理
    private GridTrigger _lastHighlightedTrigger;
    private CapsuleCollider _chessCollider;
    private bool _originalColliderEnabled;
    
    private bool _originalNavMeshAgentEnabled;
    
    public bool IsDragging => _isDragging;
    public ChessPiece ChessPiece => _chessPiece;
    
    private void Awake()
    {
       
    }
    
    private void Update()
    {
        if (_isDragging)
        {
            UpdateDragPosition();
        }
    }

    private void Start()
    {
        _chessPiece = GetComponent<ChessPiece>();
        _originalScale = transform.localScale;
        _chessCollider = GetComponent<CapsuleCollider>();
    }

    /// <summary>
    /// 开始拖拽
    /// </summary>
    public void StartDrag()
    {
        // 只允许拖拽玩家方的棋子
        if (_chessPiece == null || !_chessPiece.IsPlayerSide)
        {
            return;
        }
        
        // 检查游戏状态和棋子位置
        if (GameManager.Instance != null)
        {
            GameState currentState = GameManager.Instance.CurrentState;
            bool isInInventory = IsChessInInventory(_chessPiece);
            
            if (currentState == GameState.Battle || currentState == GameState.Result)
            {
                // 战斗和结算阶段：只允许拖拽备战席的棋子，不允许拖拽战场上的棋子
                if (!isInInventory)
                {
                    return; // 战场上的棋子在战斗和结算阶段不能拖拽
                }
                // 备战席的棋子可以拖拽，继续执行
            }
            else if (currentState != GameState.Preparation)
            {
                // 其他阶段（如GameOver）：不允许拖拽
                return;
            }
            // 准备阶段：所有玩家方的棋子都可以拖拽
        }
        
        _isDragging = true;
        _originalPosition = transform.position;
        _originalGridType = GetCurrentGridType();
        _originalGridPosition = _chessPiece.GridPosition;
        _lastHighlightedTrigger = null;
        
        // 禁用Collider避免碰撞
        if (_chessCollider != null)
        {
            _originalColliderEnabled = _chessCollider.enabled;
            _chessCollider.enabled = false;
        }
        
        // 禁用NavMeshAgent避免推动其他棋子
        if (_chessPiece.NavMeshAgent != null)
        {
            _originalNavMeshAgentEnabled = _chessPiece.NavMeshAgent.enabled;
            _chessPiece.NavMeshAgent.enabled = false;
        }
        
        // 视觉反馈：提升高度和放大
        Vector3 pos = transform.position;
        pos.y += _dragHeight;
        transform.position = pos;
        transform.localScale = _originalScale * _dragScale;
        
        // 显示指示器
        if (MapManager.Instance != null)
        {
            MapManager.Instance.SetIndicatorsVisible(true);
            MapManager.Instance.ResetIndicatorsColor(); // 重置所有指示器颜色
        }
        
        // 显示售卖提示
        if (ShopUIManager.Instance != null && _chessPiece != null && _chessPiece.Data != null)
        {
            int sellPrice = CalculateSellPrice(_chessPiece.Data.cost);
            ShopUIManager.Instance.ShowSellHint(sellPrice);
        }
    }
    
    /// <summary>
    /// 停止拖拽
    /// </summary>
    public void StopDrag()
    {
        if (!_isDragging) return;
        
        _isDragging = false;
        
        // 恢复Collider
        if (_chessCollider != null)
        {
            _chessCollider.enabled = _originalColliderEnabled;
        }
        
        // 恢复NavMeshAgent（但只在战斗阶段启用，准备阶段保持禁用）
        if (_chessPiece.NavMeshAgent != null)
        {
            // 只有在战斗阶段才启用NavMeshAgent
            if (GameManager.Instance != null && GameManager.Instance.CurrentState == GameState.Battle)
            {
                _chessPiece.NavMeshAgent.enabled = _originalNavMeshAgentEnabled;
            }
            else
            {
                // 准备阶段保持禁用
                _chessPiece.NavMeshAgent.enabled = false;
            }
        }
        
        // 重置指示器
        if (_lastHighlightedTrigger != null && MapManager.Instance != null)
        {
            MapManager.Instance.ResetIndicatorsColor();
        }
        _lastHighlightedTrigger = null;
        
        // 恢复视觉
        transform.localScale = _originalScale;
        
        // 隐藏指示器
        if (MapManager.Instance != null)
        {
            MapManager.Instance.SetIndicatorsVisible(false);
            MapManager.Instance.ResetIndicatorsColor();
        }
        
        // 隐藏售卖提示
        if (ShopUIManager.Instance != null)
        {
            ShopUIManager.Instance.HideSellHint();
        }
        
        // 处理放置逻辑
        HandleDrop();
    }
    
    /// <summary>
    /// 更新拖拽位置
    /// </summary>
    private void UpdateDragPosition()
    {
        if (InputController.Instance == null) return;
        
        Vector3 mouseWorldPos = InputController.Instance.GetMouseWorldPosition();
        if (mouseWorldPos != Vector3.zero)
        {
            Vector3 pos = mouseWorldPos;
            pos.y = _originalPosition.y + _dragHeight;
            transform.position = pos;
        }
        
        // 更新售卖提示（如果正在显示）
        if (ShopUIManager.Instance != null && _chessPiece != null && _chessPiece.Data != null)
        {
            int sellPrice = CalculateSellPrice(_chessPiece.Data.cost);
            ShopUIManager.Instance.UpdateSellHint(sellPrice);
        }
        
        // 获取当前鼠标下的触发器
        GridTrigger currentTrigger = InputController.Instance.CurrentTrigger;
        
        // 如果触发器改变了，重置上一个指示器
        if (_lastHighlightedTrigger != currentTrigger)
        {
            if (_lastHighlightedTrigger != null && MapManager.Instance != null)
            {
                // 重置上一个指示器颜色
                MapManager.Instance.ResetIndicatorsColor();
            }
            
            // 高亮新的指示器
            if (currentTrigger != null && MapManager.Instance != null)
            {
                MapManager.Instance.HighlightIndicator(currentTrigger.GridType, currentTrigger.GridX, currentTrigger.GridZ);
            }
            
            _lastHighlightedTrigger = currentTrigger;
        }
        // 如果没有触发器，重置所有指示器
        else if (currentTrigger == null && _lastHighlightedTrigger != null && MapManager.Instance != null)
        {
            MapManager.Instance.ResetIndicatorsColor();
            _lastHighlightedTrigger = null;
        }
    }
    
    /// <summary>
    /// 处理放置逻辑
    /// </summary>
    private void HandleDrop()
    {
        if (InputController.Instance == null) return;
        
        // 如果拖到商店区域，进行售卖
        if (IsOverShopArea())
        {
            SellChess();
            return;
        }
        
        GridTrigger targetTrigger = InputController.Instance.CurrentTrigger;
        
        // 如果拖到有效网格，进行部署/移动
        if (targetTrigger != null)
        {
            HandleGridDrop(targetTrigger);
        }
        else
        {
            // 没有有效目标，返回原位置
            ReturnToOriginalPosition();
        }
    }
    
    /// <summary>
    /// 处理网格放置
    /// </summary>
    private void HandleGridDrop(GridTrigger targetTrigger)
    {
        GridType targetType = targetTrigger.GridType;
        Vector2Int targetPos = targetTrigger.GridPosition;
        
        // 如果拖到同一个位置，不做任何操作
        if (_originalGridType == targetType && 
            _originalGridPosition == targetPos)
        {
            ReturnToOriginalPosition();
            return;
        }
        
        // 从备战席部署到战场
        if (_originalGridType == GridType.PlayerInventory && 
            targetType == GridType.BattleField)
        {
            // 战斗和结算阶段：不允许将备战席的棋子部署到战场
            if (GameManager.Instance != null)
            {
                GameState currentState = GameManager.Instance.CurrentState;
                if (currentState == GameState.Battle || currentState == GameState.Result)
                {
                    // 战斗和结算阶段不允许部署到战场，返回原位置
                    ReturnToOriginalPosition();
                    return;
                }
            }
            
            // 检查目标位置是否被占用
            ChessPiece targetChess = GetChessAtBattleFieldPosition(targetPos);
            if (targetChess != null)
            {
                // 目标位置有棋子，交换位置
                SwapBattleFieldAndInventory(targetPos, targetTrigger.GridX, targetChess);
            }
            else
            {
                // 目标位置为空，正常部署
                DeployToBattleField(targetPos);
            }
        }
        // 从战场撤回备战席
        else if (_originalGridType == GridType.BattleField && 
                 targetType == GridType.PlayerInventory)
        {
            // 战斗和结算阶段：不允许将战场上的棋子撤回备战席
            if (GameManager.Instance != null)
            {
                GameState currentState = GameManager.Instance.CurrentState;
                if (currentState == GameState.Battle || currentState == GameState.Result)
                {
                    // 战斗和结算阶段不允许撤回，返回原位置
                    ReturnToOriginalPosition();
                    return;
                }
            }
            
            // 检查目标槽位是否被占用
            ChessPiece targetChess = GetChessAtInventorySlot(targetTrigger.GridX);
            if (targetChess != null)
            {
                // 目标槽位有棋子，交换位置
                SwapBattleFieldAndInventory(_originalGridPosition, targetTrigger.GridX, targetChess);
            }
            else
            {
                // 目标槽位为空，正常撤回
                UndeployToInventory(targetTrigger.GridX);
            }
        }
        // 在备战席内移动
        else if (_originalGridType == GridType.PlayerInventory && 
                 targetType == GridType.PlayerInventory)
        {
            MoveInInventory(targetTrigger.GridX);
        }
        // 在战场内移动
        else if (_originalGridType == GridType.BattleField && 
                 targetType == GridType.BattleField)
        {
            MoveInBattleField(targetPos);
        }
        else
        {
            ReturnToOriginalPosition();
        }
    }
    
    /// <summary>
    /// 部署到战场
    /// </summary>
    private void DeployToBattleField(Vector2Int gridPosition)
    {
        if (DeploymentManager.Instance == null) return;
        
        bool success = DeploymentManager.Instance.DeployChessFromInventory(_chessPiece, gridPosition);
        
        if (!success)
        {
            ReturnToOriginalPosition();
        }
    }
    
    /// <summary>
    /// 撤回备战席
    /// </summary>
    private void UndeployToInventory(int slotIndex)
    {
        if (DeploymentManager.Instance == null) return;
        
        // 传递目标槽位索引
        bool success = DeploymentManager.Instance.UndeployChessToInventory(_chessPiece, slotIndex);
        
        if (!success)
        {
            ReturnToOriginalPosition();
        }
    }
    
    /// <summary>
    /// 在备战席内移动
    /// </summary>
    private void MoveInInventory(int targetSlotIndex)
    {
        if (InventoryManager.Instance == null) return;
        
        int currentSlot = FindCurrentInventorySlot();
        if (currentSlot == -1)
        {
            Debug.LogWarning("Cannot find current inventory slot!");
            ReturnToOriginalPosition();
            return;
        }
        
        // 如果拖到同一个槽位，不做任何操作
        if (currentSlot == targetSlotIndex)
        {
            ReturnToOriginalPosition();
            return;
        }
        
        // 检查目标槽位是否为空
        ChessPiece targetChess = InventoryManager.Instance.GetChessAtSlot(targetSlotIndex);
        if (targetChess != null)
        {
            // 交换位置
            SwapInventoryPositions(targetSlotIndex);
        }
        else
        {
            // 移动到空槽位
            InventoryManager.Instance.RemoveChessFromSlot(currentSlot);
            InventoryManager.Instance.PlaceChessInSlot(_chessPiece, targetSlotIndex);
        }
    }
    
    /// <summary>
    /// 在战场内移动
    /// </summary>
    private void MoveInBattleField(Vector2Int targetPos)
    {
        if (BattleManager.Instance == null) return;
        
        var battleField = BattleManager.Instance.GetBattleField();
        if (battleField == null) return;
        
        // 如果拖到同一个位置，不做任何操作
        if (_originalGridPosition == targetPos)
        {
            ReturnToOriginalPosition();
            return;
        }
        
        // 检查目标位置是否被占用
        ChessPiece targetChess = battleField.GetChessAt(targetPos);
        if (targetChess != null)
        {
            // 交换位置
            SwapBattleFieldPositions(targetPos);
        }
        else
        {
            // 移动到空位置
            battleField.RemoveChess(_originalGridPosition);
            if (battleField.PlaceChess(_chessPiece, targetPos))
            {
                Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(targetPos);
                _chessPiece.transform.position = worldPos;
                _chessPiece.GridPosition = targetPos;
            }
            else
            {
                ReturnToOriginalPosition();
            }
        }
    }
    
    /// <summary>
    /// 交换备战席位置
    /// </summary>
    private void SwapInventoryPositions(int targetSlotIndex)
    {
        int currentSlot = FindCurrentInventorySlot();
        if (currentSlot == -1) return;
        
        ChessPiece targetChess = InventoryManager.Instance.GetChessAtSlot(targetSlotIndex);
        if (targetChess == null) return;
        
        // 移除两个棋子
        InventoryManager.Instance.RemoveChessFromSlot(currentSlot);
        InventoryManager.Instance.RemoveChessFromSlot(targetSlotIndex);
        
        // 交换位置
        InventoryManager.Instance.PlaceChessInSlot(_chessPiece, targetSlotIndex);
        InventoryManager.Instance.PlaceChessInSlot(targetChess, currentSlot);
    }
    
    /// <summary>
    /// 交换战场与备战席的位置
    /// </summary>
    /// <param name="battleFieldPos">战场位置</param>
    /// <param name="inventorySlotIndex">备战席槽位索引</param>
    /// <param name="targetChess">目标位置的棋子（在战场或备战席）</param>
    private void SwapBattleFieldAndInventory(Vector2Int battleFieldPos, int inventorySlotIndex, ChessPiece targetChess)
    {
        if (targetChess == null)
        {
            Debug.LogWarning("Target chess is null!");
            ReturnToOriginalPosition();
            return;
        }
        
        var battleField = BattleManager.Instance?.GetBattleField();
        if (battleField == null)
        {
            Debug.LogError("BattleField is not available!");
            ReturnToOriginalPosition();
            return;
        }
        
        // 当前棋子位置
        Vector2Int currentBattleFieldPos = _originalGridPosition;
        int currentInventorySlot = FindCurrentInventorySlot();
        
        // 情况1：当前棋子在备战席，目标棋子在战场
        if (_originalGridType == GridType.PlayerInventory)
        {
            // 获取目标棋子的战场位置
            Vector2Int targetBattleFieldPos = targetChess.GridPosition;
            
            // 1. 从备战席移除当前棋子
            if (currentInventorySlot != -1 && InventoryManager.Instance != null)
            {
                InventoryManager.Instance.RemoveChessFromSlot(currentInventorySlot);
            }
            
            // 2. 从战场移除目标棋子（通过DeploymentManager）
            if (DeploymentManager.Instance != null)
            {
                // 从战场移除
                battleField.RemoveChess(targetBattleFieldPos);
                // 更新部署列表：移除目标棋子
                DeploymentManager.Instance.RemoveDeployedChess(targetChess);
            }
            
            // 3. 将当前棋子部署到战场
            if (battleField.PlaceChess(_chessPiece, targetBattleFieldPos))
            {
                Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(targetBattleFieldPos);
                _chessPiece.transform.position = worldPos;
                _chessPiece.GridPosition = targetBattleFieldPos;
                
                // 更新人口：移除目标棋子，添加当前棋子
                if (EconomyManager.Instance != null)
                {
                    EconomyManager.Instance.PopulationSystem.RemoveChess(targetChess);
                    EconomyManager.Instance.PopulationSystem.TryDeployChess(_chessPiece);
                }
                
                // 更新部署列表：移除目标棋子，添加当前棋子
                if (DeploymentManager.Instance != null)
                {
                    DeploymentManager.Instance.RemoveDeployedChess(targetChess);
                    DeploymentManager.Instance.AddDeployedChess(_chessPiece);
                }
            }
            else
            {
                Debug.LogError("Failed to place chess at battle field!");
                ReturnToOriginalPosition();
                return;
            }
            
            // 4. 将目标棋子放回备战席
            if (InventoryManager.Instance != null && currentInventorySlot != -1)
            {
                InventoryManager.Instance.PlaceChessInSlot(targetChess, currentInventorySlot);
            }
            
            // 5. 发布事件
            if (EventSystem.Instance != null)
            {
                EventSystem.Instance.Publish(GameEventType.ChessPieceDeployed, new DeploymentData
                {
                    chess = _chessPiece,
                    gridPosition = targetBattleFieldPos
                });
                EventSystem.Instance.Publish(GameEventType.ChessPieceUndeployed, targetChess);
            }
        }
        // 情况2：当前棋子在战场，目标棋子在备战席
        else if (_originalGridType == GridType.BattleField)
        {
            // 1. 从战场移除当前棋子（通过DeploymentManager）
            if (DeploymentManager.Instance != null)
            {
                battleField.RemoveChess(currentBattleFieldPos);
                // 更新部署列表：移除当前棋子
                DeploymentManager.Instance.RemoveDeployedChess(_chessPiece);
            }
            
            // 2. 从备战席移除目标棋子
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.RemoveChessFromSlot(inventorySlotIndex);
            }
            
            // 3. 将当前棋子放回备战席
            if (InventoryManager.Instance != null)
            {
                InventoryManager.Instance.PlaceChessInSlot(_chessPiece, inventorySlotIndex);
            }
            
            // 4. 将目标棋子部署到战场
            if (battleField.PlaceChess(targetChess, currentBattleFieldPos))
            {
                Vector3 worldPos = MapManager.Instance.GetBattleFieldPosition(currentBattleFieldPos);
                targetChess.transform.position = worldPos;
                targetChess.GridPosition = currentBattleFieldPos;
                
                // 更新人口：移除当前棋子，添加目标棋子
                if (EconomyManager.Instance != null)
                {
                    EconomyManager.Instance.PopulationSystem.RemoveChess(_chessPiece);
                    EconomyManager.Instance.PopulationSystem.TryDeployChess(targetChess);
                }
                
                // 更新部署列表：添加目标棋子
                if (DeploymentManager.Instance != null)
                {
                    DeploymentManager.Instance.AddDeployedChess(targetChess);
                }
                
                // 发布事件
                if (EventSystem.Instance != null)
                {
                    EventSystem.Instance.Publish(GameEventType.ChessPieceUndeployed, _chessPiece);
                    EventSystem.Instance.Publish(GameEventType.ChessPieceDeployed, new DeploymentData
                    {
                        chess = targetChess,
                        gridPosition = currentBattleFieldPos
                    });
                }
            }
            else
            {
                Debug.LogError("Failed to place target chess at battle field!");
                ReturnToOriginalPosition();
                return;
            }
        }
        else
        {
            Debug.LogWarning("Invalid swap scenario!");
            ReturnToOriginalPosition();
        }
    }
    
    /// <summary>
    /// 检查棋子是否在战场
    /// </summary>
    private bool IsChessInBattleField(ChessPiece chess)
    {
        if (chess == null || BattleManager.Instance == null) return false;
        
        var battleField = BattleManager.Instance.GetBattleField();
        if (battleField == null) return false;
        
        return battleField.GetChessAt(chess.GridPosition) == chess;
    }
    
    /// <summary>
    /// 检查棋子是否在备战席
    /// </summary>
    private bool IsChessInInventory(ChessPiece chess)
    {
        if (chess == null || InventoryManager.Instance == null) return false;
        
        for (int i = 0; i < InventoryManager.Instance.InventorySize; i++)
        {
            if (InventoryManager.Instance.GetChessAtSlot(i) == chess)
            {
                return true;
            }
        }
        return false;
    }
    
    /// <summary>
    /// 获取战场位置的棋子
    /// </summary>
    private ChessPiece GetChessAtBattleFieldPosition(Vector2Int position)
    {
        if (BattleManager.Instance == null) return null;
        
        var battleField = BattleManager.Instance.GetBattleField();
        if (battleField == null) return null;
        
        return battleField.GetChessAt(position);
    }
    
    /// <summary>
    /// 获取备战席槽位的棋子
    /// </summary>
    private ChessPiece GetChessAtInventorySlot(int slotIndex)
    {
        if (InventoryManager.Instance == null) return null;
        
        return InventoryManager.Instance.GetChessAtSlot(slotIndex);
    }
    
    /// <summary>
    /// 交换战场位置
    /// </summary>
    private void SwapBattleFieldPositions(Vector2Int targetPos)
    {
        var battleField = BattleManager.Instance.GetBattleField();
        if (battleField == null) return;
        
        ChessPiece targetChess = battleField.GetChessAt(targetPos);
        if (targetChess == null) return;
        
        // 交换位置
        battleField.RemoveChess(_originalGridPosition);
        battleField.RemoveChess(targetPos);
        
        battleField.PlaceChess(_chessPiece, targetPos);
        battleField.PlaceChess(targetChess, _originalGridPosition);
        
        // 更新世界位置
        _chessPiece.transform.position = MapManager.Instance.GetBattleFieldPosition(targetPos);
        _chessPiece.GridPosition = targetPos;
        
        targetChess.transform.position = MapManager.Instance.GetBattleFieldPosition(_originalGridPosition);
        targetChess.GridPosition = _originalGridPosition;
    }
    
    /// <summary>
    /// 返回原位置
    /// </summary>
    private void ReturnToOriginalPosition()
    {
        // 根据原始网格类型恢复位置
        if (_originalGridType == GridType.PlayerInventory)
        {
            int slotIndex = FindCurrentInventorySlot();
            if (slotIndex == -1)
            {
                slotIndex = _originalGridPosition.x; // 使用GridX作为槽位索引
            }
            if (MapManager.Instance != null)
            {
                Vector3 pos = MapManager.Instance.GetPlayerInventoryPosition(slotIndex);
                transform.position = pos;
            }
        }
        else if (_originalGridType == GridType.BattleField)
        {
            if (MapManager.Instance != null)
            {
                Vector3 pos = MapManager.Instance.GetBattleFieldPosition(_originalGridPosition);
                transform.position = pos;
            }
        }
        else
        {
            transform.position = _originalPosition;
        }
    }
    
    /// <summary>
    /// 获取当前网格类型
    /// </summary>
    private GridType GetCurrentGridType()
    {
        // 检查是否在备战席
        if (InventoryManager.Instance != null)
        {
            var inventoryChesses = InventoryManager.Instance.GetAllInventoryChesses();
            if (inventoryChesses.Contains(_chessPiece))
            {
                return GridType.PlayerInventory;
            }
        }
        
        // 检查是否在战场
        if (DeploymentManager.Instance != null)
        {
            var deployedChesses = DeploymentManager.Instance.GetDeployedChesses();
            if (deployedChesses.Contains(_chessPiece))
            {
                return GridType.BattleField;
            }
        }
        
        return GridType.PlayerInventory; // 默认
    }
    
    /// <summary>
    /// 查找当前在备战席的槽位
    /// </summary>
    private int FindCurrentInventorySlot()
    {
        if (InventoryManager.Instance == null) return -1;
        
        for (int i = 0; i < InventoryManager.Instance.InventorySize; i++)
        {
            if (InventoryManager.Instance.GetChessAtSlot(i) == _chessPiece)
            {
                return i;
            }
        }
        
        return -1;
    }
    
    /// <summary>
    /// 检查是否在商店区域
    /// </summary>
    private bool IsOverShopArea()
    {
        // 检查是否在商店售卖区域（使用UI RectTransform检测，更可靠）
        if (ShopUIManager.Instance != null)
        {
            return ShopUIManager.Instance.IsPointerOverShopArea();
        }
        
        return false;
    }
    
    /// <summary>
    /// 售卖棋子
    /// </summary>
    private void SellChess()
    {
        if (EconomyManager.Instance == null) return;
        
        EconomyManager.Instance.SellChess(_chessPiece);
    }
    
    /// <summary>
    /// 计算售卖价格（与EconomyManager的逻辑保持一致）
    /// </summary>
    private int CalculateSellPrice(int buyPrice)
    {
        // 售卖价格为购买价格
        return buyPrice;
    }
}

