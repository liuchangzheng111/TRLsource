using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 用于识别地图上玩家交互的辅助类
/// </summary>
public class TriggerInfo : MonoBehaviour
{
    ///网格类型, GRIDTYPE_OWN_INVENTORY = 0 GRIDTYPE_OPONENT_INVENTORY = 1 GRIDTYPE_HEXA_MAP = 2;
    public int gridType = -1;

    ///网格X坐标
    public int gridX = -1;

    ///网格Z坐标
    public int gridZ = -1;

}
