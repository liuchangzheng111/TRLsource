using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Playables;

/// <summary>
/// 棋子详情UI - 显示棋子的详细信息
/// </summary>
public class ChessDetailUI : MonoBehaviour
{
    private static ChessDetailUI _instance;
    public static ChessDetailUI Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<ChessDetailUI>();
            }
            return _instance;
        }
    }
    
    [Header("UI面板")]
    [SerializeField] private GameObject _detailPanel;
    [SerializeField] private Image info;
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _backgroundButton;
    
    [Header("基本信息")]
    [SerializeField] private TextMeshProUGUI _chessNameText;
    [SerializeField] private TextMeshProUGUI _chessLevelText;
    [SerializeField] private TextMeshProUGUI _chessCostText;
    [SerializeField] private Image _chessIcon;
    [SerializeField] private TextMeshProUGUI _teamText;
    [SerializeField] private TextMeshProUGUI _chessProfession;
    
    [Header("属性信息")]
    [SerializeField] private Slider _healthSlider;
    [SerializeField] private Image _healthFillImage;
    [SerializeField] private TextMeshProUGUI _healthValueText;
    [SerializeField] private Slider _shieldSlider; 
    [SerializeField] private Image _shieldFillImage;
    [SerializeField] private TextMeshProUGUI _shieldValueText;
    [SerializeField] private Slider _manaSlider;
    [SerializeField] private TextMeshProUGUI _manaValueText;
    [SerializeField] private TextMeshProUGUI _physicalAttackText;
    [SerializeField] private TextMeshProUGUI _magicPowerText;
    [SerializeField] private TextMeshProUGUI _physicalArmorText;
    [SerializeField] private TextMeshProUGUI _magicResistText;
    [SerializeField] private TextMeshProUGUI _attackSpeedText;
    [SerializeField] private TextMeshProUGUI _moveSpeedText;
    [SerializeField] private TextMeshProUGUI _attackRangeText;
    [SerializeField] private TextMeshProUGUI _criticalChanceText;
    [SerializeField] private TextMeshProUGUI _criticalMultiplierText;
    [SerializeField] private TextMeshProUGUI _bloodSuckingText;
    [SerializeField] private TextMeshProUGUI _amplificationText;
    [SerializeField] private TextMeshProUGUI _reductionText;
    
    [Header("羁绊信息（可选）")]
    [SerializeField] private TextMeshProUGUI _type1NameText;
    [SerializeField] private GameObject _type1IconImage;
    [SerializeField] private TextMeshProUGUI _type2NameText;
    [SerializeField] private GameObject _type2IconImage;
    [SerializeField] private TextMeshProUGUI _type3NameText;
    [SerializeField] private GameObject _type3IconImage;
    
    [Header("技能信息（可选）")]
    [SerializeField] private TextMeshProUGUI _skillDescriptionText;

    [Header("装备信息（可选）")]
    [SerializeField] private GameObject _equip1;
    [SerializeField] private GameObject _equip2;
    [SerializeField] private GameObject _equip3;

    [Header("装备预制件")]
    [SerializeField] private GameObject _equipmentUIPrefab;

    [Header("装备详情面板")]
    [SerializeField] private EquipmentDetailUI _equipmentDetailUI;

    [Header("羁绊详情面板")]
    [SerializeField] private ChainTooltipUI _chainTooltipUI;
    
    // 装备信息已移除 - 装备现在显示在世界画布的血条上方

    [Header("数据引用")]
    [SerializeField] private GameData _gameData;

    [Header("颜色设置")]
    [SerializeField] public Color fullHealthColor = Color.green;
    [SerializeField] public Color mediumHealthColor = Color.yellow;
    [SerializeField] public Color lowHealthColor = Color.red;

    [Header("颜色阈值")]
    [Range(0f, 1f)]
    [SerializeField] public float mediumHealthThreshold = 0.5f;
    [Range(0f, 1f)]
    [SerializeField] public float lowHealthThreshold = 0.25f;

    private ChessPiece _currentChess;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeUI();
    }
    
    private void Start()
    {
        // 初始化时隐藏详情面板
        if (_detailPanel != null)
        {
            _detailPanel.SetActive(false);
        }
        
        SubscribeToEvents();
    }
    
    private void Update()
    {
        // 检测ESC键关闭详情界面
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (_detailPanel != null && _detailPanel.activeSelf)
            {
                HideChessDetail();
            }
        }
        
        // 实时更新属性信息
        if (_currentChess != null && _detailPanel != null && _detailPanel.activeSelf)
        {
            UpdateStatsInfo();
        }
    }
    
    private void OnDestroy()
    {
        UnsubscribeFromEvents();
    }
    
    /// <summary>
    /// 初始化UI
    /// </summary>
    private void InitializeUI()
    {
        // 设置关闭按钮事件
        if (_closeButton != null)
        {
            _closeButton.onClick.RemoveAllListeners();
            _closeButton.onClick.AddListener(HideChessDetail);
        }
        
        // 设置背景按钮事件（点击空白区域关闭）
        if (_backgroundButton != null)
        {
            _backgroundButton.onClick.RemoveAllListeners();
            _backgroundButton.onClick.AddListener(HideChessDetail);
        }
    }
    
    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        EventSystem.Instance.Subscribe(GameEventType.ShowChessInfo, OnShowChessInfo);
        EventSystem.Instance.Subscribe(GameEventType.HideChessInfo, OnHideChessInfo);
        EventSystem.Instance.Subscribe(GameEventType.EquipmentEquipped, OnEquipmentChanged);
        EventSystem.Instance.Subscribe(GameEventType.EquipmentEquipped, OnEquipmentChanged);
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance == null) return;
        
        EventSystem.Instance.Unsubscribe(GameEventType.ShowChessInfo, OnShowChessInfo);
        EventSystem.Instance.Unsubscribe(GameEventType.HideChessInfo, OnHideChessInfo);
        EventSystem.Instance.Unsubscribe(GameEventType.EquipmentEquipped, OnEquipmentChanged);
        EventSystem.Instance.Unsubscribe(GameEventType.EquipmentEquipped, OnEquipmentChanged);
    }
    
    /// <summary>
    /// 显示棋子信息事件回调
    /// </summary>
    private void OnShowChessInfo(object data)
    {
        if (data is ChessPiece chess)
        {
            ShowChessDetail(chess);
        }
    }
    
    /// <summary>
    /// 隐藏棋子信息事件回调
    /// </summary>
    private void OnHideChessInfo(object data)
    {
        HideChessDetail();
    }

    /// <summary>
    /// 装备变化事件回调
    /// </summary>
    private void OnEquipmentChanged(object data)
    {
        if(data is EquipmentEventData equipment)
        {
            if (_detailPanel.activeSelf && equipment.ChessPiece == _currentChess)
            {
                UpdateEquipmentInfo();
            }
        }
    }

    /// <summary>
    /// 显示棋子详情
    /// </summary>
    public void ShowChessDetail(ChessPiece chess)
    {
        if (_detailPanel == null || chess == null)
        {
            return;
        }
        
        _currentChess = chess;
        
        // 显示详情面板
        _detailPanel.SetActive(true);
        
        // 更新所有信息
        UpdateBasicInfo();
        UpdateStatsInfo();
        UpdateTypeInfo();
        UpdateEquipmentInfo();
        // TODO: 更新技能信息（如果实现了技能系统）
        // UpdateSkillInfo();
    }
    
    /// <summary>
    /// 隐藏棋子详情
    /// </summary>
    public void HideChessDetail()
    {
        if (_detailPanel != null)
        {
            _detailPanel.SetActive(false);
        }
        _currentChess = null;

        _equipmentDetailUI.HideTooltip();
    }
    
    /// <summary>
    /// 更新基本信息
    /// </summary>
    private void UpdateBasicInfo()
    {
        if (_currentChess == null || _currentChess.Data == null)
            return;
        
        ChessData data = _currentChess.Data;
        
        // 更新名称
        if (_chessNameText != null)
        {
            _chessNameText.text = data.chessName;
        }
        
        // 更新星级
        if (_chessLevelText != null)
        {
            _chessLevelText.text = $"{_currentChess.StarLevel}星";
        }
        
        // 更新费用
        if (_chessCostText != null)
        {
            _chessCostText.text = data.cost.ToString();
        }
        
        // 更新图标
        if (_chessIcon != null && data.icon != null)
        {
            _chessIcon.sprite = data.icon;
        }

        //更新背景颜色
        if (info != null && data.cost <= 5 && data.cost > 0) {
            info.color = new Color(
                ShopUIManager.Instance.RarityColors[data.cost - 1].r, 
                ShopUIManager.Instance.RarityColors[data.cost - 1].g, 
                ShopUIManager.Instance.RarityColors[data.cost - 1].b,
                ShopUIManager.Instance.RarityColors[data.cost - 1].a
                );
        }

        // 更新职业
        if (_chessProfession != null)
        {
            _chessProfession.text = GetChessProfessionName(data.profession);
        }

        // 更新阵营
        if (_teamText != null)
        {
            if (_currentChess.IsPlayerSide)
            {
                _teamText.text = "我方";
                _teamText.color = Color.green;
            }
            else
            {
                _teamText.text = "敌方";
                _teamText.color = Color.red;
            }
        }
    }

    /// <summary>
    /// 更新装备信息
    /// </summary>
    private void UpdateEquipmentInfo()
    {
        if (_currentChess == null || _currentChess.Data == null) return;

        var equippedItems = _currentChess.EquipmentComponent.EquippedItems;
        var equipmentSlots = new[] { _equip1, _equip2, _equip3 };

        // 先隐藏所有槽位并清除现有装备UI
        foreach (var slot in equipmentSlots)
        {
            if (slot != null)
            {
                slot.SetActive(false);
                // 清除子对象（装备UI）
                foreach (Transform child in slot.transform)
                {
                    Destroy(child.gameObject);
                }
            }
        }

        // 显示并更新有装备的槽位（最多3个）
        int displayCount = Mathf.Min(equippedItems.Count, equipmentSlots.Length);
        for (int i = 0; i < displayCount; i++)
        {
            if (equipmentSlots[i] != null && equippedItems[i] != null)
            {
                equipmentSlots[i].SetActive(true);

                // 创建装备UI
                if (_equipmentUIPrefab != null)
                {
                    GameObject equipmentUI = Instantiate(_equipmentUIPrefab, equipmentSlots[i].transform);

                    EquipmentManager.Instance.UpdateEquipmentUI(equipmentUI, equippedItems[i]);

                    // 配置Tooltip触发器
                    EquipmentManager.Instance.SetupTooltipTrigger(equipmentUI, equippedItems[i], _equipmentDetailUI);
                }
            }
        }

    }

    /// <summary>
    /// 更新属性信息
    /// </summary>
    private void UpdateStatsInfo()
    {
        if (_currentChess == null || _currentChess.Stats == null)
            return;
        
        ChessStats stats = _currentChess.Stats;
        HealthSystem healthSystem = _currentChess.HealthComponent?.HealthSystem;

        // 更新血条和护盾
        if (_healthSlider != null && healthSystem != null && _shieldSlider != null)
        {
            UpdateHealthBar(healthSystem.CurrentHealth,healthSystem.MaxHealth, healthSystem.CurrentShield, healthSystem.MaxShield);
        }
        
        // 更新法力条
        if (_manaSlider != null)
        {
            _manaSlider.maxValue = stats.MaxMana;
            _manaSlider.value = stats.CurrentMana;
        }
        
        if (_manaValueText != null)
        {
            _manaValueText.text = $"{stats.CurrentMana:F0} / {stats.MaxMana:F0}";
        }
        
        // 更新物理攻击
        if (_physicalAttackText != null)
        {
            _physicalAttackText.text = stats.PhysicalAttack.ToString("F0");
        }
        
        // 更新法强
        if (_magicPowerText != null)
        {
            _magicPowerText.text = stats.MagicPower.ToString("F0");
        }
        
        // 更新物理护甲
        if (_physicalArmorText != null)
        {
            _physicalArmorText.text = stats.PhysicalArmor.ToString("F0");
        }
        
        // 更新魔法抗性
        if (_magicResistText != null)
        {
            _magicResistText.text = stats.MagicResist.ToString("F0");
        }
        
        // 更新攻击速度
        if (_attackSpeedText != null)
        {
            _attackSpeedText.text = stats.AttackSpeed.ToString("F2");
        }
        
        // 更新移动速度
        if (_moveSpeedText != null)
        {
            _moveSpeedText.text = stats.MoveSpeed.ToString("F2");
        }
        
        // 更新攻击范围
        if (_attackRangeText != null)
        {
            _attackRangeText.text = stats.AttackRange.ToString("F1");
        }
        
        // 更新暴击几率
        if (_criticalChanceText != null)
        {
            _criticalChanceText.text = (stats.CriticalChance * 100).ToString("F0") + "%";
        }
        
        // 更新暴击倍率
        if (_criticalMultiplierText != null)
        {
            _criticalMultiplierText.text = (stats.CriticalMultiplier * 100).ToString("F0") + "%";
        }
        
        // 更新吸血倍率
        if (_bloodSuckingText != null)
        {
            _bloodSuckingText.text = (stats.BloodSuckingMultiplier * 100).ToString("F1") + "%";
        }
        
        // 更新伤害增幅
        if (_amplificationText != null)
        {
            _amplificationText.text = (stats.AmplificationMultiplier * 100 - 100).ToString("F1") + "%";
        }
        
        // 更新伤害减免
        if (_reductionText != null)
        {
            _reductionText.text = (stats.Reduction * 100).ToString("F1") + "%";
        }
    }
    
    /// <summary>
    /// 更新羁绊信息
    /// </summary>
    private void UpdateTypeInfo()
    {
        if (_currentChess == null || _currentChess.Data == null) return;

        ChessData data = _currentChess.Data;

        Image type1IconImage = _type1IconImage.GetComponent<Image>();
        Image type2IconImage = _type2IconImage.GetComponent<Image>();
        Image type3IconImage = _type3IconImage.GetComponent<Image>();

        // 更新第一个羁绊类型
        UpdateChainTypeUI(data.type1, _type1NameText, type1IconImage);
        AddHoverEvents(_type1IconImage, data.type1);

        // 更新第二个羁绊类型
        UpdateChainTypeUI(data.type2, _type2NameText, type2IconImage);
        AddHoverEvents(_type2IconImage, data.type2);

        // 更新第三个羁绊类型
        UpdateChainTypeUI(data.type3, _type3NameText, type3IconImage);
        AddHoverEvents(_type3IconImage, data.type3);
    }

    /// <summary>
    /// 更新单个羁绊类型的UI显示
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    /// <param name="nameText">名称文本</param>
    /// <param name="iconImage">图标图片</param>
    private void UpdateChainTypeUI(ChessChainType chainType, TextMeshProUGUI nameText, Image iconImage)
    {
        ChainUIHelper.UpdateChainTypeUI(chainType, nameText, iconImage);
    }
    
    // 装备信息更新方法已移除 - 装备现在显示在世界画布的血条上方
    
    /// <summary>
    /// 更新技能信息（待实现）
    /// </summary>
    private void UpdateSkillInfo()
    {
        // TODO: 实现技能信息显示
        // 需要等待技能系统实现后，从ChessData或ChessPiece获取技能描述
        if (_skillDescriptionText != null)
        {
            _skillDescriptionText.text = "技能系统待实现";
        }
    }
    
    /// <summary>
    /// 获取当前显示的棋子
    /// </summary>
    public ChessPiece GetCurrentChess()
    {
        return _currentChess;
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

    #region 详情页血条UI

    /// <summary>
    /// 更新血条显示
    /// </summary>
    /// <param name="currentHealth">当前生命值</param>
    /// <param name="maxHealth">最大生命值</param>
    public void UpdateHealthBar(float currentHealth, float maxHealth, float currentShield, float maxShield)
    {
        if (_healthSlider == null || maxHealth <= 0)
            return;

        //计算生命值百分比
        float healthPercentage = currentHealth / maxHealth;

        //更新血条值
        _healthSlider.value = healthPercentage;

        //更新数值文本
        if (_healthValueText != null)
        {
            if (currentHealth <= 0)
                _healthValueText.text = $"0 / {maxHealth:F0}";
            else
                _healthValueText.text = $"{currentHealth:F0} / {maxHealth:F0}";
        }

        //更新血条颜色
        UpdateHealthBarColor(healthPercentage);

        if (_shieldSlider == null || maxShield <= 0)
            //更新护盾条
            UpdateShieldBar(currentShield, maxShield);
    }

    /// <summary>
    /// 更新护盾条
    /// </summary>
    private void UpdateShieldBar(float currentShield, float maxShield)
    {
        //无护盾
        if (currentShield == 0)
        {
            _shieldFillImage.color = new Color32(255, 255, 255, 0);

            _shieldValueText.text = "";
        }
        else
        {
            if (_shieldSlider == null)
                return;

            _shieldFillImage.color = new Color32(150, 200, 255, 255);

            float shieldPercentage = currentShield / maxShield;

            //更新护盾值
            _shieldSlider.value = shieldPercentage;

            //更新数值文本
            if (_shieldValueText != null)
            {
                _shieldValueText.text = ((int)currentShield).ToString();
            }
        }
    }

    /// <summary>
    /// 更新血条颜色
    /// </summary>
    /// <param name="healthPercentage">生命值百分比</param>
    private void UpdateHealthBarColor(float healthPercentage)
    {
        if (_healthFillImage == null)
            return;

        Color targetColor;

        if (healthPercentage > mediumHealthThreshold)
        {
            //高生命值 - 绿色
            targetColor = fullHealthColor;
        }
        else if (healthPercentage > lowHealthThreshold)
        {
            //中等生命值 - 黄色
            targetColor = mediumHealthColor;
        }
        else
        {
            //低生命值 - 红色
            targetColor = lowHealthColor;
        }

        //平滑过渡颜色
        _healthFillImage.color = Color.Lerp(_healthFillImage.color, targetColor, Time.deltaTime * 5f);
    }

    /// <summary>
    /// 设置血条颜色
    /// </summary>
    /// <param name="color">目标颜色</param>
    public void SetHealthBarColor(Color color)
    {
        if (_healthFillImage != null)
        {
            _healthFillImage.color = color;
        }
    }

    /// <summary>
    /// 获取当前生命值百分比
    /// </summary>
    /// <returns>生命值百分比</returns>
    public float GetHealthPercentage()
    {
        return _healthSlider != null ? _healthSlider.value : 0f;
    }

    #endregion

    /// <summary>
    /// 将棋子职业枚举转为中文名称
    /// </summary>
    public static string GetChessProfessionName(ChessProfession profession)
    {
        switch (profession)
        {
            case ChessProfession.PhysicalTank:
                return "物理坦克";
            case ChessProfession.PhysicalWarrior:
                return "物理战士";
            case ChessProfession.PhysicalMage:
                return "物理术士";
            case ChessProfession.PhysicalShooter:
                return "物理射手";
            case ChessProfession.PhysicalAssassin:
                return "物理刺客";
            case ChessProfession.MagicTank:
                return "魔法坦克";
            case ChessProfession.MagicWarrior:
                return "魔法战士";
            case ChessProfession.MagicMage:
                return "魔法术士";
            case ChessProfession.MagicShooter:
                return "魔法射手";
            case ChessProfession.MagicAssassin:
                return "魔法刺客";
            case ChessProfession.HybridWarrior:
                return "混合战士";
            default:
                return "未知";
        }
    }
}
