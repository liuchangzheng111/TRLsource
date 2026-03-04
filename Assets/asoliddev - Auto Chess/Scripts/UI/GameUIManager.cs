using UnityEngine;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// 游戏UI管理器 - 管理游戏阶段的UI显示（计时器、阶段文本等）
/// </summary>
public class GameUIManager : MonoBehaviour
{
    private static GameUIManager _instance;
    public static GameUIManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<GameUIManager>();
            }
            return _instance;
        }
    }
    
    [Header("计时器UI")]
    [SerializeField] private TextMeshProUGUI _timerText;
    [SerializeField] private GameObject _timerPanel;
    
    [Header("阶段文本UI")]
    [SerializeField] private GameObject _placementTextPanel;
    [SerializeField] private TextMeshProUGUI _stageText;
    [Tooltip("如果没有设置StageText，会尝试在placementTextPanel的子对象中查找名为'StageText'的对象")]
    
    [Header("回合信息UI")]
    [SerializeField] private TextMeshProUGUI _roundText;
    
    [Header("玩家信息UI")]
    [SerializeField] private TextMeshProUGUI _goldText;
    [SerializeField] private TextMeshProUGUI _hpText;
    [SerializeField] private TextMeshProUGUI _populationText;
    
    [Header("战斗信息UI")]
    [SerializeField] private TextMeshProUGUI _battleCountText;
    [SerializeField] private TextMeshProUGUI _streakText;
    [SerializeField] private Image _streakIcon;
    [SerializeField] private Sprite _winSprite;
    [SerializeField] private Sprite _loseSprite;
    
    [Header("商店UI控制")]
    [SerializeField] private GameObject _shopPanel;
    [SerializeField] private GameObject _goldPanel;
    
    [Header("游戏结束UI")]
    [SerializeField] private GameObject _gameOverPanel;
    [SerializeField] private Button _restartButton;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeUI();
        SubscribeToEvents();
    }
    
    private void Start()
    {
        // 初始化UI显示
        UpdateAllUI();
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
        // 如果没有设置StageText，尝试查找
        if (_stageText == null && _placementTextPanel != null)
        {
            Transform stageTextTransform = _placementTextPanel.transform.Find("StageText");
            if (stageTextTransform != null)
            {
                _stageText = stageTextTransform.GetComponent<TextMeshProUGUI>();
            }
        }
        
        // 初始化按钮事件
        if (_restartButton != null)
        {
            _restartButton.onClick.RemoveAllListeners();
            _restartButton.onClick.AddListener(OnRestartButtonClicked);
        }
    }
    
    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        EventSystem.Instance.Subscribe(GameEventType.UIUpdate, OnUIUpdate);
        EventSystem.Instance.Subscribe(GameEventType.RoundStart, OnRoundStart);
        EventSystem.Instance.Subscribe(GameEventType.RoundEnd, OnRoundEnd);
        EventSystem.Instance.Subscribe(GameEventType.PreparationPhaseStart, OnPreparationPhaseStart);
        EventSystem.Instance.Subscribe(GameEventType.BattleStart, OnBattleStart);
        EventSystem.Instance.Subscribe(GameEventType.BattleEnd, OnBattleEnd);
        EventSystem.Instance.Subscribe(GameEventType.GoldChanged, OnGoldChanged);
        EventSystem.Instance.Subscribe(GameEventType.PopulationChanged, OnPopulationChanged);
        EventSystem.Instance.Subscribe(GameEventType.PlayerHPChanged, OnPlayerHPChanged);
        EventSystem.Instance.Subscribe(GameEventType.GameOver, OnGameOver);
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance == null) return;
        
        EventSystem.Instance.Unsubscribe(GameEventType.UIUpdate, OnUIUpdate);
        EventSystem.Instance.Unsubscribe(GameEventType.RoundStart, OnRoundStart);
        EventSystem.Instance.Unsubscribe(GameEventType.RoundEnd, OnRoundEnd);
        EventSystem.Instance.Unsubscribe(GameEventType.PreparationPhaseStart, OnPreparationPhaseStart);
        EventSystem.Instance.Unsubscribe(GameEventType.BattleStart, OnBattleStart);
        EventSystem.Instance.Unsubscribe(GameEventType.BattleEnd, OnBattleEnd);
        EventSystem.Instance.Unsubscribe(GameEventType.GoldChanged, OnGoldChanged);
        EventSystem.Instance.Unsubscribe(GameEventType.PopulationChanged, OnPopulationChanged);
        EventSystem.Instance.Unsubscribe(GameEventType.PlayerHPChanged, OnPlayerHPChanged);
        EventSystem.Instance.Unsubscribe(GameEventType.GameOver, OnGameOver);
    }
    
    #region 事件回调
    
    private void OnUIUpdate(object data)
    {
        string updateType = data as string;
        if (updateType == "TimerUpdate")
        {
            UpdateTimerUI();
        }
        else
        {
            UpdateAllUI();
        }
    }
    
    private void OnRoundStart(object data)
    {
        int round = (int)data;
        UpdateRoundUI(round);
    }
    
    private void OnRoundEnd(object data)
    {
        int round = (int)data;
        // 可以在这里添加回合结束的UI效果
    }
    
    private void OnPreparationPhaseStart(object data)
    {
        int round = (int)data;
        SetStageText("准备阶段");
        SetTimerTextActive(true);
        UpdateTimerUI();
    }
    
    private void OnBattleStart(object data)
    {
        SetStageText("战斗阶段");
        SetTimerTextActive(true);
        UpdateTimerUI();
    }
    
    private void OnBattleEnd(object data)
    {
        bool playerWin = (bool)data;
        SetStageText("结算阶段");
        SetTimerTextActive(true);
    }
    
    private void OnGoldChanged(object data)
    {
        UpdateGoldUI();
    }
    
    private void OnPopulationChanged(object data)
    {
        UpdatePopulationUI();
    }
    
    private void OnPlayerHPChanged(object data)
    {
        UpdateHPUI();
    }
    
    private void OnGameOver(object data)
    {
        ShowGameOverScreen();
    }
    
    #endregion
    
    #region UI更新方法
    
    /// <summary>
    /// 更新所有UI
    /// </summary>
    private void UpdateAllUI()
    {
        UpdateTimerUI();
        UpdateRoundUI();
        UpdateGoldUI();
        UpdateHPUI();
        UpdatePopulationUI();
        UpdateBattleInfoUI();
    }
    
    /// <summary>
    /// 更新计时器UI
    /// </summary>
    private void UpdateTimerUI()
    {
        if (_timerText == null || GameManager.Instance == null) return;
        
        GameState currentState = GameManager.Instance.CurrentState;
        
        if (currentState == GameState.Preparation || currentState == GameState.Result)
        {
            // 准备阶段和结算阶段：显示倒计时
            int remainingTime = GameManager.Instance.GetRemainingTime();
            _timerText.text = remainingTime.ToString() + "s";
        }
        else if (currentState == GameState.Battle)
        {
            // 战斗阶段：显示已过时间（由BattleManager管理）
            if (BattleManager.Instance != null)
            {
                int elapsedTime = BattleManager.Instance.GetBattleElapsedTimeInt();
                _timerText.text = elapsedTime.ToString() + "s";
            }
            else
            {
                _timerText.text = "0s";
            }
        }
        else
        {
            _timerText.text = "";
        }
    }
    
    /// <summary>
    /// 更新回合UI
    /// </summary>
    private void UpdateRoundUI(int round = -1)
    {
        if (_roundText == null) return;
        
        if (round == -1 && GameManager.Instance != null)
        {
            round = GameManager.Instance.CurrentRound;
        }
        
        if (round > 0)
        {
            _roundText.text = $"回合 {round}";
        }
    }
    
    /// <summary>
    /// 更新金币UI
    /// </summary>
    private void UpdateGoldUI()
    {
        if (_goldText == null || EconomyManager.Instance == null) return;
        
        _goldText.text = EconomyManager.Instance.CurrentGold.ToString();
    }
    
    /// <summary>
    /// 更新生命值UI
    /// </summary>
    private void UpdateHPUI()
    {
        if (_hpText == null || EconomyManager.Instance == null) return;
        
        var healthSystem = EconomyManager.Instance.HealthSystem;
        if (healthSystem != null)
        {
            _hpText.text = $"HP {healthSystem.CurrentHP}";
        }
        else
        {
            _hpText.text = "HP --";
        }
    }
    
    /// <summary>
    /// 更新人口UI
    /// </summary>
    private void UpdatePopulationUI()
    {
        if (_populationText == null || EconomyManager.Instance == null) return;
        
        int current = EconomyManager.Instance.CurrentPopulation;
        int max = EconomyManager.Instance.MaxPopulation;
        _populationText.text = $"{current} / {max}";
    }
    
    /// <summary>
    /// 更新战斗信息UI（战斗次数、连胜/连败）
    /// </summary>
    private void UpdateBattleInfoUI()
    {
        if (EconomyManager.Instance == null) return;
        
        // 更新战斗次数
        if (_battleCountText != null)
        {
            // TODO: 从GameManager或EconomyManager获取战斗次数
            _battleCountText.text = "0";
        }
        
        // 更新连胜/连败
        if (_streakText != null)
        {
            int winStreak = EconomyManager.Instance.WinStreak;
            int loseStreak = EconomyManager.Instance.LoseStreak;
            
            if (winStreak > 0)
            {
                _streakText.text = winStreak.ToString();
                if (_streakIcon != null && _winSprite != null)
                {
                    _streakIcon.sprite = _winSprite;
                    _streakIcon.gameObject.SetActive(true);
                }
            }
            else if (loseStreak > 0)
            {
                _streakText.text = loseStreak.ToString();
                if (_streakIcon != null && _loseSprite != null)
                {
                    _streakIcon.sprite = _loseSprite;
                    _streakIcon.gameObject.SetActive(true);
                }
            }
            else
            {
                _streakText.text = "";
                if (_streakIcon != null)
                {
                    _streakIcon.gameObject.SetActive(false);
                }
            }
        }
    }
    
    /// <summary>
    /// 设置阶段文本
    /// </summary>
    private void SetStageText(string text)
    {
        if (_stageText != null)
        {
            _stageText.text = text;
        }
    }
    
    /// <summary>
    /// 设置计时器UI可见性
    /// </summary>
    private void SetTimerTextActive(bool active)
    {
        if (_timerPanel != null)
        {
            _timerPanel.SetActive(active);
        }
        
        if (_placementTextPanel != null)
        {
            _placementTextPanel.SetActive(active);
        }
    }
    
    #endregion
    
    #region 公共方法
    
    /// <summary>
    /// 显示游戏画面
    /// </summary>
    public void ShowGameScreen()
    {
        SetTimerTextActive(true);
        
        if (_shopPanel != null)
            _shopPanel.SetActive(true);
        
        if (_goldPanel != null)
            _goldPanel.SetActive(true);
        
        if (_gameOverPanel != null)
            _gameOverPanel.SetActive(false);
    }
    
    /// <summary>
    /// 显示游戏结束画面
    /// </summary>
    public void ShowGameOverScreen()
    {
        SetTimerTextActive(false);
        
        if (_shopPanel != null)
            _shopPanel.SetActive(false);
        
        if (_goldPanel != null)
            _goldPanel.SetActive(false);
        
        if (_gameOverPanel != null)
            _gameOverPanel.SetActive(true);
    }
    
    /// <summary>
    /// 重新开始按钮点击
    /// </summary>
    private void OnRestartButtonClicked()
    {
        // TODO: 实现重新开始游戏逻辑
        Debug.Log("Restart button clicked");
        
        // 重新开始游戏
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }
        
        ShowGameScreen();
    }
    
    #endregion
}

