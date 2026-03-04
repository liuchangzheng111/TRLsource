using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 羁绊详情浮动窗口控制器
/// </summary>
public class ChainTooltipUI : MonoBehaviour
{
    [Header("浮动窗口组件")]
    [SerializeField] private GameObject _tooltipPanel;
    [SerializeField] private TextMeshProUGUI _titleText;
    [SerializeField] private TextMeshProUGUI _descriptionText;
    [SerializeField] private TextMeshProUGUI _levelsText;
    [SerializeField] private Image _iconImage;
    [SerializeField] private GameObject _membersContainer; // 羁绊成员容器
    [SerializeField] private GameObject _membersUIPrefab; // 羁绊成员UI预制件

    [Header("位置设置")]
    [Tooltip("Tooltip是否跟随鼠标")]
    [SerializeField] private bool _followMouse = true;
    
    [Tooltip("鼠标偏移量（像素）")]
    [SerializeField] private Vector2 _mouseOffset = new Vector2(10f, -10f);
    
    [Tooltip("Tooltip的RectTransform（用于位置设置）")]
    [SerializeField] private RectTransform _tooltipRectTransform;

    [Header("数据引用")]
    [SerializeField] private GameData _gameData;

    private bool _isVisible = false;
    private ChessChainType _currentChainType;
    private Canvas _parentCanvas;

    private List<ChessData> _members = new List<ChessData>();
    private List<KeyValuePair<ChessData, bool>> _existMembers = new List<KeyValuePair<ChessData, bool>>();
    
    private void Start()
    {
        //初始化时隐藏浮动窗口
        if (_tooltipPanel != null)
        {
            HideTooltip();
        }

        // 获取Canvas引用（用于坐标转换）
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

        // 订阅事件，当羁绊更新时刷新显示
        SubscribeToEvents();
    }

    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }

    private void SubscribeToEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Subscribe(GameEventType.ChessPieceDeployed, OnChainUpdate);
            EventSystem.Instance.Subscribe(GameEventType.ChessPieceUndeployed, OnChainUpdate);
            EventSystem.Instance.Subscribe(GameEventType.ChessPieceDeath, OnChainUpdate);
        }
    }

    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceDeployed, OnChainUpdate);
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceUndeployed, OnChainUpdate);
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceDeath, OnChainUpdate);
        }
    }

    /// <summary>
    /// 羁绊更新事件回调
    /// </summary>
    private void OnChainUpdate(object data)
    {
        // 如果当前正在显示羁绊详情，刷新显示
        if (_isVisible && _currentChainType != null)
        {
            UpdateContent(_currentChainType);
        }
    }
    
    /// <summary>
    /// 显示羁绊详情浮动窗口
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    /// <param name="mousePosition">鼠标位置（屏幕坐标）</param>
    public void ShowTooltip(ChessChainType chainType, Vector2? mousePosition = null)
    {
        if (_tooltipPanel == null || chainType == null)
        {
            return;
        }
        
        _currentChainType = chainType;
        
        // 更新内容
        UpdateContent(chainType);
        
        // 设置位置（如果启用跟随鼠标）
        if (_followMouse && _tooltipRectTransform != null)
        {
            Vector2 screenPosition = mousePosition ?? Input.mousePosition;
            SetTooltipPosition(screenPosition);
        }
        
        // 显示浮动窗口
        _tooltipPanel.SetActive(true);
        _isVisible = true;
    }
    
    /// <summary>
    /// 设置Tooltip位置
    /// </summary>
    /// <param name="mouseScreenPosition">鼠标屏幕坐标</param>
    private void SetTooltipPosition(Vector2 mouseScreenPosition)
    {
        if (_tooltipRectTransform == null || _parentCanvas == null) return;
        
        Vector2 localPoint;
        
        // 根据Canvas的渲染模式转换坐标
        if (_parentCanvas.renderMode == RenderMode.ScreenSpaceOverlay)
        {
            // ScreenSpaceOverlay模式：直接使用屏幕坐标
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _parentCanvas.transform as RectTransform,
                mouseScreenPosition + _mouseOffset,
                null,
                out localPoint
            );
        }
        else
        {
            // ScreenSpaceCamera或WorldSpace模式：需要相机
            Camera camera = _parentCanvas.worldCamera ?? Camera.main;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(
                _parentCanvas.transform as RectTransform,
                mouseScreenPosition + _mouseOffset,
                camera,
                out localPoint
            );
        }
        
        // 设置位置
        _tooltipRectTransform.localPosition = localPoint;
        
        // 确保Tooltip不超出屏幕边界
        ClampToScreen();
    }
    
    /// <summary>
    /// 限制Tooltip在屏幕内
    /// </summary>
    private void ClampToScreen()
    {
        if (_tooltipRectTransform == null || _parentCanvas == null) return;
        
        RectTransform canvasRect = _parentCanvas.transform as RectTransform;
        Rect tooltipRect = _tooltipRectTransform.rect;
        
        Vector3[] tooltipCorners = new Vector3[4];
        _tooltipRectTransform.GetWorldCorners(tooltipCorners);
        
        Vector3[] canvasCorners = new Vector3[4];
        canvasRect.GetWorldCorners(canvasCorners);
        
        // 计算偏移量
        float offsetX = 0f;
        float offsetY = 0f;
        
        // 检查右边界
        if (tooltipCorners[2].x > canvasCorners[2].x)
        {
            offsetX = canvasCorners[2].x - tooltipCorners[2].x;
        }
        
        // 检查左边界
        if (tooltipCorners[0].x < canvasCorners[0].x)
        {
            offsetX = canvasCorners[0].x - tooltipCorners[0].x;
        }
        
        // 检查上边界
        if (tooltipCorners[2].y > canvasCorners[2].y)
        {
            offsetY = canvasCorners[2].y - tooltipCorners[2].y;
        }
        
        // 检查下边界
        if (tooltipCorners[0].y < canvasCorners[0].y)
        {
            offsetY = canvasCorners[0].y - tooltipCorners[0].y;
        }
        
        // 应用偏移
        if (offsetX != 0f || offsetY != 0f)
        {
            Vector2 currentPos = _tooltipRectTransform.localPosition;
            _tooltipRectTransform.localPosition = new Vector2(
                currentPos.x + offsetX,
                currentPos.y + offsetY
            );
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
    /// 隐藏羁绊详情浮动窗口
    /// </summary>
    public void HideTooltip()
    {
        if (_tooltipPanel != null)
        {
            _tooltipPanel.SetActive(false);
        }

        _isVisible = false;
        _currentChainType = null;
        _members.Clear();
        _existMembers.Clear();
    }
    
    /// <summary>
    /// 更新浮动窗口内容
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    private void UpdateContent(ChessChainType chainType)
    {
        if (chainType == null) return;

        //获取羁绊成员
        GetChainMembers(chainType);

        //获取场上的羁绊成员
        CheckExistMembers(chainType);

        //更新标题
        if (_titleText != null)
        {
            _titleText.text = chainType.displayName;
        }
        
        //更新描述
        if (_descriptionText != null)
        {
            _descriptionText.text = GetChainDescription(chainType);
        }
        
        //更新等级信息
        if (_levelsText != null)
        {
            _levelsText.text = GetChainLevelsText(chainType);
        }
        
        //更新图标
        if (_iconImage != null)
        {
            _iconImage.sprite = chainType.icon;
        }

        //更新羁绊成员图像
        if (_membersContainer != null && _members.Count != 0)
        {
            //清除现有的UI
            foreach (Transform child in _membersContainer.transform)
            {
                Destroy(child.gameObject);
            }

            foreach (var item in _existMembers)
            {
                GameObject membersUI = Instantiate(_membersUIPrefab, _membersContainer.transform);
                ChainUIHelper.UpdateMemberUI(membersUI, item.Key, item.Value);
            }
        }
    }

    /// <summary>
    /// 获取在场上的羁绊成员（包括死亡的棋子）
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    private void CheckExistMembers(ChessChainType chainType)
    {
        if (chainType == null) return;

        // 获取所有已部署的棋子（包括死亡的）
        List<ChessPiece> allDeployedChesses = new List<ChessPiece>();
        
        // 优先从DeploymentManager获取（包含死亡的棋子）
        if (DeploymentManager.Instance != null)
        {
            allDeployedChesses.AddRange(DeploymentManager.Instance.GetDeployedChesses());
        }

        _existMembers.Clear();
        foreach (var memberData in _members)
        {
            // 检查是否有已部署的棋子（包括死亡的）属于该羁绊类型
            // 通过棋子名称和羁绊类型匹配
            bool isDeployed = allDeployedChesses.Any(chess => 
                chess != null && 
                chess.Data != null && 
                chess.Data.chessName == memberData.chessName &&
                (chess.Data.type1 == chainType || 
                 chess.Data.type2 == chainType || 
                 chess.Data.type3 == chainType));
            
            _existMembers.Add(new KeyValuePair<ChessData, bool>(memberData, isDeployed));
        }
    }

    /// <summary>
    /// 获取羁绊成员（按费用从小到大排序）
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    private void GetChainMembers(ChessChainType chainType)
    {
        if (chainType == null || _gameData == null) return;

        _members = _gameData.GetAllChessData()
            .Where(c => IsMember(c, chainType))
            .OrderBy(c => c.cost)
            .ToList();
    }

    /// <summary>
    /// 是否是羁绊成员
    /// </summary>
    /// <param name="chessData">棋子数据</param>
    /// <param name="chainType">羁绊类型</param>
    /// <returns>是否是成员</returns>
    private bool IsMember(ChessData chessData, ChessChainType chainType)
    {
        if (chessData == null || chainType == null) return false;

        return chessData.type1 == chainType || 
               chessData.type2 == chainType || 
               chessData.type3 == chainType;
    }

    /// <summary>
    /// 获取羁绊描述
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    /// <returns>羁绊描述</returns>
    private string GetChainDescription(ChessChainType chainType)
    {
        if (chainType == null) return "";

        // 优先使用ScriptableObject中的描述
        if (!string.IsNullOrEmpty(chainType.description))
        {
            return chainType.description;
        }

        // 如果没有配置描述，返回默认文本
        return "羁绊效果描述";
    }
    
    /// <summary>
    /// 获取羁绊等级文本（根据实际激活层数高亮显示）
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    /// <returns>等级文本</returns>
    private string GetChainLevelsText(ChessChainType chainType)
    {
        if (chainType == null || chainType.chain == null) return "";

        // 获取当前羁绊的实际数量
        int currentChainCount = 0;
        
        if (ChainManager.Instance != null)
        {
            currentChainCount = ChainManager.Instance.GetChainCount(chainType, true); // 玩家方
        }

        // 优先使用ScriptableObject中的层级描述
        if (chainType.chainLevelDescription != null && chainType.chainLevelDescription.Length > 0)
        {
            string levelsText = "";
            
            // 如果有chainEnable数组，使用它来判断每个等级是否激活
            if (chainType.chain.chainEnable != null && chainType.chain.chainEnable.Length > 0)
            {
                // 确保数组长度匹配
                int maxLength = Mathf.Min(chainType.chainLevelDescription.Length, chainType.chain.chainEnable.Length);
                
                for (int i = 0; i < maxLength; i++)
                {
                    int requiredCount = chainType.chain.chainEnable[i];
                    
                    // 如果当前数量达到或超过此等级的要求，高亮显示
                    if (currentChainCount >= requiredCount)
                    {
                        levelsText += $"<color=green>{chainType.chainLevelDescription[i]}</color>";
                    }
                    else
                    {
                        levelsText += chainType.chainLevelDescription[i];
                    }
                    
                    if (i < maxLength - 1)
                    {
                        levelsText += "\r\n";
                    }
                }
            }
            else
            {
                // 如果没有chainEnable数组，使用激活等级来判断
                int activeLevel = 0;
                if (ChainManager.Instance != null)
                {
                    activeLevel = ChainManager.Instance.GetActiveChainLevel(chainType, true);
                }
                
                for (int i = 0; i < chainType.chainLevelDescription.Length; i++)
                {
                    // 如果当前激活等级大于等于此等级，高亮显示
                    if (activeLevel > 0 && i + 1 <= activeLevel)
                    {
                        levelsText += $"<color=green>{chainType.chainLevelDescription[i]}</color>";
                    }
                    else
                    {
                        levelsText += chainType.chainLevelDescription[i];
                    }
                    
                    if (i < chainType.chainLevelDescription.Length - 1)
                    {
                        levelsText += "\r\n";
                    }
                }
            }
            
            return levelsText;
        }

        // 如果没有配置层级描述，根据chainEnable数组生成描述
        if (chainType.chain.chainEnable != null && chainType.chain.chainEnable.Length > 0)
        {
            string levelsText = "";
            for (int i = 0; i < chainType.chain.chainEnable.Length; i++)
            {
                int requiredCount = chainType.chain.chainEnable[i];
                int levelNumber = i + 1;
                
                // 如果当前数量达到或超过此等级的要求，高亮显示
                if (currentChainCount >= requiredCount)
                {
                    levelsText += $"<color=green>{requiredCount}：激活等级 {levelNumber}</color>";
                }
                else
                {
                    levelsText += $"{requiredCount}：激活等级 {levelNumber}";
                }
                
                if (i < chainType.chain.chainEnable.Length - 1)
                {
                    levelsText += "\r\n";
                }
            }
            return levelsText;
        }

        return "";
    }
    
    /// <summary>
    /// 检查浮动窗口是否可见
    /// </summary>
    /// <returns>是否可见</returns>
    public bool IsVisible()
    {
        return _isVisible;
    }
    
    /// <summary>
    /// 获取当前显示的羁绊类型
    /// </summary>
    /// <returns>当前羁绊类型</returns>
    public ChessChainType GetCurrentChainType()
    {
        return _currentChainType;
    }
}
