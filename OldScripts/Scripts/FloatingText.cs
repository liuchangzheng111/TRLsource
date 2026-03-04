using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum DamageType { Physical, Magical, Real };

/// <summary>
/// 显示棋子造成伤害的浮动文本
/// </summary>
public class FloatingText : MonoBehaviour
{
    private CanvasGroup canvasGroup;
    private Vector3 moveDirection;
    private float timer = 0;

    ///文本移动速度
    public float speed = 3;

    ///文本显示时间
    public float fadeOutTime = 1f;

    ///伤害类型
    public DamageType damageType;

    ///是否为暴击伤害
    public bool isCritical;

    void Start()
    {
        
    }

    void Update()
    {
        this.transform.position = this.transform.position + moveDirection * speed * Time.deltaTime;


        timer += Time.deltaTime;
        float fade = (fadeOutTime - timer) / fadeOutTime;

        canvasGroup.alpha = fade;

        if (fade <= 0)
            Destroy(this.gameObject);
    }
    /// <summary>
    /// 创建文本时调用
    /// </summary>
    /// <param name="startPosition"></param>
    /// <param name="v"></param>
    public void Init(Vector3 startPosition, float v, DamageType damageType, bool isCritical)
    {
        this.transform.position = startPosition;

        canvasGroup = this.GetComponent<CanvasGroup>();

        TextMeshProUGUI Text = this.GetComponent<TextMeshProUGUI>();

        Text.text = Mathf.Round(v).ToString();

        //不同伤害分配不同颜色
        switch (damageType)
        {
            case DamageType.Physical:
                Text.color = new Color32(234, 159, 73, 255);
                break;
            case DamageType.Magical:
                Text.color = new Color32(86, 143, 245, 255);
                break;
            case DamageType.Real:
                Text.color = new Color32(255, 255, 255, 255);
                break;
        }

        //暴击数字加粗且变大
        if (isCritical)
        {
            Text.fontStyle |= FontStyles.Bold;
            Text.fontSize = 60;
        }
        else
        {
            Text.fontStyle &= ~FontStyles.Bold;
            Text.fontSize = 25;
        }

        moveDirection = new Vector3(Random.Range(-0.5f, 0.5f), 1, Random.Range(-0.5f, 0.5f)).normalized;
    }
}
