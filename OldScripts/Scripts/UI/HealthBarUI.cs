using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 血条UI管理器
/// </summary>
public class HealthBarUI : MonoBehaviour
{
    [Header("血条组件")]
    public Slider healthSlider;
    public Image fillImage;
    public TextMeshProUGUI valueText;

    [Header("护盾组件")]
    public Slider ShieldSlider;
    public Image ShieldFillImage;
    public TextMeshProUGUI ShieldValueText;

    [Header("颜色设置")]
    public Color fullHealthColor = Color.green;
    public Color mediumHealthColor = Color.yellow;
    public Color lowHealthColor = Color.red;
    
    [Header("颜色阈值")]
    [Range(0f, 1f)]
    public float mediumHealthThreshold = 0.5f;
    [Range(0f, 1f)]
    public float lowHealthThreshold = 0.25f;
    
    /// <summary>
    /// 更新血条显示
    /// </summary>
    /// <param name="currentHealth">当前生命值</param>
    /// <param name="maxHealth">最大生命值</param>
    public void UpdateHealthBar(float currentHealth, float maxHealth, ChessShield ChessShield)
    {
        if (healthSlider == null || maxHealth <= 0)
            return;
            
        //计算生命值百分比
        float healthPercentage = currentHealth / maxHealth;
        
        //更新血条值
        healthSlider.value = healthPercentage;
        
        //更新数值文本
        if (valueText != null)
        {
            if (currentHealth <= 0)
                valueText.text = $"0 / {maxHealth:F0}";
            else
                valueText.text = $"{currentHealth:F0} / {maxHealth:F0}";
        }
        
        //更新血条颜色
        UpdateHealthBarColor(healthPercentage);

        if (ChessShield != null)
            //更新护盾条
            UpdateShieldBar(ChessShield);
    }

    /// <summary>
    /// 更新护盾条
    /// </summary>
    private void UpdateShieldBar(ChessShield ChessShield)
    {
        //无护盾
        if(ChessShield.TotalCurrentShield == 0)
        {
            ShieldFillImage.color = new Color32(255, 255, 255, 0);

            ShieldValueText.text = "";
        }
        else
        {
            if (ShieldSlider == null)
                return;

            ShieldFillImage.color = new Color32(150, 200, 255, 255);

            float ShieldPercentage = ChessShield.TotalCurrentShield / ChessShield.TotalMaxShield;

            //更新护盾值
            ShieldSlider.value = ShieldPercentage;

            //更新数值文本
            if (ShieldValueText != null)
            {
                ShieldValueText.text = ((int)ChessShield.TotalCurrentShield).ToString();
            }
        }
    }

    /// <summary>
    /// 更新血条颜色
    /// </summary>
    /// <param name="healthPercentage">生命值百分比</param>
    private void UpdateHealthBarColor(float healthPercentage)
    {
        if (fillImage == null)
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
        fillImage.color = Color.Lerp(fillImage.color, targetColor, Time.deltaTime * 5f);
    }
    
    /// <summary>
    /// 设置血条颜色
    /// </summary>
    /// <param name="color">目标颜色</param>
    public void SetHealthBarColor(Color color)
    {
        if (fillImage != null)
        {
            fillImage.color = color;
        }
    }
    
    /// <summary>
    /// 获取当前生命值百分比
    /// </summary>
    /// <returns>生命值百分比</returns>
    public float GetHealthPercentage()
    {
        return healthSlider != null ? healthSlider.value : 0f;
    }
} 