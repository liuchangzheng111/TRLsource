using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "DefaultDebuff", menuName = "AutoChess/Debuff", order = 2)]
public class Debuff : ScriptableObject
{
    public Sprite icon;

    public string uiname;

    public string EffectDescription;

    public float Duration;
}



