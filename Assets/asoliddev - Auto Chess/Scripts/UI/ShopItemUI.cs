using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 商店物品UI组件 - 显示单个商店物品的信息
/// </summary>
public class ShopItemUI : MonoBehaviour
{
    [Header("UI引用")]
    [SerializeField] private Image _backgroundImage;
    [SerializeField] private Image _iconImage;
    [SerializeField] private TextMeshProUGUI _nameText;
    [SerializeField] private TextMeshProUGUI _costText;
    
    [Header("按钮引用")]
    [SerializeField] private Button _purchaseButton;
    
    [Header("羁绊信息")]
    [SerializeField] private TextMeshProUGUI _type1Text;
    [SerializeField] private Image _type1Icon;
    [SerializeField] private TextMeshProUGUI _type2Text;
    [SerializeField] private Image _type2Icon;
    [SerializeField] private TextMeshProUGUI _type3Text;
    [SerializeField] private Image _type3Icon;
    
    private ChessData _chessData;
    private int _shopIndex;
    
    private void Awake()
    {
        // 初始化按钮事件
        if (_purchaseButton != null)
        {
            _purchaseButton.onClick.RemoveAllListeners();
            _purchaseButton.onClick.AddListener(OnPurchaseClicked);
        }
    }
    
    /// <summary>
    /// 初始化商店物品UI
    /// </summary>
    public void Initialize(ChessData chessData, int index)
    {
        _chessData = chessData;
        _shopIndex = index;
        
        if (chessData == null)
        {
            Hide();
            return;
        }
        
        UpdateUI();
        UpdateButtonState();
        Show();
    }
    
    /// <summary>
    /// 更新UI显示
    /// </summary>
    private void UpdateUI()
    {
        if (_chessData == null) return;
        
        // 更新基础信息
        if (_nameText != null)
            _nameText.text = _chessData.chessName;
        
        if (_costText != null)
            _costText.text = _chessData.cost.ToString();
        
        if (_iconImage != null && _chessData.icon != null)
            _iconImage.sprite = _chessData.icon;
        
        // 更新稀有度背景颜色
        UpdateRarityColor();
        
        // 更新羁绊信息
        UpdateTypeInfo();
    }
    
    /// <summary>
    /// 更新稀有度背景颜色
    /// </summary>
    private void UpdateRarityColor()
    {
        if (_backgroundImage == null) return;
        
        int cost = _chessData.cost;
        int colorIndex = Mathf.Clamp(cost - 1, 0, ShopUIManager.Instance.GetRarityColors().Length - 1);
        
        _backgroundImage.color = ShopUIManager.Instance.GetRarityColors()[colorIndex];
    }
    
    /// <summary>
    /// 更新按钮状态（根据金币和人口）
    /// </summary>
    private void UpdateButtonState()
    {
        if (_purchaseButton == null) return;
        
        bool canPurchase = CanPurchase();
        _purchaseButton.interactable = canPurchase;
    }
    
    /// <summary>
    /// 检查是否可以购买
    /// </summary>
    private bool CanPurchase()
    {
        if (_chessData == null) return false;
        if (EconomyManager.Instance == null) return false;
        
        // 检查金币
        if (EconomyManager.Instance.CurrentGold < _chessData.cost)
            return false;
        
        return true;
    }
    
    /// <summary>
    /// 更新羁绊信息
    /// </summary>
    private void UpdateTypeInfo()
    {
        if (_chessData == null) return;

        // 更新第一个羁绊类型
        UpdateChainTypeUI(_chessData.type1, _type1Text, _type1Icon);

        // 更新第二个羁绊类型
        UpdateChainTypeUI(_chessData.type2, _type2Text, _type2Icon);

        // 更新第三个羁绊类型
        UpdateChainTypeUI(_chessData.type3, _type3Text, _type3Icon);
    }

    /// <summary>
    /// 更新单个羁绊类型的UI显示
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    /// <param name="text">文本组件</param>
    /// <param name="icon">图标组件</param>
    private void UpdateChainTypeUI(ChessChainType chainType, TextMeshProUGUI text, Image icon)
    {
        ChainUIHelper.UpdateChainTypeUI(chainType, text, icon);
    }
    
    /// <summary>
    /// 显示UI
    /// </summary>
    public void Show()
    {
        gameObject.SetActive(true);
    }
    
    /// <summary>
    /// 隐藏UI
    /// </summary>
    public void Hide()
    {
        gameObject.SetActive(false);
    }
    
    /// <summary>
    /// 点击购买按钮
    /// </summary>
    public void OnPurchaseClicked()
    {
        if (_chessData != null)
        {
            ShopUIManager.Instance?.OnShopItemClicked(_shopIndex);
        }
    }
    
    /// <summary>
    /// 获取当前棋子数据
    /// </summary>
    public ChessData GetChessData()
    {
        return _chessData;
    }
    
    /// <summary>
    /// 刷新按钮状态（供外部调用，例如金币变化时）
    /// </summary>
    public void RefreshButtonState()
    {
        UpdateButtonState();
    }
}
