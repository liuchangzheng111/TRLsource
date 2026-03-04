using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 棋子的视觉效果
/// </summary>
public class Effect : MonoBehaviour
{
    public GameObject effectPrefab;

    /// How long the effect should last in secounds
    public float duration;
    private GameObject ChessGO;
    private GameObject effectGO;

    /// Update is called once per frame
    void Update()
    {
        duration -= Time.deltaTime;

        if (duration < 0)
            ChessGO.GetComponent<ChessController>().RemoveEffect(this);
    }

    /// <summary>
    ///  Called when effect is created the first time
    /// </summary>
    /// <param name="_effectPrefab"></param>
    /// <param name="_ChessGO"></param>
    /// <param name="_duration"></param>
    public void Init(GameObject _effectPrefab, GameObject _ChessGO, float _duration)
    {
        effectPrefab = _effectPrefab;
        duration = _duration;
        ChessGO = _ChessGO;

        effectGO = Instantiate(effectPrefab);
        effectGO.transform.SetParent(ChessGO.transform);
        effectGO.transform.localPosition = Vector3.zero;
    }

    /// <summary>
    /// Called when the effect expired
    /// </summary>
    public void Remove()
    {
        Destroy(effectGO);
        Destroy(this);
    }
}
