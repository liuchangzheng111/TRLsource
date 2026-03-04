using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 世界空间Canvas管理器 - 管理血条和浮动文本等World Space UI
/// </summary>
public class WorldCanvasManager : MonoBehaviour
{
    private static WorldCanvasManager _instance;
    public static WorldCanvasManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<WorldCanvasManager>();
            }
            return _instance;
        }
    }
    
    [Header("Canvas设置")]
    [Tooltip("World Space Canvas（用于显示血条等UI）")]
    [SerializeField] private Canvas _worldCanvas;
    
    [Header("预制体")]
    [Tooltip("血条预制体")]
    [SerializeField] private GameObject _healthBarPrefab;
    
    [Tooltip("浮动文本预制体（伤害数字等）")]
    [SerializeField] private GameObject _floatingTextPrefab;

    public Canvas WorldCanvas => _worldCanvas;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        // 如果没有指定Canvas，尝试查找或创建
        if (_worldCanvas == null)
        {
            _worldCanvas = FindObjectOfType<Canvas>();
            if (_worldCanvas == null || _worldCanvas.renderMode != RenderMode.WorldSpace)
            {
                // 创建World Space Canvas
                GameObject canvasGO = new GameObject("WorldCanvas");
                _worldCanvas = canvasGO.AddComponent<Canvas>();
                _worldCanvas.renderMode = RenderMode.WorldSpace;
                _worldCanvas.worldCamera = Camera.main;
                
                // 添加CanvasScaler（可选）
                CanvasScaler scaler = canvasGO.AddComponent<CanvasScaler>();
                scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
                scaler.referenceResolution = new Vector2(1920, 1080);
                
                // 添加GraphicRaycaster（可选）
                canvasGO.AddComponent<UnityEngine.UI.GraphicRaycaster>();
            }
        }
    }
    
    /// <summary>
    /// 为棋子创建血条
    /// </summary>
    /// <param name="chessPiece">棋子对象</param>
    /// <returns>血条组件</returns>
    public ChessHealthBar CreateHealthBar(ChessPiece chessPiece)
    {
        if (chessPiece == null)
        {
            Debug.LogError("WorldCanvasManager: Cannot create health bar for null chessPiece!");
            return null;
        }
        
        if (_healthBarPrefab == null)
        {
            Debug.LogError("WorldCanvasManager: HealthBar prefab is not assigned!");
            return null;
        }
        
        if (_worldCanvas == null)
        {
            Debug.LogError("WorldCanvasManager: WorldCanvas is not assigned!");
            return null;
        }
        
        // 实例化血条预制体
        GameObject healthBarGO = Instantiate(_healthBarPrefab);
        healthBarGO.transform.SetParent(_worldCanvas.transform, false);
        
        // 获取或添加ChessHealthBar组件
        ChessHealthBar healthBar = healthBarGO.GetComponent<ChessHealthBar>();
        if (healthBar == null)
        {
            healthBar = healthBarGO.AddComponent<ChessHealthBar>();
        }
        
        // 初始化血条
        healthBar.Initialize(chessPiece);
        
        return healthBar;
    }
    
    /// <summary>
    /// 创建浮动文本（伤害数字等）
    /// </summary>
    /// <param name="position">世界位置</param>
    /// <param name="text">文本内容</param>
    /// <param name="color">文本颜色</param>
    public void CreateFloatingText(Vector3 position, string text, Color color)
    {
        if (_floatingTextPrefab == null || _worldCanvas == null) return;
        
        // TODO: 实现浮动文本
        // GameObject floatingTextGO = Instantiate(_floatingTextPrefab);
        // floatingTextGO.transform.SetParent(_worldCanvas.transform, false);
        // floatingTextGO.transform.position = position;
        // 
        // FloatingText floatingText = floatingTextGO.GetComponent<FloatingText>();
        // if (floatingText != null)
        // {
        //     floatingText.Initialize(text, color);
        // }
    }
}

