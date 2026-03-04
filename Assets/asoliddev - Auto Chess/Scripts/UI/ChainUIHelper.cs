using UnityEngine;
using UnityEngine.UI;
using TMPro;

/// <summary>
/// 羁绊UI辅助类 - 提供通用的羁绊UI更新方法
/// </summary>
public static class ChainUIHelper
{
    /// <summary>
    /// 更新单个羁绊类型的UI显示
    /// </summary>
    /// <param name="chainType">羁绊类型</param>
    /// <param name="nameText">名称文本组件</param>
    /// <param name="iconImage">图标图片组件</param>
    public static void UpdateChainTypeUI(ChessChainType chainType, TextMeshProUGUI nameText, Image iconImage)
    {
        if (chainType == null)
        {
            // 隐藏UI
            SetChainTypeUIVisible(nameText, iconImage, false);
            return;
        }

        // 显示UI
        SetChainTypeUIVisible(nameText, iconImage, true);
        
        if (nameText != null)
        {
            nameText.text = chainType.displayName;
        }

        if (iconImage != null)
        {
            iconImage.sprite = chainType.icon;
        }
    }

    /// <summary>
    /// 设置羁绊类型UI的可见性
    /// </summary>
    private static void SetChainTypeUIVisible(TextMeshProUGUI nameText, Image iconImage, bool visible)
    {
        if (nameText != null)
        {
            nameText.text = visible ? nameText.text : "";
            nameText.gameObject.SetActive(visible);
        }
        
        if (iconImage != null)
        {
            if (!visible)
            {
                iconImage.sprite = null;
            }
            iconImage.gameObject.SetActive(visible);
        }
    }

    /// <summary>
    /// 查找Transform（支持多种命名方式）
    /// </summary>
    /// <param name="parent">父Transform</param>
    /// <param name="names">可能的名称数组</param>
    /// <returns>找到的Transform，如果未找到返回null</returns>
    public static Transform FindTransform(Transform parent, params string[] names)
    {
        if (parent == null) return null;

        foreach (string name in names)
        {
            Transform found = parent.Find(name);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }

    /// <summary>
    /// 获取稀有度颜色（带透明度）
    /// </summary>
    /// <param name="cost">棋子费用</param>
    /// <param name="alpha">透明度（0-255）</param>
    /// <returns>颜色</returns>
    public static Color32 GetRarityColor(int cost, byte alpha = 255)
    {
        if (ShopUIManager.Instance != null && cost > 0 && cost <= 5)
        {
            var colors = ShopUIManager.Instance.RarityColors;
            if (colors != null && cost - 1 < colors.Length)
            {
                Color color = colors[cost - 1];
                return new Color32(
                    (byte)(color.r * 255),
                    (byte)(color.g * 255),
                    (byte)(color.b * 255),
                    alpha
                );
            }
        }

        return new Color32(255, 255, 255, alpha);
    }

    /// <summary>
    /// 更新成员UI的图标和费用显示
    /// </summary>
    /// <param name="memberUI">成员UI GameObject</param>
    /// <param name="chessData">棋子数据</param>
    /// <param name="isDeployed">是否已部署</param>
    public static void UpdateMemberUI(GameObject memberUI, ChessData chessData, bool isDeployed)
    {
        if (memberUI == null || chessData == null) return;

        // 更新图标
        Transform iconTransform = FindTransform(memberUI.transform, "Image", "Icon", "icon");
        if (iconTransform != null)
        {
            Image image = iconTransform.GetComponent<Image>();
            if (image != null)
            {
                image.sprite = chessData.icon;
                image.color = isDeployed ? new Color32(255, 255, 255, 255) : new Color32(255, 255, 255, 80);
            }
        }

        // 更新费用图标颜色
        Transform costTransform = FindTransform(memberUI.transform, "cost", "Cost");
        if (costTransform != null)
        {
            Image image = costTransform.GetComponent<Image>();
            if (image != null)
            {
                byte alpha = isDeployed ? (byte)120 : (byte)50;
                image.color = GetRarityColor(chessData.cost, alpha);
            }
        }
    }
}
