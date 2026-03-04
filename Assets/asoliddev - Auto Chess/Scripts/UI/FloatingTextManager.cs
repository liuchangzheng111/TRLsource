using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// 浮动文本管理器 - 管理所有浮动文本的创建和显示
/// </summary>
public class FloatingTextManager : MonoBehaviour
{
    private static FloatingTextManager _instance;
    public static FloatingTextManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<FloatingTextManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("FloatingTextManager");
                    _instance = go.AddComponent<FloatingTextManager>();
                }
            }
            return _instance;
        }
    }
    
    [Header("预制件设置")]
    [Tooltip("浮动文本预制件")]
    [SerializeField] private GameObject _floatingTextPrefab;
    
    [Header("Canvas设置")]
    [Tooltip("世界空间Canvas（用于显示浮动文本）")]
    [SerializeField] private Canvas _worldCanvas;
    
    [Header("对象池设置")]
    [Tooltip("是否使用对象池")]
    [SerializeField] private bool _useObjectPool = true;
    
    [Tooltip("对象池初始大小")]
    [SerializeField] private int _poolInitialSize = 20;
    
    [Tooltip("对象池最大大小")]
    [SerializeField] private int _poolMaxSize = 100;
    
    // 对象池
    private ObjectPool<FloatingText> _floatingTextPool;
    
    // 当前活跃的浮动文本列表
    private List<FloatingText> _activeFloatingTexts = new List<FloatingText>();
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        // 初始化对象池
        if (_useObjectPool)
        {
            InitializePool();
        }
        
        // 如果没有设置Canvas，尝试从WorldCanvasManager获取
        if (_worldCanvas == null && WorldCanvasManager.Instance != null)
        {
            _worldCanvas = WorldCanvasManager.Instance.WorldCanvas;
        }
        
        // 订阅伤害事件
        SubscribeToEvents();
    }
    
    private void OnDestroy()
    {
        UnsubscribeFromEvents();
        
        // 清理对象池
        if (_floatingTextPool != null)
        {
            _floatingTextPool.Clear();
        }
    }
    
    /// <summary>
    /// 初始化对象池
    /// </summary>
    private void InitializePool()
    {
        if (_floatingTextPrefab == null)
        {
            Debug.LogWarning("FloatingTextManager: FloatingText prefab is not assigned!");
            return;
        }
        
        _floatingTextPool = new ObjectPool<FloatingText>(
            createFunc: () => CreateFloatingText(),
            actionOnGet: (text) => text.gameObject.SetActive(true),
            actionOnRelease: (text) => text.gameObject.SetActive(false),
            actionOnDestroy: (text) => Destroy(text.gameObject),
            collectionCheck: false,
            defaultCapacity: _poolInitialSize,
            maxSize: _poolMaxSize
        );
    }
    
    /// <summary>
    /// 创建浮动文本对象
    /// </summary>
    private FloatingText CreateFloatingText()
    {
        GameObject go;
        if (_worldCanvas != null)
        {
            go = Instantiate(_floatingTextPrefab, _worldCanvas.transform);
        }
        else
        {
            go = Instantiate(_floatingTextPrefab);
        }
        
        FloatingText floatingText = go.GetComponent<FloatingText>();
        if (floatingText == null)
        {
            floatingText = go.AddComponent<FloatingText>();
        }
        
        return floatingText;
    }
    
    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Subscribe(GameEventType.DamageDealt, OnDamageDealt);
            EventSystem.Instance.Subscribe(GameEventType.HealDealt, OnHealDealt);
        }
    }
    
    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.DamageDealt, OnDamageDealt);
            EventSystem.Instance.Unsubscribe(GameEventType.HealDealt, OnHealDealt);
        }
    }
    
    /// <summary>
    /// 伤害事件回调
    /// </summary>
    private void OnDamageDealt(object data)
    {
        if (data is AttackResult attackResult && attackResult.Success)
        {
            ShowDamageText(
                attackResult.Target.transform.position,
                attackResult.FinalDamage,
                ConvertDamageType(attackResult.DamageType),
                attackResult.IsCritical
            );
        }
    }
    
    /// <summary>
    /// 治疗事件回调
    /// </summary>
    private void OnHealDealt(object data)
    {
        if (data is HealData healData && healData.Target != null && healData.ActualAmount > 0)
        {
            ShowHealText(
                healData.Target.transform.position,
                healData.ActualAmount
            );
        }
    }
    
    /// <summary>
    /// 转换伤害类型
    /// </summary>
    private DamageType ConvertDamageType(Action actionType)
    {
        switch (actionType)
        {
            case Action.PhysicalDamage:
                return DamageType.Physical;
            case Action.MagicalDamage:
                return DamageType.Magical;
            case Action.TrueDamage:
                return DamageType.Real;
            default:
                return DamageType.Physical;
        }
    }
    
    /// <summary>
    /// 显示伤害文本
    /// </summary>
    /// <param name="position">世界坐标位置</param>
    /// <param name="damage">伤害值</param>
    /// <param name="damageType">伤害类型</param>
    /// <param name="isCritical">是否暴击</param>
    public void ShowDamageText(Vector3 position, float damage, DamageType damageType, bool isCritical = false)
    {
        FloatingText floatingText = GetFloatingText();
        if (floatingText != null)
        {
            floatingText.InitDamage(position, damage, damageType, isCritical);
            _activeFloatingTexts.Add(floatingText);
        }
    }
    
    /// <summary>
    /// 显示治疗文本
    /// </summary>
    /// <param name="position">世界坐标位置</param>
    /// <param name="healAmount">治疗量</param>
    public void ShowHealText(Vector3 position, float healAmount)
    {
        FloatingText floatingText = GetFloatingText();
        if (floatingText != null)
        {
            floatingText.InitHeal(position, healAmount);
            _activeFloatingTexts.Add(floatingText);
        }
    }
    
    /// <summary>
    /// 获取浮动文本对象（从对象池或创建新对象）
    /// </summary>
    private FloatingText GetFloatingText()
    {
        if (_useObjectPool && _floatingTextPool != null)
        {
            return _floatingTextPool.Get();
        }
        else
        {
            return CreateFloatingText();
        }
    }
    
    /// <summary>
    /// 释放浮动文本对象（返回到对象池）
    /// </summary>
    public void ReleaseFloatingText(FloatingText floatingText)
    {
        if (floatingText == null) return;
        
        _activeFloatingTexts.Remove(floatingText);
        
        if (_useObjectPool && _floatingTextPool != null)
        {
            _floatingTextPool.Release(floatingText);
        }
        else
        {
            Destroy(floatingText.gameObject);
        }
    }
    
    /// <summary>
    /// 清理所有浮动文本
    /// </summary>
    public void ClearAllFloatingTexts()
    {
        foreach (var text in _activeFloatingTexts.ToArray())
        {
            if (text != null)
            {
                ReleaseFloatingText(text);
            }
        }
        _activeFloatingTexts.Clear();
    }
}
