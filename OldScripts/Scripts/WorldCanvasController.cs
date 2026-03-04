using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 辅助类，用于在 WorldSpace 中显示 HealthBar 和 FloatingText Canvas UI
/// </summary>
public class WorldCanvasController : MonoBehaviour
{
    public GameObject worldCanvas;
    public GameObject floatingTextPrefab;
    public GameObject healthBarPrefab;

    /// <summary>
    /// 用于创建新的浮动文本
    /// </summary>
    /// <param name="position"></param>
    /// <param name="v"></param>
    public void AddDamageText(Vector3 position, float v, DamageType damageType, bool isCritical)
    {
        GameObject go = Instantiate(floatingTextPrefab);
        go.transform.SetParent(worldCanvas.transform);
       
        go.GetComponent<FloatingText>().Init(position, v, damageType, isCritical);
    }

    /// <summary>
    /// 用于创建新的 HealthBar
    /// </summary>
    /// <param name="position"></param>
    /// <param name="v"></param>
    public HealthBar AddHealthBar(GameObject ChessGO, int teamID)
    {
        GameObject go = Instantiate(healthBarPrefab);
        go.transform.SetParent(worldCanvas.transform);

        go.GetComponent<HealthBar>().Init(ChessGO, teamID);

        return go.GetComponent<HealthBar>();
    }
}
