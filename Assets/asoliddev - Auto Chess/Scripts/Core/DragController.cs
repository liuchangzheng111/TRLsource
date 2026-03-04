using UnityEngine;

/// <summary>
/// 拖拽控制器 - 统一管理拖拽输入和逻辑
/// </summary>
public class DragController : MonoBehaviour
{
    private static DragController _instance;
    public static DragController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<DragController>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("DragController");
                    _instance = go.AddComponent<DragController>();
                }
            }
            return _instance;
        }
    }
    
    private ChessDragHandler _currentDraggedChess;
    private bool _isDragging = false;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
    }
    
    private void Update()
    {
        HandleDragInput();
    }
    
    /// <summary>
    /// 处理拖拽输入
    /// </summary>
    private void HandleDragInput()
    {
        // 检查游戏状态：如果在战斗或结算阶段，只允许拖拽备战席的棋子
        if (GameManager.Instance != null)
        {
            GameState currentState = GameManager.Instance.CurrentState;
            if (currentState == GameState.Battle || currentState == GameState.Result)
            {
                // 战斗和结算阶段：如果正在拖拽战场上的棋子，取消拖拽
                if (_isDragging && _currentDraggedChess != null)
                {
                    // 检查是否在战场（如果不在备战席，就在战场）
                    if (!IsChessInInventory(_currentDraggedChess.ChessPiece))
                    {
                        CancelDrag();
                    }
                }
                // 允许继续拖拽备战席的棋子，所以不return
            }
            else if (currentState != GameState.Preparation)
            {
                // 其他阶段（如GameOver）：取消所有拖拽
                if (_isDragging)
                {
                    CancelDrag();
                }
                return;
            }
        }
        
        // 鼠标按下 - 开始拖拽
        if (Input.GetMouseButtonDown(0))
        {
            // 先检查是否点击了棋子
            // 如果点击了棋子，优先处理拖拽（即使鼠标也在UI上）
            if (InputController.Instance != null && InputController.Instance.CurrentChessPiece != null)
            {
                StartDrag();
            }
            // 如果没有点击棋子，可能是点击了UI按钮，不处理拖拽
        }
        
        // 鼠标抬起 - 停止拖拽
        if (Input.GetMouseButtonUp(0))
        {
            StopDrag();
        }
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
    /// 开始拖拽
    /// </summary>
    private void StartDrag()
    {
        if (InputController.Instance == null) return;
        
        // 检查是否点击了棋子
        ChessPiece clickedChess = InputController.Instance.CurrentChessPiece;
        if (clickedChess == null) return;
        
        // 只允许拖拽玩家方的棋子
        if (!clickedChess.IsPlayerSide)
        {
            return;
        }
        
        // 获取拖拽处理器（购买时已自动添加）
        ChessDragHandler dragHandler = clickedChess.GetComponent<ChessDragHandler>();
        if (dragHandler == null)
        {
            // 如果没有拖拽处理器，使用辅助方法确保组件存在
            ChessPieceHelper.EnsureRequiredComponents(clickedChess.gameObject);
            dragHandler = clickedChess.GetComponent<ChessDragHandler>();
            
            if (dragHandler == null)
            {
                Debug.LogWarning($"ChessPiece {clickedChess.name} does not have ChessDragHandler component!");
                return;
            }
        }
        
        // 开始拖拽
        dragHandler.StartDrag();
        _currentDraggedChess = dragHandler;
        _isDragging = true;
    }
    
    /// <summary>
    /// 停止拖拽
    /// </summary>
    private void StopDrag()
    {
        if (_currentDraggedChess != null)
        {
            _currentDraggedChess.StopDrag();
            _currentDraggedChess = null;
        }
        
        _isDragging = false;
    }
    
    /// <summary>
    /// 取消拖拽
    /// </summary>
    private void CancelDrag()
    {
        if (_currentDraggedChess != null)
        {
            _currentDraggedChess.StopDrag();
            _currentDraggedChess = null;
        }
        
        _isDragging = false;
    }
}

