using UnityEngine;

/// <summary>
/// 网格触发器组件 - 用于识别地图上玩家交互的网格
/// </summary>
public class GridTrigger : MonoBehaviour
{
    [Header("网格信息")]
    [SerializeField] private GridType _gridType = GridType.BattleField;
    [SerializeField] private int _gridX = -1;
    [SerializeField] private int _gridZ = -1;
    
    public GridType GridType => _gridType;
    public int GridX => _gridX;
    public int GridZ => _gridZ;
    public Vector2Int GridPosition => new Vector2Int(_gridX, _gridZ);
    
    /// <summary>
    /// 初始化网格触发器
    /// </summary>
    public void Initialize(GridType gridType, int gridX, int gridZ = -1)
    {
        _gridType = gridType;
        _gridX = gridX;
        _gridZ = gridZ;
    }
    
    private void OnTriggerEnter(Collider other)
    {
        // TODO: 处理触发器进入事件
        // 可以用于高亮显示可放置位置
    }
    
    private void OnTriggerExit(Collider other)
    {
        // TODO: 处理触发器离开事件
    }
}

