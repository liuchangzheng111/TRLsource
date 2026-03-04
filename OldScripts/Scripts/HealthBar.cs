using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 显示生命值条
/// </summary>
public class HealthBar : MonoBehaviour
{
    private GameObject ChessGO;
    private ChessController ChessController;
    public Image fillImage;
    public Image ShieldFill;
    public Image ShieldBarBackground;
    public Image ManaFill;

    public GameObject equipped1;
    public GameObject equipped2;
    public GameObject equipped3;

    private CanvasGroup canvasGroup;

    private EquipmentUI equipmentUI;

    void Start()
    {
        canvasGroup = this.GetComponent<CanvasGroup>();


    }

    void Update()
    {
        if (ChessGO != null)
        {
            this.transform.position = ChessGO.transform.position + new Vector3(0, 1.5f + 1.5f * ChessGO.transform.localScale.x, 0);
            fillImage.fillAmount = ChessController.currentHealth / ChessController.maxHealth;

            if (ChessController.currentHealth <= 0)
                canvasGroup.alpha = 0;
            else
                canvasGroup.alpha = 1;

            //更新护盾显示
            UpdateShieldBar();

            //更新法力显示
            UpdateManaBar();
        }
        else
        {
            Destroy(this.gameObject);
        }


    }

    /// <summary>
    /// 棋子被创造时调用
    /// </summary>
    /// <param name="_ChessGO"></param>
    public void Init(GameObject _ChessGO, int teamID)
    {
        ChessGO = _ChessGO;
        ChessController = ChessGO.GetComponent<ChessController>();

        equipmentUI = ChessController.GetChessDetailUI().equipmentUI;

        //我方
        if (teamID == 0)
        {
            fillImage.color = Color.green;
        }
        //敌方
        else
        {
            fillImage.color = Color.red;
        }


        equipped1.SetActive(false);
        equipped2.SetActive(false);
        equipped3.SetActive(false);
    }

    /// <summary>
    /// 更新护盾显示
    /// </summary>
    private void UpdateShieldBar()
    {
        if (ChessController != null && ChessController.ChessShield != null)
        {
            if (ChessController.ChessShield.TotalCurrentShield <= 0)
            {
                ShieldFill.GetComponent<Image>().color = new Color32(255, 255, 255, 0);
                ShieldBarBackground.GetComponent<Image>().color = new Color32(255, 255, 255, 0);
                ShieldFill.fillAmount = 0;
            }
            else
            {
                ShieldFill.GetComponent<Image>().color = new Color32(150, 200, 255, 255);
                ShieldBarBackground.GetComponent<Image>().color = new Color32(70, 70, 70, 198);
                ShieldFill.fillAmount = ChessController.ChessShield.TotalCurrentShield / ChessController.ChessShield.TotalMaxShield;
            }
        }
    }

    /// <summary>
    /// 更新法力显示
    /// </summary>
    private void UpdateManaBar()
    {
        if (ChessController != null && ChessController.manaSystem != null)
        {
            ManaFill.fillAmount = ((float)ChessController.manaSystem.currentMana) / ((float)ChessController.manaSystem.maxMana);
        }
    }

    public void UpdateEquipmentBar()
    {
        if (ChessController == null) return;

        var equippedItems = ChessController.equipmentManager.equippedItems;
        var equipmentSlots = new[] { equipped1, equipped2, equipped3 };

        //先隐藏所有槽位
        foreach (var slot in equipmentSlots)
        {
            slot.SetActive(false);
            var draggable = slot.GetComponentInChildren<DraggableItem>();
            if (draggable != null) Destroy(draggable);
        }

        //显示并更新有装备的槽位
        for (int i = 0; i < equippedItems.Count && i < equipmentSlots.Length; i++)
        {
            equipmentSlots[i].SetActive(true);
            equipmentUI.UpdateEquipmentUI(equipmentSlots[i], equippedItems[i]);
        }
    }
}