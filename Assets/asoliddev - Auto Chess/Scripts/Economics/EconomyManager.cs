using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Analytics;

/// <summary>
/// 经济管理器 - 管理金币、商店、利息等经济系统
/// </summary>
public class EconomyManager : MonoBehaviour
{
    private static EconomyManager _instance;
    public static EconomyManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<EconomyManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("EconomyManager");
                    _instance = go.AddComponent<EconomyManager>();
                }
            }
            return _instance;
        }
    }
    
    [Header("经济配置")]
    [SerializeField] private EconomyConfig _economyConfig;
    
    [Header("等级配置")]
    [Tooltip("玩家等级配置（可选，如果不设置则使用默认配置）")]
    [SerializeField] private PlayerLevelConfig _playerLevelConfig;
    
    [Header("游戏数据")]
    [Tooltip("游戏数据配置（包含所有棋子数据）")]
    [SerializeField] private GameData _gameData;
    
    private int _currentGold = 0;
    private int _winStreak = 0;
    private int _loseStreak = 0;
    
    // 系统组件
    private ShopSystem _shopSystem;
    private PlayerLevelSystem _levelSystem;
    private PopulationSystem _populationSystem;
    private PlayerHealthSystem _healthSystem;
    private ChessPool _chessPool;
    
    // 属性
    public int CurrentGold => _currentGold;
    public int WinStreak => _winStreak;
    public int LoseStreak => _loseStreak;
    public ShopSystem ShopSystem => _shopSystem;
    public PlayerLevelSystem LevelSystem => _levelSystem;
    public PopulationSystem PopulationSystem => _populationSystem;
    public PlayerHealthSystem HealthSystem => _healthSystem;
    public EconomyConfig Config => _economyConfig;
    public int CurrentLevel => _levelSystem?.CurrentLevel ?? 1;
    public int CurrentExperience => _levelSystem?.CurrentExperience ?? 0;
    public int MaxPopulation => _populationSystem?.MaxPopulation ?? 3;
    public int CurrentPopulation => _populationSystem?.CurrentPopulation ?? 0;
    public int PlayerHP => _healthSystem?.CurrentHP ?? 100;
    public int PlayerMaxHP => _healthSystem?.MaxHP ?? 100;
    public ChessPool ChessPool => _chessPool;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeSystems();
        
        // 订阅事件
        EventSystem.Instance.Subscribe(GameEventType.RoundStart, OnRoundStart);
        EventSystem.Instance.Subscribe(GameEventType.BattleEnd, OnBattleEnd);
        EventSystem.Instance.Subscribe(GameEventType.PlayerLevelUp, OnPlayerLevelUp);
    }
    
    private void OnDestroy()
    {
        if (_instance == this && EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.RoundStart, OnRoundStart);
            EventSystem.Instance.Unsubscribe(GameEventType.BattleEnd, OnBattleEnd);
            EventSystem.Instance.Unsubscribe(GameEventType.PlayerLevelUp, OnPlayerLevelUp);
        }
    }
    
    /// <summary>
    /// 初始化所有系统
    /// </summary>
    private void InitializeSystems()
    {
        // 创建默认配置（如果没有指定）
        if (_economyConfig == null)
        {
            _economyConfig = ScriptableObject.CreateInstance<EconomyConfig>();
        }
        
        // 初始化等级系统
        _levelSystem = new PlayerLevelSystem();
        
        // 使用自定义配置或默认配置
        LevelConfig[] levelConfigs = null;
        if (_playerLevelConfig != null && _playerLevelConfig.LevelConfigs != null && _playerLevelConfig.LevelConfigs.Length > 0)
        {
            levelConfigs = _playerLevelConfig.LevelConfigs;
        }
        
        _levelSystem.Initialize(levelConfigs);
        
        // 初始化人口系统
        _populationSystem = new PopulationSystem();
        _populationSystem.SetMaxPopulation(_levelSystem.GetPopulationLimit());
        
        // 初始化生命值系统
        _healthSystem = new PlayerHealthSystem();
        int initialHP = _economyConfig != null ? _economyConfig.initialPlayerHP : 100;
        _healthSystem.Initialize(initialHP);
        
        // 初始化棋子池
        _chessPool = new ChessPool();
        
        // 从GameData加载棋子数据
        if (_gameData != null)
        {
            List<ChessData> allChesses = _gameData.GetAllChessData();
            if (allChesses != null && allChesses.Count > 0)
            {
                _chessPool.Initialize(allChesses);
            }
            else
            {
                Debug.LogWarning("GameData is empty! Please assign chess data.");
            }
        }
        else
        {
            Debug.LogWarning("GameData is not assigned! Please assign GameData in EconomyManager.");
        }
        
        // 初始化商店系统
        _shopSystem = new ShopSystem();
        _shopSystem.Initialize(_chessPool, _economyConfig.initialShopLevel, _economyConfig.maxShopLevel);
        
        // 设置初始金币
        _currentGold = _economyConfig.initialGold;
    }
    
    /// <summary>
    /// 初始化棋子池（需要外部调用，传入所有棋子数据）
    /// </summary>
    public void InitializeChessPool(List<ChessData> allChesses)
    {
        if (_chessPool != null)
        {
            _chessPool.Initialize(allChesses);
            SyncShopLevel(); // 同步商店等级
            _shopSystem.Refresh(); // 刷新商店
        }
    }
    
    /// <summary>
    /// 部署棋子到战场（检查人口限制）
    /// </summary>
    public bool DeployChess(ChessPiece chess)
    {
        if (_populationSystem == null) return false;
        return _populationSystem.TryDeployChess(chess);
    }
    
    /// <summary>
    /// 从战场移除棋子
    /// </summary>
    public bool UndeployChess(ChessPiece chess)
    {
        if (_populationSystem == null) return false;
        return _populationSystem.RemoveChess(chess);
    }
    
    /// <summary>
    /// 回合开始
    /// </summary>
    private void OnRoundStart(object round)
    {
        CalculateRoundIncome();
    }
    
    /// <summary>
    /// 战斗结束
    /// </summary>
    private void OnBattleEnd(object playerWin)
    {
        bool win = (bool)playerWin;
        if (win)
        {
            _winStreak++;
            _loseStreak = 0;
        }
        else
        {
            _loseStreak++;
            _winStreak = 0;
        }
    }
    
    /// <summary>
    /// 计算回合收入
    /// </summary>
    private void CalculateRoundIncome()
    {
        int income = _economyConfig.baseGoldPerRound;
        
        // 利息
        int interest = CalculateInterest();
        income += interest;
        
        // 连胜/连败奖励
        income += CalculateStreakChain();
        
        AddGold(income);
    }
    
    /// <summary>
    /// 计算利息
    /// </summary>
    private int CalculateInterest()
    {
        int interest = Mathf.FloorToInt(_currentGold * _economyConfig.interestRate);
        return Mathf.Min(interest, _economyConfig.maxInterest);
    }
    
    /// <summary>
    /// 计算连胜/连败奖励
    /// </summary>
    private int CalculateStreakChain()
    {
        int streak = Mathf.Max(_winStreak, _loseStreak);
        if (streak >= 3)
        {
            return Mathf.Min(streak - 2, 3); // 最多3金币
        }
        return 0;
    }
    
    /// <summary>
    /// 添加金币
    /// </summary>
    public void AddGold(int amount)
    {
        _currentGold += amount;
        EventSystem.Instance.Publish(GameEventType.GoldChanged, _currentGold);
    }
    
    /// <summary>
    /// 消费金币
    /// </summary>
    public bool SpendGold(int amount)
    {
        if (_currentGold < amount) return false;
        
        _currentGold -= amount;
        EventSystem.Instance.Publish(GameEventType.GoldChanged, _currentGold);
        return true;
    }
    
    /// <summary>
    /// 刷新商店
    /// </summary>
    public bool RefreshShop()
    {
        if (SpendGold(_economyConfig.shopRefreshCost))
        {
            _shopSystem.Refresh();
            EventSystem.Instance.Publish(GameEventType.ShopRefreshed, null);
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// 购买经验值
    /// </summary>
    public bool PurchaseExperience()
    {
        if (_levelSystem == null) return false;
        
        int cost = _economyConfig.experienceCost;
        if (!SpendGold(cost)) return false; // 检查金币是否足够
        
        if(_levelSystem.CurrentLevel >= _levelSystem.MaxLevel) return false; //是否已经达到最大等级

        bool leveledUp = false;
        _levelSystem.AddExperience(_economyConfig.experiencePerPurchase, out leveledUp);
        
        EventSystem.Instance.Publish(GameEventType.ExperiencePurchased, new ExperienceData
        {
            currentExp = _levelSystem.CurrentExperience,
            currentLevel = _levelSystem.CurrentLevel,
            leveledUp = leveledUp
        });
        
        // 如果升级了，更新人口上限和商店等级
        if (leveledUp)
        {
            UpdatePopulationLimit();
            SyncShopLevel();
            EventSystem.Instance.Publish(GameEventType.PlayerLevelUp, _levelSystem.CurrentLevel);
        }
        
        return true;
    }

    /// <summary>
    /// 获取经验值
    /// </summary>
    public bool AcquireExperience(int amount)
    {
        if (_levelSystem == null) return false;

        if (_levelSystem.CurrentLevel >= _levelSystem.MaxLevel) return false; //是否已经达到最大等级

        bool leveledUp = false;
        _levelSystem.AddExperience(amount, out leveledUp);

        EventSystem.Instance.Publish(GameEventType.ExperienceAcquired, new ExperienceData
        {
            currentExp = _levelSystem.CurrentExperience,
            currentLevel = _levelSystem.CurrentLevel,
            leveledUp = leveledUp
        });
        // 如果升级了，更新人口上限和商店等级
        if (leveledUp)
        {
            UpdatePopulationLimit();
            SyncShopLevel();
            EventSystem.Instance.Publish(GameEventType.PlayerLevelUp, _levelSystem.CurrentLevel);
        }

        return true;
    }
    
    /// <summary>
    /// 玩家升级回调
    /// </summary>
    private void OnPlayerLevelUp(object level)
    {
        UpdatePopulationLimit();
        SyncShopLevel();
    }
    
    /// <summary>
    /// 更新人口上限
    /// </summary>
    private void UpdatePopulationLimit()
    {
        if (_levelSystem != null && _populationSystem != null)
        {
            int newLimit = _levelSystem.GetPopulationLimit();
            _populationSystem.SetMaxPopulation(newLimit);
        }
    }
    
    /// <summary>
    /// 同步商店等级（商店等级通常等于玩家等级）
    /// </summary>
    private void SyncShopLevel()
    {
        if (_shopSystem != null && _levelSystem != null)
        {
            _shopSystem.SetShopLevel(_levelSystem.CurrentLevel);
        }
    }
    
    /// <summary>
    /// 获取升级所需经验值
    /// </summary>
    public int GetExperienceRequiredForNextLevel()
    {
        return _levelSystem?.GetExperienceRequiredForNextLevel() ?? 0;
    }
    
    /// <summary>
    /// 购买棋子
    /// </summary>
    public bool PurchaseChess(ChessData chessData)
    {
        if (chessData == null) return false;
        
        // 检查金币是否足够
        if (!SpendGold(chessData.cost)) return false;
        
        // 检查备战席是否有空位
        if (InventoryManager.Instance == null)
        {
            Debug.LogError("InventoryManager is not initialized!");
            // 退回金币
            AddGold(chessData.cost);
            return false;
        }
        
        if (InventoryManager.Instance.IsFull())
        {
            Debug.LogWarning("Inventory is full! Cannot purchase more chesses.");
            // 退回金币
            AddGold(chessData.cost);
            return false;
        }
        
        // 添加到备战席
        bool success = InventoryManager.Instance.AddChessToInventory(chessData);
        
        if (success)
        {
            EventSystem.Instance.Publish(GameEventType.ChessPiecePurchased, chessData);
        }
        else
        {
            // 如果添加失败，退回金币
            AddGold(chessData.cost);
        }
        
        return success;
    }
    
    /// <summary>
    /// 出售棋子
    /// </summary>
    public void SellChess(ChessPiece chess)
    {
        if (chess == null || chess.Data == null) return;
        
        // 检查棋子是否在备战席或战场
        bool isInInventory = false;
        bool isDeployed = false;
        
        if (InventoryManager.Instance != null)
        {
            var inventoryChesses = InventoryManager.Instance.GetAllInventoryChesses();
            isInInventory = inventoryChesses.Contains(chess);
        }
        
        if (DeploymentManager.Instance != null)
        {
            var deployedChesses = DeploymentManager.Instance.GetDeployedChesses();
            isDeployed = deployedChesses.Contains(chess);
        }
        
        if (!isInInventory && !isDeployed)
        {
            Debug.LogWarning("Chess is not in inventory or deployed!");
            return;
        }
        
        // 从备战席或战场移除
        if (isDeployed)
        {
            // 如果已部署，先撤回
            DeploymentManager.Instance.UndeployChessToInventory(chess);
        }
        
        if (isInInventory && InventoryManager.Instance != null)
        {
            InventoryManager.Instance.RemoveChessFromInventory(chess);
        }
        
        // 计算出售价格
        int sellPrice = CalculateSellPrice(chess.Data.cost);
        AddGold(sellPrice);
        
        // 销毁棋子对象
        if (chess != null)
        {
            Destroy(chess.gameObject);
        }
        
        EventSystem.Instance.Publish(GameEventType.ChessPieceSold, chess);
    }
    
    /// <summary>
    /// 计算出售价格
    /// </summary>
    private int CalculateSellPrice(int buyPrice)
    {
        return Mathf.FloorToInt(buyPrice);
    }
    
    /// <summary>
    /// 玩家受到伤害（战斗失败时调用）
    /// </summary>
    public void TakeDamage(int damage)
    {
        if (_healthSystem == null) return;
        
        _healthSystem.TakeDamage(damage);
        
        Debug.Log($"Player takes {damage} damage! Current HP: {_healthSystem.CurrentHP}/{_healthSystem.MaxHP}");
        
        // 注意：GameOver事件由PlayerHealthSystem在生命值归零时自动发布，不需要在这里重复调用
    }
    
    /// <summary>
    /// 玩家回复生命值
    /// </summary>
    public int Heal(int amount, bool canOverheal = false)
    {
        if (_healthSystem == null) return 0;
        return _healthSystem.Heal(amount, canOverheal);
    }
    
    /// <summary>
    /// 设置玩家最大生命值
    /// </summary>
    public void SetMaxHP(int maxHP)
    {
        if (_healthSystem == null) return;
        _healthSystem.SetMaxHP(maxHP);
    }
    
    /// <summary>
    /// 增加玩家最大生命值
    /// </summary>
    public void AddMaxHP(int amount)
    {
        if (_healthSystem == null) return;
        _healthSystem.AddMaxHP(amount);
    }
    
    /// <summary>
    /// 减少玩家最大生命值
    /// </summary>
    public void ReduceMaxHP(int amount)
    {
        if (_healthSystem == null) return;
        _healthSystem.ReduceMaxHP(amount);
    }
    
    /// <summary>
    /// 获取棋子池（供EnemyManager使用）
    /// </summary>
    public ChessPool GetChessPool()
    {
        return _chessPool;
    }
}

/// <summary>
/// 商店系统
/// </summary>
public class ShopSystem
{
    private ChessPool _chessPool;
    private List<ChessData> _currentShop = new List<ChessData>();
    private int _shopLevel = 1;
    private int _maxShopLevel = 10;
    private const int SHOP_SIZE = 5; // 商店显示5个棋子
    
    public List<ChessData> CurrentShop => _currentShop;
    public int ShopLevel => _shopLevel;
    public int MaxShopLevel => _maxShopLevel;
    
    /// <summary>
    /// 初始化商店系统
    /// </summary>
    public void Initialize(ChessPool chessPool, int initialLevel = 1, int maxLevel = 10)
    {
        _chessPool = chessPool;
        _shopLevel = initialLevel;
        _maxShopLevel = maxLevel;
        Refresh();
    }
    
    /// <summary>
    /// 刷新商店
    /// </summary>
    public void Refresh()
    {
        if (_chessPool == null)
        {
            Debug.LogWarning("ChessPool is not initialized!");
            return;
        }
        
        _currentShop.Clear();
        
        // 根据商店等级生成5个棋子
        for (int i = 0; i < SHOP_SIZE; i++)
        {
            ChessData chess = _chessPool.GetRandomChess(_shopLevel);
            if (chess != null)
            {
                _currentShop.Add(chess);
            }
        }
    }
    
    /// <summary>
    /// 升级商店
    /// </summary>
    public bool LevelUp()
    {
        if (_shopLevel < _maxShopLevel)
        {
            _shopLevel++;
            return true;
        }
        return false;
    }
    
    /// <summary>
    /// 设置商店等级（通常由玩家等级决定）
    /// </summary>
    public void SetShopLevel(int level)
    {
        _shopLevel = Mathf.Clamp(level, 1, _maxShopLevel);
    }
}

