using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class EquipmentDetailUI : MonoBehaviour
{
    public GameObject Panel;
    public TextMeshProUGUI NameText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI qualityText;
    public Image image;

    private bool isVisible = false;
    private Equipment currentEquipment;

    private void Start()
    {
        //初始化时隐藏浮动窗口
        if (Panel != null)
        {
            Panel.SetActive(false);
        }
    }

    private void Update()
    {

    }


    /// <summary>
    /// 显示装备详细窗口
    /// </summary>
    /// <param name="debuff"></param>
    public void ShowPanel(Equipment equipment)
    {
        if (Panel == null || equipment == null)
        {
            return;
        }

        currentEquipment = equipment;



        //显示浮动窗口
        Panel.SetActive(true);
        isVisible = true;

        //更新内容
        UpdateContent(currentEquipment);
    }

    /// <summary>
    /// 隐藏装备详细窗口
    /// </summary>
    public void HidePanel()
    {
        if (Panel != null)
        {
            Panel.SetActive(false);
        }

        isVisible = false;
        currentEquipment = null;
    }

    private void UpdateContent(Equipment currentEquipment)
    {
        if (!isVisible || currentEquipment == null)
        {
            return;
        }

        if (NameText != null)
        {
            NameText.text = currentEquipment.uiname;
        }

        if (descriptionText != null)
        {
            descriptionText.text = currentEquipment.description;
        }

        if (qualityText != null)
        {
            if (currentEquipment.id == 1)
            {
                qualityText.text = "普通装备";

                qualityText.color = Color.white;
            }
            else if (currentEquipment.id == 2)
            {
                qualityText.text = "高端装备";

                qualityText.color = new Color32(0, 150, 255, 255);
            }
            else if (currentEquipment.id == 3)
            {
                qualityText.text = "超级装备";

                qualityText.color = new Color32(255, 190, 0, 255);
            }
            else if (currentEquipment.id == 4)
            {
                qualityText.text = "功能物品";

                qualityText.color = new Color32(145, 255, 0, 255);
            }
            else if (currentEquipment.id == 5)
            {
                qualityText.text = "特殊装备";

                qualityText.color = new Color32(0, 255, 255, 255);
            }
        }
        if(image != null)
        {
            image.sprite = currentEquipment.icon;
        }
    }

    /// <summary>
    /// 检查浮动窗口是否可见
    /// </summary>
    /// <returns>是否可见</returns>
    public bool IsVisible()
    {
        return isVisible;
    }

    /// <summary>
    /// 获取当前显示的装备
    /// </summary>
    public Equipment GetCurrentChessType()
    {
        return currentEquipment;
    }
}