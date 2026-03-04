using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 羁绊UI元素 - 封装单个羁绊UI的组件引用，避免重复查找
/// </summary>
public class ChainUIElement : MonoBehaviour
{
    [Header("UI组件引用（自动查找）")]
    private Image _iconImage;
    private TextMeshProUGUI _nameText;
    private TextMeshProUGUI _countText;
    private TextMeshProUGUI _levelText;
    private Image _backgroundImage;

    private bool _isInitialized = false;

    /// <summary>
    /// 初始化UI组件引用
    /// </summary>
    private void InitializeComponents()
    {
        if (_isInitialized) return;

        // 查找图标
        Transform iconTransform = ChainUIHelper.FindTransform(transform, "icon", "Icon");
        if (iconTransform != null)
        {
            _iconImage = iconTransform.GetComponent<Image>();
        }

        // 查找名称
        Transform nameTransform = ChainUIHelper.FindTransform(transform, "name", "Name");
        if (nameTransform != null)
        {
            _nameText = nameTransform.GetComponent<TextMeshProUGUI>();
        }

        // 查找数量
        Transform countTransform = ChainUIHelper.FindTransform(transform, "count", "Count");
        if (countTransform != null)
        {
            _countText = countTransform.GetComponent<TextMeshProUGUI>();
        }

        // 查找等级
        Transform levelTransform = ChainUIHelper.FindTransform(transform, "level", "Level");
        if (levelTransform != null)
        {
            _levelText = levelTransform.GetComponent<TextMeshProUGUI>();
        }

        // 获取背景图片
        _backgroundImage = GetComponent<Image>();

        _isInitialized = true;
    }

    /// <summary>
    /// 更新羁绊UI显示
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    /// <param name="count">羁绊数量</param>
    public void UpdateChainUI(ChessChainType chainType, int count)
    {
        InitializeComponents();

        if (chainType == null)
        {
            gameObject.SetActive(false);
            return;
        }

        gameObject.SetActive(true);

        // 更新图标
        if (_iconImage != null)
        {
            _iconImage.sprite = chainType.icon;
        }

        // 更新名称
        if (_nameText != null)
        {
            _nameText.text = chainType.displayName;
        }

        // 更新数量
        if (_countText != null)
        {
            _countText.text = count.ToString();
        }

        // 更新等级文本
        if (_levelText != null && chainType.chain != null)
        {
            _levelText.text = GetChainLevelText(chainType, count);
        }
    }

    /// <summary>
    /// 获取羁绊等级文本
    /// </summary>
    private string GetChainLevelText(ChessChainType chainType, int currentCount)
    {
        if (chainType == null || chainType.chain == null || chainType.chain.chainEnable == null) 
            return "";

        int activeLevel = chainType.GetActiveLevel(currentCount);
        string levelText = "";

        for (int j = 0; j < chainType.chain.chainEnable.Length; j++)
        {
            int requiredCount = chainType.chain.chainEnable[j];
            
            if (currentCount < requiredCount)
            {
                levelText += requiredCount.ToString();   
            }
            else
            {
                // 已达到此等级，显示为绿色
                levelText += $"<color=green>{requiredCount}</color>";
            }

            if (j < chainType.chain.chainEnable.Length - 1)
            {
                levelText += "/";
            }
        }

        return levelText;
    }

    /// <summary>
    /// 设置颜色
    /// </summary>
    public void SetColor(Color32 colorBackground, Color32 colorImage)
    {
        InitializeComponents();
        
        if (_backgroundImage != null)
        {
            _backgroundImage.color = colorBackground;
        }
        if (_iconImage != null)
        {
            _iconImage.color = colorImage;
        }
    }

    /// <summary>
    /// 设置特殊羁绊框架
    /// </summary>
    public void SetSpecialChainSprite(Sprite sprite)
    {
        _backgroundImage.sprite = sprite;
    }
}
