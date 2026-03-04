using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 可滚动的羁绊栏控制器
/// </summary>
public class ScrollableChainBar : MonoBehaviour
{
    [Header("UI组件")]
    [SerializeField] private GameObject _chainContainer; //羁绊容器
    [SerializeField] private GameObject _chainUIPrefab; //羁绊UI预制件
    [SerializeField] private ScrollRect _scrollRect; //滚动视图
    
    [Header("设置")]
    [SerializeField] private int _maxVisibleChains = 6; //最大可见羁绊数量
    [SerializeField] private float _scrollSpeed = 10f; //滚动速度
    
    [Header("羁绊详情面板")]
    [SerializeField] private ChainTooltipUI _chainTooltipUI;
    
    [Header("数据引用")]
    [SerializeField] private GameData _gameData;

    [Header("特殊羁绊边框")]
    [SerializeField] private Sprite _chainFrame;

    [Header("颜色指定")]
    [SerializeField] private Color _colorLow;
    [SerializeField] private Color _colorMiddle;
    [SerializeField] private Color _colorHigh;
    [SerializeField] private Color _colorTop;
    [SerializeField] private Color _colorFade;

    [Header("颜色指定的羁绊层级阈值")]
    [SerializeField] private int _middleLevel;
    [SerializeField] private int _highLevel;
    [SerializeField] private int _topLevel;

    private List<GameObject> _chainUIList = new List<GameObject>(); //所有羁绊UI列表
    private List<KeyValuePair<ChessChainType, int>> _chainCounts = new List<KeyValuePair<ChessChainType, int>>(); //激活的羁绊列表
    private int _currentStartIndex = 0; //当前显示的起始索引
    
    private RectTransform _scrollRectTransform; //滚动区域的RectTransform
    private Camera _uiCamera; //UI相机（用于坐标转换）

    private void Start()
    {
        //初始化滚动视图
        if (_scrollRect == null)
        {
            _scrollRect = _chainContainer.GetComponent<ScrollRect>();
        }
        
        //创建羁绊UI预制件
        CreateChainUIPrefabs();

        //获取滚动区域的RectTransform
        if (_scrollRect != null)
        {
            _scrollRectTransform = _scrollRect.GetComponent<RectTransform>();

            //获取UI相机
            Canvas canvas = _scrollRect.GetComponentInParent<Canvas>();
            if (canvas != null)
            {
                if (canvas.renderMode == RenderMode.ScreenSpaceOverlay)
                {
                    _uiCamera = null;
                }
                else
                {
                    _uiCamera = canvas.worldCamera;
                }
            }
        }

        // 订阅事件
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
            EventSystem.Instance.Subscribe(GameEventType.UIUpdate, OnUIUpdate);
            EventSystem.Instance.Subscribe(GameEventType.ChessPieceDeployed, OnChainUpdate);
            EventSystem.Instance.Subscribe(GameEventType.ChessPieceUndeployed, OnChainUpdate);
            EventSystem.Instance.Subscribe(GameEventType.PreparationPhaseStart, OnChainUpdate);
            EventSystem.Instance.Subscribe(GameEventType.ChainActivated, OnChainUpdate);
            EventSystem.Instance.Subscribe(GameEventType.ChainDeactivated, OnChainUpdate);
            EventSystem.Instance.Subscribe(GameEventType.ChainLevelChanged, OnChainUpdate);
        }
    }

    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.UIUpdate, OnUIUpdate);
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceDeployed, OnChainUpdate);
            EventSystem.Instance.Unsubscribe(GameEventType.ChessPieceUndeployed, OnChainUpdate);
            EventSystem.Instance.Unsubscribe(GameEventType.PreparationPhaseStart, OnChainUpdate);
            EventSystem.Instance.Unsubscribe(GameEventType.ChainActivated, OnChainUpdate);
            EventSystem.Instance.Unsubscribe(GameEventType.ChainDeactivated, OnChainUpdate);
            EventSystem.Instance.Unsubscribe(GameEventType.ChainLevelChanged, OnChainUpdate);
        }
    }

    private void OnUIUpdate(object data)
    {
        string updateType = data as string;
        if (updateType == "ChainUpdate")
        {
            UpdateChains();
        }
    }

    private void OnChainUpdate(object data)
    {
        UpdateChains();
    }
    
    private void Update()
    {
        //检测鼠标滚轮输入
        float scrollInput = Input.GetAxis("Mouse ScrollWheel");
        if (scrollInput != 0 && _chainCounts.Count > _maxVisibleChains)
        {
            HandleScrollInput(scrollInput);
        }
    }
    
    /// <summary>
    /// 创建羁绊UI预制件
    /// </summary>
    private void CreateChainUIPrefabs()
    {
        if (_chainContainer == null) return;

        //清除现有的UI
        foreach (Transform child in _chainContainer.transform)
        {
            Destroy(child.gameObject);
        }
        _chainUIList.Clear();
        
        //创建最大数量的UI预制件
        for (int i = 0; i < _maxVisibleChains; i++)
        {
            if (_chainUIPrefab != null)
            {
                GameObject chainUI = Instantiate(_chainUIPrefab, _chainContainer.transform);
                chainUI.SetActive(false);
                _chainUIList.Add(chainUI);
            }
        }
    }
    
    /// <summary>
    /// 处理滚轮输入
    /// </summary>
    /// <param name="scrollInput">滚轮输入值</param>
    private void HandleScrollInput(float scrollInput)
    {
        //检查鼠标是否在当前滚动区域内
        if (!IsMouseOverScrollArea())
        {
            return; //不在区域内，不处理滚动
        }

        if (scrollInput > 0) //向上滚动
        {
            if (_currentStartIndex > 0)
            {
                _currentStartIndex--;
                UpdateVisibleChains();
            }
        }
        else if (scrollInput < 0) //向下滚动
        {
            if (_currentStartIndex + _maxVisibleChains < _chainCounts.Count)
            {
                _currentStartIndex++;
                UpdateVisibleChains();
            }
        }
    }

    /// <summary>
    /// 判断鼠标是否在当前滚动区域内
    /// </summary>
    private bool IsMouseOverScrollArea()
    {
        if (_scrollRectTransform == null) return false;

        return RectTransformUtility.RectangleContainsScreenPoint(
            _scrollRectTransform,
            Input.mousePosition,
            _uiCamera
        );
    }

    /// <summary>
    /// 更新羁绊显示
    /// </summary>
    public void UpdateChains()
    {
        _chainCounts.Clear();

        if (ChainManager.Instance == null) return;

        // 获取所有羁绊数据
        Dictionary<ChessChainType, int> chainCountsDict = ChainManager.Instance.GetChainCountsBySide(true);
        Dictionary<ChessChainType, int> activeChainsDict = ChainManager.Instance.GetActiveChains(true);
        Dictionary<ChessChainType, int> inactiveChainsDict = ChainManager.Instance.GetInactiveChains(true);
        
        if (chainCountsDict == null || chainCountsDict.Count == 0)
        {
            _currentStartIndex = 0;
            UpdateVisibleChains();
            return;
        }

        // 构建排序数据：为每个羁绊计算排序优先级
        // 排序规则：
        // 1. 特殊羁绊优先（无论激活状态，内部按激活层数降序）
        // 2. 然后是已激活的羁绊（非特殊，按羁绊计数降序）
        // 3. 最后是未激活的羁绊（非特殊）
        // 4. 在相同类别内，特殊羁绊按激活层数降序，已激活羁绊按计数降序
        _chainCounts = chainCountsDict
            .Select(kvp => new
            {
                ChainType = kvp.Key,
                Count = kvp.Value,
                ActiveLevel = activeChainsDict != null && activeChainsDict.ContainsKey(kvp.Key) 
                    ? activeChainsDict[kvp.Key] 
                    : 0,
                IsSpecial = kvp.Key != null && kvp.Key.isSpecialChain
            })
            .OrderByDescending(x => GetChainSortPriority(x.IsSpecial, x.ActiveLevel))
            .ThenByDescending(x => x.IsSpecial ? x.ActiveLevel : x.Count) // 特殊羁绊按激活层数，已激活羁绊按计数
            .Select(x => new KeyValuePair<ChessChainType, int>(x.ChainType, x.Count))
            .ToList();

        // 重置起始索引
        _currentStartIndex = 0;
        
        // 更新可见羁绊
        UpdateVisibleChains();
    }
    
    /// <summary>
    /// 计算羁绊的排序优先级
    /// </summary>
    /// <param name="isSpecial">是否为特殊羁绊</param>
    /// <param name="activeLevel">激活等级（0表示未激活）</param>
    /// <returns>排序优先级值（越大越靠前）</returns>
    private int GetChainSortPriority(bool isSpecial, int activeLevel)
    {
        if (isSpecial)
        {
            // 特殊羁绊优先，内部按激活层数排序
            return 1000 + activeLevel;
        }
        else if (activeLevel > 0)
        {
            // 已激活的羁绊其次（ThenByDescending 会按计数排序）
            return 500;
        }
        else
        {
            // 未激活的羁绊最后
            return 0;
        }
    }
    
    /// <summary>
    /// 更新可见的羁绊
    /// </summary>
    private void UpdateVisibleChains()
    {
        //隐藏所有羁绊UI
        foreach (GameObject chainUI in _chainUIList)
        {
            if (chainUI != null)
            {
                chainUI.SetActive(false);
            }
        }
        
        //显示当前可见的羁绊
        for (int i = 0; i < _maxVisibleChains && i + _currentStartIndex < _chainCounts.Count; i++)
        {
            int chainIndex = i + _currentStartIndex;
            KeyValuePair<ChessChainType, int> chain = _chainCounts[chainIndex];
            
            GameObject chainUI = _chainUIList[i];
            if (chainUI != null && chain.Value > 0)
            {
                chainUI.SetActive(true);
                
                //更新羁绊信息
                UpdateChainUI(chainUI, chain.Key, chain.Value);

                //添加鼠标悬停事件
                AddHoverEvents(chainUI, chain.Key);
            }
        }
    }
    
    /// <summary>
    /// 更新单个羁绊UI
    /// </summary>
    /// <param name="chainUI">羁绊UI对象</param>
    /// <param name="chainType">羁绊类型</param>
    /// <param name="count">羁绊数量</param>
    private void UpdateChainUI(GameObject chainUI, ChessChainType chainType, int count)
    {
        if (chainUI == null || chainType == null) return;

        // 使用 ChainUIElement 组件（如果存在）
        ChainUIElement chainElement = chainUI.GetComponent<ChainUIElement>();
        if (chainElement == null)
        {
            Debug.Log("chainElement == null");
            return;
        }
        else 
        {
            chainElement.UpdateChainUI(chainType, count);
            UpdateChainUIBackgroundColor(chainUI, chainType, count);
            return;
        }

        
    }

    /// <summary>
    /// 更新羁绊UI背景颜色和特殊羁绊框架
    /// </summary>
    private void UpdateChainUIBackgroundColor(GameObject chainUI, ChessChainType chainType, int currentCount)
    {
        if (chainUI == null || chainType == null) return;

        ChainUIElement chainElement = chainUI.GetComponent<ChainUIElement>();
        if (chainElement == null)
        {
            Debug.Log("chainElement == null");
            return;
        }

        Color[] colorEnum = {
            _colorFade,
            _colorLow,
            _colorMiddle,
            _colorHigh,
            _colorTop
        };
        int colorMax = chainType.chain.chainColorMax;

        // 特殊羁绊
        if (chainType.isSpecialChain)
        {
            chainElement.SetColor(Color.white, Color.white);
            chainElement.SetSpecialChainSprite(_chainFrame);
            return;
        }

        // 普通羁绊
        for (int i = 0; i < colorMax; i++)
        {
            int ColorLevel = chainType.chain.chainColorChange[i];
            
            // 未激活
            if (i == 0 && currentCount < ColorLevel)
            {
                chainElement.SetColor(Color.clear, _colorFade);
                return;
            }

            //已激活
            else if (currentCount < ColorLevel)
            {
                chainElement.SetColor(colorEnum[i], Color.white);
                return;
            }
            //最高级激活
            else if (currentCount >= ColorLevel && i == colorMax - 1)
            {
                chainElement.SetColor(colorEnum[colorMax], Color.white);               
            }
        }
        return;
    }

    /// <summary>
    /// 添加鼠标悬停事件
    /// </summary>
    /// <param name="chainUI">羁绊UI对象</param>
    /// <param name="chainType">羁绊类型</param>
    private void AddHoverEvents(GameObject chainUI, ChessChainType chainType)
    {
        if (chainUI == null || chainType == null) return;

        //获取或添加 ChainIconTrigger 组件
        ChainIconTrigger trigger = chainUI.GetComponent<ChainIconTrigger>();
        if (trigger == null)
        {
            trigger = chainUI.AddComponent<ChainIconTrigger>();
        }

        //设置引用
        if (trigger != null)
        {
            trigger.chainType = chainType;
            trigger.chainTooltipUI = _chainTooltipUI;
            trigger.gameData = _gameData; // 设置GameData引用

            //设置文本引用（用于查找，备用）
            Transform nameTransform = chainUI.transform.Find("name");
            if (nameTransform == null)
            {
                nameTransform = chainUI.transform.Find("Name");
            }
            if (nameTransform != null)
            {
                trigger.textMeshPro = nameTransform.GetComponent<TextMeshProUGUI>();
            }
        }
    }
    
    /// <summary>
    /// 获取当前显示的羁绊数量
    /// </summary>
    /// <returns>当前显示的羁绊数量</returns>
    public int GetVisibleChainCount()
    {
        return Mathf.Min(_maxVisibleChains, _chainCounts.Count - _currentStartIndex);
    }
    
    /// <summary>
    /// 获取总羁绊数量
    /// </summary>
    /// <returns>总羁绊数量</returns>
    public int GetTotalChainCount()
    {
        return _chainCounts.Count;
    }
    
    /// <summary>
    /// 检查是否可以向上滚动
    /// </summary>
    /// <returns>是否可以向上滚动</returns>
    public bool CanScrollUp()
    {
        return _currentStartIndex > 0;
    }
    
    /// <summary>
    /// 检查是否可以向下滚动
    /// </summary>
    /// <returns>是否可以向下滚动</returns>
    public bool CanScrollDown()
    {
        return _currentStartIndex + _maxVisibleChains < _chainCounts.Count;
    }
}
