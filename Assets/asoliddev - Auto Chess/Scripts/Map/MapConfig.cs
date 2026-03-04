using UnityEngine;

/// <summary>
/// 地图配置数据 - 使用ScriptableObject配置地图参数
/// </summary>
[CreateAssetMenu(fileName = "MapConfig", menuName = "AutoChess/Map Config")]
public class MapConfig : ScriptableObject
{
    [Header("战斗场地配置")]
    [Tooltip("六边形地图X轴大小")]
    public int hexMapSizeX = 7;
    
    [Tooltip("六边形地图Z轴大小")]
    public int hexMapSizeZ = 8;
    
    [Header("备战席配置")]
    [Tooltip("备战席大小")]
    public int inventorySize = 9;
    
    [Header("网格间距配置")]
    [Tooltip("备战席网格X轴间距")]
    public float inventoryGridSpacing = 2.5f;
    
    [Tooltip("六边形网格X轴间距")]
    public float hexGridSpacingX = 3f;
    
    [Tooltip("六边形网格Z轴间距")]
    public float hexGridSpacingZ = 2.5f;
    
    [Tooltip("六边形网格行偏移量")]
    public float hexRowOffset = 1.5f;
    
    [Header("触发器配置")]
    [Tooltip("备战席触发器大小")]
    public Vector3 inventoryTriggerSize = new Vector3(2f, 0.5f, 2f);
    
    [Tooltip("六边形触发器半径")]
    public float hexTriggerRadius = 1.4f;
    
    [Header("指示器配置")]
    [Tooltip("指示器默认颜色")]
    public Color indicatorDefaultColor = new Color(1f, 1f, 1f, 0.3f);
    
    [Tooltip("指示器激活颜色")]
    public Color indicatorActiveColor = new Color(0f, 1f, 0f, 0.5f);
}

