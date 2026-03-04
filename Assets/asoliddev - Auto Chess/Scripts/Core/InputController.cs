using UnityEngine;

/// <summary>
/// 输入控制器 - 处理鼠标输入和射线检测
/// </summary>
public class InputController : MonoBehaviour
{
    private static InputController _instance;
    public static InputController Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<InputController>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("InputController");
                    _instance = go.AddComponent<InputController>();
                }
            }
            return _instance;
        }
    }
    
    [Header("射线检测设置")]
    [SerializeField] private LayerMask _triggerLayerMask = -1;
    [SerializeField] private float _raycastDistance = 100f;
    
    [Header("调试")]
    [SerializeField] private bool _showDebugRay = false;
    
    // 当前鼠标下的触发器信息
    private GridTrigger _currentTrigger;
    private ChessPiece _currentChessPiece;
    
    public GridTrigger CurrentTrigger => _currentTrigger;
    public ChessPiece CurrentChessPiece => _currentChessPiece;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        // 如果没有设置LayerMask，使用默认的Triggers层
        if (_triggerLayerMask.value == -1)
        {
            int triggerLayer = LayerMask.NameToLayer("Triggers");
            if (triggerLayer != -1)
            {
                _triggerLayerMask = 1 << triggerLayer;
            }
        }
    }
    
    private void Update()
    {
        UpdateRaycast();
        HandleRightClick();
    }
    
    /// <summary>
    /// 处理右键点击
    /// </summary>
    private void HandleRightClick()
    {
        // 检测右键点击
        if (Input.GetMouseButtonDown(1)) // 1 = 右键
        {
            // 如果点击了UI，不处理
            //if (IsPointerOverUI())
            //{
            //    return;
            //}
            
            // 如果点击了棋子，显示详情
            if (_currentChessPiece != null)
            {
                if (EventSystem.Instance != null)
                {
                    EventSystem.Instance.Publish(GameEventType.ShowChessInfo, _currentChessPiece);
                }
            }
            else
            {
                // 点击空白区域，隐藏详情
                if (EventSystem.Instance != null)
                {
                    EventSystem.Instance.Publish(GameEventType.HideChessInfo, null);
                }
            }
        }
    }
    
    /// <summary>
    /// 更新射线检测
    /// </summary>
    private void UpdateRaycast()
    {
        _currentTrigger = null;
        _currentChessPiece = null;
        
        // 创建从摄像机到鼠标位置的射线
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        // 检测触发器
        if (Physics.Raycast(ray, out hit, _raycastDistance, _triggerLayerMask, QueryTriggerInteraction.Collide))
        {
            GridTrigger trigger = hit.collider.GetComponent<GridTrigger>();
            if (trigger != null)
            {
                _currentTrigger = trigger;
            }
        }
        
        // 检测棋子（使用不同的Layer）
        int chessLayer = LayerMask.NameToLayer("Default");
        if (chessLayer != -1)
        {
            LayerMask chessLayerMask = 1 << chessLayer;
            if (Physics.Raycast(ray, out hit, _raycastDistance, chessLayerMask))
            {
                ChessPiece chess = hit.collider.GetComponent<ChessPiece>();
                if (chess != null)
                {
                    _currentChessPiece = chess;
                }
            }
        }
        
        // 调试显示射线
        if (_showDebugRay)
        {
            Debug.DrawRay(ray.origin, ray.direction * _raycastDistance, Color.red);
        }
    }
    
    /// <summary>
    /// 获取鼠标世界位置（在地面上）
    /// </summary>
    public Vector3 GetMouseWorldPosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        
        // 检测地面（Y=0的平面）
        Plane groundPlane = new Plane(Vector3.up, Vector3.zero);
        float distance;
        if (groundPlane.Raycast(ray, out distance))
        {
            return ray.GetPoint(distance);
        }
        
        return Vector3.zero;
    }
    
    /// <summary>
    /// 检查是否点击了UI
    /// </summary>
    public bool IsPointerOverUI()
    {
        return UnityEngine.EventSystems.EventSystem.current != null && 
               UnityEngine.EventSystems.EventSystem.current.IsPointerOverGameObject();
    }
}

