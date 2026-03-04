using UnityEngine;

/// <summary>
/// 生命值组件 - Unity组件，用于挂载到棋子对象上
/// </summary>
public class HealthComponent : MonoBehaviour
{
    // 生命值系统
    private HealthSystem _healthSystem;

    // 父级棋子组件
    private ChessPiece _chessPiece;

    // 生成棋子时由上层负责设置初始生命值和挂载生命值组件，因此这里不需要设置
    private float maxHealth = 100f;   // 默认初始生命值
    
    // 生命值系统属性封装
    public HealthSystem HealthSystem
    {
        get
        {
            if (_healthSystem == null)
            {
                _healthSystem = new HealthSystem(maxHealth);
            }
            return _healthSystem;
        }
    }
    
    // Awake函数
    private void Awake()
    {
        // 获取ChessPiece组件
        _chessPiece = GetComponent<ChessPiece>();

        if (_chessPiece == null)
        {
            Debug.LogError($"HealthComponent on {gameObject.name} requires ChessPiece component!");
            return;
        }
    }
    
    private void Start()
    {
        // 初始化最大生命值
        if (_chessPiece.Data != null)
        {
            _healthSystem = new HealthSystem(_chessPiece.Data.maxHealth);
        }
        else
        {
            Debug.LogError("_chessPiece.Data is null");
        }

        // 确保订阅死亡事件
        if (_healthSystem != null)
        {
            _healthSystem.OnDeath += OnHealthSystemDeath;
        }
    }

    /// <summary>
    /// 改变最大生命值数值
    /// </summary>
    public void ChangeMaxHealth(float health)
    {
        maxHealth = health;
    }

    /// <summary>
    /// 生命值系统死亡事件回调
    /// </summary>
    private void OnHealthSystemDeath(object sender, System.EventArgs e)
    {
        // 获取ChessPiece组件
        ChessPiece chessPiece = GetComponent<ChessPiece>();
        if (chessPiece != null)
        {
            // 发布棋子死亡事件
            if (EventSystem.Instance != null)
            {
                EventSystem.Instance.Publish(GameEventType.ChessPieceDeath, chessPiece);
            }
        }
    }
    
    private void OnDestroy()
    {
        // 取消订阅事件
        if (_healthSystem != null)
        {
            _healthSystem.OnDeath -= OnHealthSystemDeath;
        }
    }

    // 重置生命值
    public void ResetHealth()
    {
        HealthSystem.ResetHealth();
    }
    
    /// <summary>
    /// 应用治疗
    /// </summary>
    /// <param name="amount">治疗量</param>
    /// <param name="source">治疗来源（可选）</param>
    /// <returns>实际治疗量</returns>
    public float ApplyHealing(float amount, string source = "")
    {
        if (_healthSystem == null || amount <= 0) return 0;
        
        float actualAmount = _healthSystem.ApplyHealing(amount);
        
        // 发布治疗事件
        if (actualAmount > 0 && EventSystem.Instance != null)
        {
            HealData healData = new HealData(_chessPiece, amount, actualAmount, source);
            EventSystem.Instance.Publish(GameEventType.HealDealt, healData);
        }
        
        return actualAmount;
    }
}
