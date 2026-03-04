using UnityEngine;
using System.Collections;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "DefaultEquipment", menuName = "AutoChess/Equipment", order = 2)]
public class Equipment : ScriptableObject
{
    public int id; //1--普通装备；2--高端装备；3--超级装备；4--功能物品；5--羁绊物品、装备等
    public string uiname;
    public string description;
    public Sprite icon;

    /// <summary>
    /// 是否只能装备一件
    /// </summary>
    public bool isUnique = true;
}
