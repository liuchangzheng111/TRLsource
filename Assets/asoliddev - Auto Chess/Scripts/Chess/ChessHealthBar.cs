using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;

/// <summary>
/// 棋子血条 - 显示棋子的生命值和护盾，以及装备图标
/// </summary>
public class ChessHealthBar : MonoBehaviour
{
    [Header("血条组件")]
    public Image fillImage;  // 生命值填充图片

    [Header("护盾组件")]
    public Image ShieldFill;  // 护盾填充图片
    public Image ShieldBarBackground;  // 护盾背景图片

    [Header("装备显示")]
    [SerializeField] private GameObject _equipped1;
    [SerializeField] private GameObject _equipped2;
    [SerializeField] private GameObject _equipped3;
    [SerializeField] private GameObject _equipmentUIPrefab; // 装备UI预制件
    [SerializeField] private float _equipmentOffsetY = 0.3f; // 装备图标相对血条的Y偏移
    [SerializeField] private float _equipmentSpacingX = 0.15f; // 装备图标之间的X间距

    // 棋子引用
    private ChessPiece _chessPiece;
    private CanvasGroup _canvasGroup;

    // 血条高度偏移（根据棋子大小调整）
    private float _baseHeightOffset = 1.5f;
    private float _scaleMultiplier = 1.5f;

    private void Start()
    {
        _canvasGroup = GetComponent<CanvasGroup>();
        if (_canvasGroup == null)
        {
            _canvasGroup = gameObject.AddComponent<CanvasGroup>();
        }

        // 订阅装备事件
        SubscribeToEvents();
    }

    private void Update()
    {
        if (_chessPiece != null)
        {
            // 更新血条位置（根据棋子位置计算）
            float heightOffset = _baseHeightOffset + _scaleMultiplier * _chessPiece.transform.localScale.x;
            transform.position = _chessPiece.transform.position + new Vector3(0, heightOffset, 0);

            // 更新生命值显示
            UpdateHealthBar();

            // 更新护盾显示
            UpdateShieldBar();
        }
        else
        {
            // 棋子被销毁，销毁血条
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 初始化血条（棋子创建时调用）
    /// </summary>
    /// <param name="chessPiece">关联的棋子对象</param>
    public void Initialize(ChessPiece chessPiece)
    {
        if (chessPiece == null)
        {
            Debug.LogError("ChessHealthBar: Cannot initialize with null chessPiece!");
            Destroy(gameObject);
            return;
        }

        _chessPiece = chessPiece;

        // 根据棋子阵营设置血条颜色（根据旧代码逻辑）
        if (fillImage != null)
        {
            if (chessPiece.IsPlayerSide)
            {
                fillImage.color = Color.green;  // 玩家方 - 绿色
            }
            else
            {
                fillImage.color = Color.red;    // 敌方 - 红色
            }
        }

        // 初始化装备显示
        if (_equipped1 != null) _equipped1.SetActive(false);
        if (_equipped2 != null) _equipped2.SetActive(false);
        if (_equipped3 != null) _equipped3.SetActive(false);

        // 订阅生命值变化事件
        if (_chessPiece.HealthComponent != null && _chessPiece.HealthComponent.HealthSystem != null)
        {
            _chessPiece.HealthComponent.HealthSystem.OnHealthChanged += OnHealthChanged;
            _chessPiece.HealthComponent.HealthSystem.OnDeath += OnDeath;
        }

        // 初始化装备显示（确保装备数据正确传递）
        UpdateEquipmentBar();
    }

    /// <summary>
    /// 订阅事件
    /// </summary>
    private void SubscribeToEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Subscribe(GameEventType.EquipmentEquipped, OnEquipmentChanged);
            EventSystem.Instance.Subscribe(GameEventType.EquipmentUnequipped, OnEquipmentChanged);
        }
    }

    /// <summary>
    /// 取消订阅事件
    /// </summary>
    private void UnsubscribeFromEvents()
    {
        if (EventSystem.Instance != null)
        {
            EventSystem.Instance.Unsubscribe(GameEventType.EquipmentEquipped, OnEquipmentChanged);
            EventSystem.Instance.Unsubscribe(GameEventType.EquipmentUnequipped, OnEquipmentChanged);
        }
    }

    /// <summary>
    /// 装备变化事件回调
    /// </summary>
    private void OnEquipmentChanged(object data)
    {
        if (data is EquipmentEventData eventData && eventData.ChessPiece == _chessPiece)
        {
            UpdateEquipmentBar();
        }
    }

    /// <summary>
    /// 更新生命值显示
    /// </summary>
    private void UpdateHealthBar()
    {
        if (_chessPiece == null || _chessPiece.HealthComponent == null ||
            _chessPiece.HealthComponent.HealthSystem == null || fillImage == null)
        {
            return;
        }

        var healthSystem = _chessPiece.HealthComponent.HealthSystem;
        float currentHealth = healthSystem.CurrentHealth;
        float maxHealth = healthSystem.MaxHealth;

        if (maxHealth > 0)
        {
            // 更新血条填充量（根据旧代码逻辑）
            fillImage.fillAmount = currentHealth / maxHealth;
        }

        // 控制血条显示/隐藏（根据旧代码逻辑）
        if (_canvasGroup != null)
        {
            if (currentHealth <= 0)
            {
                _canvasGroup.alpha = 0;  // 死亡时隐藏
            }
            else
            {
                _canvasGroup.alpha = 1;  // 存活时显示
            }
        }
    }

    /// <summary>
    /// 更新护盾显示（根据旧代码逻辑）
    /// </summary>
    private void UpdateShieldBar()
    {
        if (_chessPiece == null || _chessPiece.HealthComponent == null ||
            _chessPiece.HealthComponent.HealthSystem == null)
        {
            return;
        }

        var healthSystem = _chessPiece.HealthComponent.HealthSystem;
        float currentShield = healthSystem.CurrentShield;

        if (ShieldFill != null && ShieldBarBackground != null)
        {
            if (currentShield <= 0)
            {
                // 无护盾时隐藏
                ShieldFill.color = new Color32(255, 255, 255, 0);
                ShieldBarBackground.color = new Color32(255, 255, 255, 0);
                ShieldFill.fillAmount = 0;
            }
            else
            {
                // 计算护盾百分比（需要最大护盾值，暂时使用当前生命值作为参考）
                float maxShield = healthSystem.MaxHealth; // TODO: 实现最大护盾值，使用实际值
                ShieldFill.fillAmount = currentShield / maxShield;
            }
        }
    }

    /// <summary>
    /// 更新装备显示
    /// </summary>
    public void UpdateEquipmentBar()
    {
        if (_chessPiece == null || _chessPiece.EquipmentComponent == null) return;

        var equippedItems = _chessPiece.EquipmentComponent.EquippedItems;
        var equipmentSlots = new[] { _equipped1, _equipped2, _equipped3 };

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
                }
            }
        }
    }

    /// <summary>
    /// 生命值变化事件回调
    /// </summary>
    private void OnHealthChanged(object sender, HealthChangedEventArgs e)
    {
        // Update方法每一帧会自动更新显示
    }

    /// <summary>
    /// 死亡事件回调
    /// </summary>
    private void OnDeath(object sender, System.EventArgs e)
    {
        if (_canvasGroup != null)
        {
            _canvasGroup.alpha = 0;  // 隐藏血条
        }
    }

    private void OnDestroy()
    {
        // 取消订阅事件
        if (_chessPiece != null && _chessPiece.HealthComponent != null &&
            _chessPiece.HealthComponent.HealthSystem != null)
        {
            _chessPiece.HealthComponent.HealthSystem.OnHealthChanged -= OnHealthChanged;
            _chessPiece.HealthComponent.HealthSystem.OnDeath -= OnDeath;
        }

        UnsubscribeFromEvents();
    }
}
