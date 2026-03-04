using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 商店UI管理器 - 管理商店UI的显示和交互
/// </summary>
public class ShopUIManager : MonoBehaviour
{
    private static ShopUIManager _instance;
    public static ShopUIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<ShopUIManager>();
            }
            return _instance;
        }
    }
    
    [Header("商店物品UI")]
    [SerializeField] private ShopItemUI[] _shopItemUIs = new ShopItemUI[5];

    [Header("商店各费卡概率")]
    [SerializeField] private TMPro.TextMeshProUGUI _1StarCardProbability;
    [SerializeField] private TMPro.TextMeshProUGUI _2StarCardProbability;
    [SerializeField] private TMPro.TextMeshProUGUI _3StarCardProbability;
    [SerializeField] private TMPro.TextMeshProUGUI _4StarCardProbability;
    [SerializeField] private TMPro.TextMeshProUGUI _5StarCardProbability;
    
    [Header("按钮引用")]
    [SerializeField] private UnityEngine.UI.Button _refreshButton;
    [SerializeField] private UnityEngine.UI.Button _buyExperienceButton;
    
    [Header("按钮状态（可选）")]
    [SerializeField] private TMPro.TextMeshProUGUI _refreshButtonText;
    [SerializeField] private TMPro.TextMeshProUGUI _buyExperienceButtonText;
    
    [Header("UI文本引用")]
    [SerializeField] private TMPro.TextMeshProUGUI _goldText;
    [SerializeField] private TMPro.TextMeshProUGUI _levelText;
    [SerializeField] private TMPro.TextMeshProUGUI _experienceText;
    [SerializeField] private TMPro.TextMeshProUGUI _populationText;

    [Header("经验条UI")]
    [SerializeField] private UnityEngine.UI.Slider _experienceSlider;

    [Header("售卖区域")]
    [SerializeField] private RectTransform _sellAreaRectTransform;
    [Tooltip("如果没有设置，将使用整个商店面板作为售卖区域")]
    [SerializeField] private bool _useShopPanelAsSellArea = true;
    
    [Header("售卖提示")]
    [SerializeField] private GameObject _sellHintPanel;
    [SerializeField] private TMPro.TextMeshProUGUI _sellHintText;

    [Header("各费卡概率颜色配置")]
    [SerializeField] private Color[] _rarityColors = new Color[]
    {
        new Color32(255, 255, 255, 50),   // 1费 - 白色
        new Color32(100, 255, 100, 50),   // 2费 - 绿色
        new Color32(0, 171, 255, 50),    // 3费 - 蓝色
        new Color32(200, 0, 255, 50),    // 4费 - 紫色
        new Color32(255, 175, 0, 50)     // 5费 - 金色
    };
    
    private List<ChessData> _currentShopItems = new List<ChessData>();
    private bool _isShowingSellHint = false;

    public Color[] RarityColors => _rarityColors;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeButtons();
        SubscribeToEvents();
    }
    
    private void Start()
    {
        // 初始化时刷新商店显示
        RefreshShopDisplay();
        UpdateAllUI();
    }
    
    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }
    
    /// <summary>
    /// 初始化按钮事件
    /// </summary>
    private void InitializeButtons()
    {
        if (_refreshButton != null)
        {
            _refreshButton.onClick.RemoveAllListeners();
            _refreshButton.onClick.AddListener(OnRefreshButtonClicked);
        }
        
        if (_buyExperienceButton != null)
        {
            _buyExperienceButton.onClick.RemoveAllListeners();
            _buyExperienceButton.onClick.AddListener(OnBuyExperienceButtonClicked);
        }
    }
    
    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        EventSystem.Instance.Subscribe(GameEventType.ShopRefreshed, OnShopRefreshed);
        EventSystem.Instance.Subscribe(GameEventType.GoldChanged, OnGoldChanged);
        EventSystem.Instance.Subscribe(GameEventType.ExperiencePurchased, OnExperiencePurchased);
        EventSystem.Instance.Subscribe(GameEventType.ExperienceAcquired, OnExperienceAcquired);
        EventSystem.Instance.Subscribe(GameEventType.PlayerLevelUp, OnPlayerLevelUp);
        EventSystem.Instance.Subscribe(GameEventType.PopulationChanged, OnPopulationChanged);
        EventSystem.Instance.Subscribe(GameEventType.ChessPiecePurchased, OnChessPiecePurchased);
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance == null) return;
        
        EventSystem.Instance.Unsubscribe(GameEventType.ShopRefreshed, OnShopRefreshed);
        EventSystem.Instance.Unsubscribe(GameEventType.GoldChanged, OnGoldChanged);
        EventSystem.Instance.Unsubscribe(GameEventType.ExperiencePurchased, OnExperiencePurchased);
        EventSystem.Instance.Unsubscribe(GameEventType.ExperienceAcquired, OnExperienceAcquired);
        EventSystem.Instance.Unsubscribe(GameEventType.PlayerLevelUp, OnPlayerLevelUp);
        EventSystem.Instance.Unsubscribe(GameEventType.PopulationChanged, OnPopulationChanged);
        EventSystem.Instance.Unsubscribe(GameEventType.ChessPiecePurchased, OnChessPiecePurchased);
    }
    
    #region 按钮事件处理
    
    /// <summary>
    /// 刷新按钮点击
    /// </summary>
    private void OnRefreshButtonClicked()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.RefreshShop();
        }
    }
    
    /// <summary>
    /// 购买经验按钮点击
    /// </summary>
    private void OnBuyExperienceButtonClicked()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.PurchaseExperience();
        }
    }
    
    /// <summary>
    /// 商店物品点击
    /// </summary>
    public void OnShopItemClicked(int index)
    {
        if (index < 0 || index >= _shopItemUIs.Length) return;
        if (_shopItemUIs[index] == null) return;
        
        ChessData chessData = _shopItemUIs[index].GetChessData();
        if (chessData == null) return;
        
        // 尝试购买棋子
        if (EconomyManager.Instance != null)
        {
            bool success = EconomyManager.Instance.PurchaseChess(chessData);
            
            if (success)
            {
                // 购买成功，隐藏该物品
                _shopItemUIs[index].Hide();
                
                // 从当前商店列表中移除
                if (index < _currentShopItems.Count)
                {
                    _currentShopItems[index] = null;
                }
            }
            else
            {
                // 购买失败（金币不足或人口已满）
                Debug.LogWarning($"Failed to purchase chess: {chessData.chessName}");
            }
        }
    }
    
    #endregion
    
    #region 事件回调
    
    /// <summary>
    /// 商店刷新事件
    /// </summary>
    private void OnShopRefreshed(object data)
    {
        RefreshShopDisplay();
    }
    
    /// <summary>
    /// 金币变化事件
    /// </summary>
    private void OnGoldChanged(object data)
    {
        UpdateGoldUI();
        RefreshShopItemButtons();
    }
    
    /// <summary>
    /// 刷新所有商店物品按钮状态
    /// </summary>
    private void RefreshShopItemButtons()
    {
        foreach (var shopItem in _shopItemUIs)
        {
            if (shopItem != null)
            {
                shopItem.RefreshButtonState();
            }
        }
    }
    
    /// <summary>
    /// 经验购买事件
    /// </summary>
    private void OnExperiencePurchased(object data)
    {
        UpdateExperienceUI();
        UpdateLevelUI();
        UpdateButtonStates();
    }

    /// <summary>
    /// 经验获得事件
    /// </summary>
    private void OnExperienceAcquired(object data)
    {
        UpdateExperienceUI();
        UpdateLevelUI();
        UpdateButtonStates();
    }

    /// <summary>
    /// 玩家升级事件
    /// </summary>
    private void OnPlayerLevelUp(object data)
    {
        UpdateLevelUI();
        UpdatePopulationUI();
        UpdateButtonStates();
        UpdateCardProbabilityUI();
    }
    
    /// <summary>
    /// 人口变化事件
    /// </summary>
    private void OnPopulationChanged(object data)
    {
        UpdatePopulationUI();
        RefreshShopItemButtons();
    }
    
    /// <summary>
    /// 棋子购买事件
    /// </summary>
    private void OnChessPiecePurchased(object data)
    {
        // UI已在OnShopItemClicked中更新，这里可以添加额外逻辑
    }
    
    #endregion
    
    #region UI更新方法
    
    /// <summary>
    /// 刷新商店显示
    /// </summary>
    private void RefreshShopDisplay()
    {
        if (EconomyManager.Instance == null || EconomyManager.Instance.ShopSystem == null)
        {
            Debug.LogWarning("EconomyManager or ShopSystem is not initialized!");
            return;
        }
        
        _sellHintPanel.SetActive(false);

        _currentShopItems = EconomyManager.Instance.ShopSystem.CurrentShop;
        
        // 更新每个商店物品UI
        for (int i = 0; i < _shopItemUIs.Length; i++)
        {
            if (_shopItemUIs[i] == null) continue;
            
            if (i < _currentShopItems.Count && _currentShopItems[i] != null)
            {
                _shopItemUIs[i].Initialize(_currentShopItems[i], i);
            }
            else
            {
                _shopItemUIs[i].Hide();
            }
        }
    }
    
    /// <summary>
    /// 更新所有UI
    /// </summary>
    private void UpdateAllUI()
    {
        UpdateGoldUI();
        UpdateLevelUI();
        UpdateExperienceUI();
        UpdatePopulationUI();
        UpdateCardProbabilityUI();
    }
    
    /// <summary>
    /// 更新金币UI
    /// </summary>
    private void UpdateGoldUI()
    {
        if (_goldText != null && EconomyManager.Instance != null)
        {
            _goldText.text = EconomyManager.Instance.CurrentGold.ToString();
        }
        
        // 更新按钮状态
        UpdateButtonStates();
    }
    
    /// <summary>
    /// 更新按钮状态（根据金币和等级）
    /// </summary>
    private void UpdateButtonStates()
    {
        if (EconomyManager.Instance == null) return;
        
        // 更新刷新按钮
        if (_refreshButton != null)
        {
            int refreshCost = EconomyManager.Instance.Config != null 
                ? EconomyManager.Instance.Config.shopRefreshCost 
                : 2;
            bool canRefresh = EconomyManager.Instance.CurrentGold >= refreshCost;
            _refreshButton.interactable = canRefresh;
            
            if (_refreshButtonText != null)
            {
                _refreshButtonText.text = canRefresh ? $"刷新 ({refreshCost})" : $"刷新 ({refreshCost})";
            }
        }
        
        // 更新购买经验按钮
        if (_buyExperienceButton != null)
        {
            int expCost = EconomyManager.Instance.Config != null 
                ? EconomyManager.Instance.Config.experienceCost 
                : 4;
            bool canBuyExp = EconomyManager.Instance.CurrentGold >= expCost && 
                            EconomyManager.Instance.CurrentLevel < EconomyManager.Instance.LevelSystem.MaxLevel;
            _buyExperienceButton.interactable = canBuyExp;
            
            if (_buyExperienceButtonText != null)
            {
                _buyExperienceButtonText.text = canBuyExp ? $"购买经验 ({expCost})" : $"购买经验 ({expCost})";
            }
        }
    }
    
    /// <summary>
    /// 更新等级UI
    /// </summary>
    private void UpdateLevelUI()
    {
        if (_levelText != null && EconomyManager.Instance != null)
        {
            _levelText.text = $"Lv.{EconomyManager.Instance.CurrentLevel}";
        }

        if (_experienceSlider != null && EconomyManager.Instance.GetExperienceRequiredForNextLevel() > 0)
        {  
            _experienceSlider.maxValue = EconomyManager.Instance.GetExperienceRequiredForNextLevel();
            _experienceSlider.value = EconomyManager.Instance.LevelSystem.GetExperienceInCurrentLevel();
        }
    }

    /// <summary>
    /// 更新各费卡概率UI
    /// </summary>
    private void UpdateCardProbabilityUI()
    {
        if (_1StarCardProbability != null && _2StarCardProbability != null && _3StarCardProbability != null && _4StarCardProbability != null && _5StarCardProbability != null)
        {
            float[] rarityProbabilities = EconomyManager.Instance.ChessPool.GetRarityProbabilities(EconomyManager.Instance.CurrentLevel);
            _1StarCardProbability.text = $"{rarityProbabilities[0] * 100}%";
            _1StarCardProbability.color = new Color(_rarityColors[0].r, _rarityColors[0].g, _rarityColors[0].b, 255);
            _2StarCardProbability.text = $"{rarityProbabilities[1] * 100}%";
            _2StarCardProbability.color = new Color(_rarityColors[1].r, _rarityColors[1].g, _rarityColors[1].b, 255);
            _3StarCardProbability.text = $"{rarityProbabilities[2] * 100}%";
            _3StarCardProbability.color = new Color(_rarityColors[2].r, _rarityColors[2].g, _rarityColors[2].b, 255);
            _4StarCardProbability.text = $"{rarityProbabilities[3] * 100}%";
            _4StarCardProbability.color = new Color(_rarityColors[3].r, _rarityColors[3].g, _rarityColors[3].b, 255);
            _5StarCardProbability.text = $"{rarityProbabilities[4] * 100}%";
            _5StarCardProbability.color = new Color(_rarityColors[4].r, _rarityColors[4].g, _rarityColors[4].b, 255);
        }
    }
    
    /// <summary>
    /// 更新经验UI
    /// </summary>
    private void UpdateExperienceUI()
    {
        if (_experienceText != null && EconomyManager.Instance != null)
        {
            var levelSystem = EconomyManager.Instance.LevelSystem;
            if (levelSystem == null) return;
            
            int expNeeded = EconomyManager.Instance.GetExperienceRequiredForNextLevel();
            
            if (expNeeded > 0)
            {
                // 获取当前等级已获得的经验值
                int expInCurrentLevel = levelSystem.GetExperienceInCurrentLevel();
                _experienceText.text = $"{expInCurrentLevel} / {expNeeded}";
            }
            else
            {
                _experienceText.text = "MAX";
                // 设置经验条为满，颜色为金色
                _experienceSlider.maxValue = 100;
                _experienceSlider.value = 100;
                Image fillImage = _experienceSlider.fillRect.GetComponent<Image>();
                if (fillImage != null)
                {
                    fillImage.color = Color.yellow; 
                }
            }
        }
    }
    
    /// <summary>
    /// 更新人口UI
    /// </summary>
    private void UpdatePopulationUI()
    {
        if (_populationText != null && EconomyManager.Instance != null)
        {
            int current = EconomyManager.Instance.CurrentPopulation;
            int max = EconomyManager.Instance.MaxPopulation;
            _populationText.text = $"{current} / {max}";
        }
    }
    
    #endregion
    
    /// <summary>
    /// 手动刷新商店（供外部调用）
    /// </summary>
    public void RefreshShop()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.RefreshShop();
        }
    }
    
    /// <summary>
    /// 手动购买经验（供外部调用）
    /// </summary>
    public void BuyExperience()
    {
        if (EconomyManager.Instance != null)
        {
            EconomyManager.Instance.PurchaseExperience();
        }
    }
    
    /// <summary>
    /// 检查鼠标是否在商店售卖区域内
    /// </summary>
    public bool IsPointerOverShopArea()
    {
        if (UnityEngine.EventSystems.EventSystem.current == null) return false;
        
        RectTransform rectTransform = _sellAreaRectTransform;
        
        // 如果没有设置售卖区域，使用商店面板
        if (rectTransform == null && _useShopPanelAsSellArea)
        {
            rectTransform = GetComponent<RectTransform>();
        }
        
        if (rectTransform == null) return false;
        
        // 检查鼠标位置是否在RectTransform内
        Vector2 mousePosition = Input.mousePosition;
        return RectTransformUtility.RectangleContainsScreenPoint(rectTransform, mousePosition);
    }
    
    /// <summary>
    /// 显示售卖提示（拖拽棋子时调用）
    /// </summary>
    /// <param name="sellPrice">售卖价格</param>
    public void ShowSellHint(int sellPrice)
    {
        if (_isShowingSellHint) return;
        
        _isShowingSellHint = true;
        
        // 隐藏所有商店物品UI
        foreach (var shopItem in _shopItemUIs)
        {
            if (shopItem != null)
            {
                shopItem.Hide();
            }
        }
        
        // 显示售卖提示
        if (_sellHintPanel != null)
        {
            _sellHintPanel.SetActive(true);
        }
        
        // 更新售卖提示文本
        if (_sellHintText != null)
        {
            _sellHintText.text = $"拖到此处以售卖 {sellPrice} 金币";
        }
    }
    
    /// <summary>
    /// 隐藏售卖提示（拖拽结束时调用）
    /// </summary>
    public void HideSellHint()
    {
        if (!_isShowingSellHint) return;
        
        _isShowingSellHint = false;
        
        // 隐藏售卖提示
        if (_sellHintPanel != null)
        {
            _sellHintPanel.SetActive(false);
        }
        
        // 恢复商店物品显示
        RefreshShopDisplay();
    }
    
    /// <summary>
    /// 更新售卖提示价格（拖拽过程中调用）
    /// </summary>
    /// <param name="sellPrice">售卖价格</param>
    public void UpdateSellHint(int sellPrice)
    {
        if (!_isShowingSellHint) return;
        
        if (_sellHintText != null)
        {
            _sellHintText.text = $"拖到此处以售卖 {sellPrice} 金币";
        }
    }

    /// <summary>
    /// 获取各费卡概率颜色配置
    /// </summary>
    public Color[] GetRarityColors()
    {
        return _rarityColors;
    }
}

