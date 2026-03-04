

using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;

public class DebuffUI : MonoBehaviour
{
    public GameObject Panel;
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI timeText;

    private bool isVisible = false;
    private DebuffType currentDebuff;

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
        //更新时间
        UpdateTime(currentDebuff);
    }
    
    
    /// <summary>
    /// 显示Debuff窗口
    /// </summary>
    /// <param name="debuff"></param>
    public void ShowPanel(DebuffType debuff)
    {
        if (Panel == null || debuff == null)
        {
            return;
        }

        currentDebuff = debuff;

       

        //显示浮动窗口
        Panel.SetActive(true);
        isVisible = true; 
        
        //更新内容
        UpdateContent(currentDebuff);
    }

    /// <summary>
    /// 隐藏Debuff窗口
    /// </summary>
    public void HidePanel()
    {
        if (Panel != null)
        {
            Panel.SetActive(false);
        }

        isVisible = false;
        currentDebuff = null;
    }

    private void UpdateContent(DebuffType debuff)
    {
        if (!isVisible || debuff == null)
        {
            return;
        }

        if (titleText != null)
        {
            titleText.text = debuff.debuff.uiname;
        }

        if (descriptionText != null)
        {
            descriptionText.text = debuff.debuff.EffectDescription;
        }

        if (timeText != null)
        {
            timeText.text = "剩余时间：" + ((int)debuff.remainingTime).ToString() + "s";
        }

        if (debuff.remainingTime <= 0)
        {
            HidePanel();
        }
    }

    private void UpdateTime(DebuffType debuff)
    {
        if (timeText != null)
        {
            timeText.text = "剩余时间：" + ((int)debuff.remainingTime).ToString() + "s";
        }

        if (debuff.remainingTime <= 0)
        {
            HidePanel();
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
    /// 获取当前显示的Debuff类型
    /// </summary>
    public DebuffType GetCurrentChessType()
    {
        return currentDebuff;
    }
}