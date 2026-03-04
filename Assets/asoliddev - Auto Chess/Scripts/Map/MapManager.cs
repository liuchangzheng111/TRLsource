using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 地图管理器 - 管理地图网格、指示器和触发器
/// </summary>
public class MapManager : MonoBehaviour
{
    private static MapManager _instance;
    public static MapManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindObjectOfType<MapManager>();
                if (_instance == null)
                {
                    GameObject go = new GameObject("MapManager");
                    _instance = go.AddComponent<MapManager>();
                }
            }
            return _instance;
        }
    }
    
    [Header("地图配置")]
    [SerializeField] private MapConfig _mapConfig;
    
    [Header("起始位置")]
    [SerializeField] private Transform _playerInventoryStartPosition;
    [SerializeField] private Transform _enemyInventoryStartPosition;
    [SerializeField] private Transform _battleFieldStartPosition;
    
    [Header("指示器预制体")]
    [SerializeField] private GameObject _squareIndicatorPrefab;
    [SerializeField] private GameObject _hexIndicatorPrefab;
    
    [Header("调试")]
    [SerializeField] private bool _showIndicators = false;
    
    // 网格位置数组
    private Vector3[] _playerInventoryPositions;
    private Vector3[] _enemyInventoryPositions;
    private Vector3[,] _battleFieldPositions;
    
    // 指示器数组
    private GameObject[] _playerInventoryIndicators;
    private GameObject[] _enemyInventoryIndicators;
    private GameObject[,] _battleFieldIndicators;
    
    // 触发器数组
    private GridTrigger[] _playerInventoryTriggers;
    private GridTrigger[,] _battleFieldTriggers;
    
    // 容器
    private GameObject _indicatorContainer;
    private GameObject _triggerContainer;
    
    // 射线检测平面
    private Plane _groundPlane;
    
    // 属性
    public MapConfig Config => _mapConfig;
    public int HexMapSizeX => _mapConfig != null ? _mapConfig.hexMapSizeX : 7;
    public int HexMapSizeZ => _mapConfig != null ? _mapConfig.hexMapSizeZ : 8;
    public int InventorySize => _mapConfig != null ? _mapConfig.inventorySize : 9;
    
    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }
        _instance = this;
        
        InitializeMap();
    }
    
    private void Start()
    {
        // 通知其他系统地图已准备就绪
        EventSystem.Instance.Publish(GameEventType.UIUpdate, "MapReady");
    }
    
    /// <summary>
    /// 初始化地图
    /// </summary>
    private void InitializeMap()
    {
        if (_mapConfig == null)
        {
            Debug.LogWarning("MapConfig is not assigned! Using default values.");
            _mapConfig = ScriptableObject.CreateInstance<MapConfig>();
        }
        
        _groundPlane = new Plane(Vector3.up, Vector3.zero);
        
        CreateGridPositions();
        CreateIndicators();
        CreateTriggers();
        
        SetIndicatorsVisible(_showIndicators);
    }
    
    /// <summary>
    /// 创建所有网格位置
    /// </summary>
    private void CreateGridPositions()
    {
        // 初始化位置数组
        _playerInventoryPositions = new Vector3[InventorySize];
        _enemyInventoryPositions = new Vector3[InventorySize];
        _battleFieldPositions = new Vector3[HexMapSizeX, HexMapSizeZ];
        
        // 生成玩家备战席位置
        if (_playerInventoryStartPosition != null)
        {
            for (int i = 0; i < InventorySize; i++)
            {
                float offsetX = i * -_mapConfig.inventoryGridSpacing;
                Vector3 position = GetGroundHitPoint(
                    _playerInventoryStartPosition.position + new Vector3(offsetX, 0, 0)
                );
                _playerInventoryPositions[i] = position;
            }
        }
        
        // 生成敌方备战席位置
        if (_enemyInventoryStartPosition != null)
        {
            for (int i = 0; i < InventorySize; i++)
            {
                float offsetX = i * -_mapConfig.inventoryGridSpacing;
                Vector3 position = GetGroundHitPoint(
                    _enemyInventoryStartPosition.position + new Vector3(offsetX, 0, 0)
                );
                _enemyInventoryPositions[i] = position;
            }
        }
        
        // 生成战斗场地位置（六边形网格）
        if (_battleFieldStartPosition != null)
        {
            for (int x = 0; x < HexMapSizeX; x++)
            {
                for (int z = 0; z < HexMapSizeZ; z++)
                {
                    // 计算偶数行或奇数行的偏移
                    int rowOffset = z % 2;
                    
                    // 计算位置偏移
                    float offsetX = x * -_mapConfig.hexGridSpacingX + rowOffset * _mapConfig.hexRowOffset;
                    float offsetZ = z * -_mapConfig.hexGridSpacingZ;
                    
                    Vector3 position = GetGroundHitPoint(
                        _battleFieldStartPosition.position + new Vector3(offsetX, 0, offsetZ)
                    );
                    
                    _battleFieldPositions[x, z] = position;
                }
            }
        }
    }
    
    /// <summary>
    /// 创建所有指示器
    /// </summary>
    private void CreateIndicators()
    {
        // 创建指示器容器
        _indicatorContainer = new GameObject("IndicatorContainer");
        _indicatorContainer.transform.SetParent(transform);
        
        // 初始化指示器数组
        _playerInventoryIndicators = new GameObject[InventorySize];
        _enemyInventoryIndicators = new GameObject[InventorySize];
        _battleFieldIndicators = new GameObject[HexMapSizeX, HexMapSizeZ];
        
        // 创建玩家备战席指示器
        if (_squareIndicatorPrefab != null)
        {
            for (int i = 0; i < InventorySize; i++)
            {
                GameObject indicator = Instantiate(_squareIndicatorPrefab, _indicatorContainer.transform);
                indicator.transform.position = _playerInventoryPositions[i];
                indicator.name = $"PlayerInventoryIndicator_{i}";
                _playerInventoryIndicators[i] = indicator;
            }
        }
        
        // 创建战斗场地指示器（只创建玩家一侧，即前一半）
        if (_hexIndicatorPrefab != null)
        {
            for (int x = 0; x < HexMapSizeX; x++)
            {
                for (int z = 0; z < HexMapSizeZ / 2; z++)
                {
                    GameObject indicator = Instantiate(_hexIndicatorPrefab, _indicatorContainer.transform);
                    indicator.transform.position = _battleFieldPositions[x, z];
                    indicator.name = $"BattleFieldIndicator_{x}_{z}";
                    _battleFieldIndicators[x, z] = indicator;
                }
            }
        }

        ResetIndicatorsColor();
    }
    
    /// <summary>
    /// 创建所有触发器
    /// </summary>
    private void CreateTriggers()
    {
        // 创建触发器容器
        _triggerContainer = new GameObject("TriggerContainer");
        _triggerContainer.transform.SetParent(transform);
        
        // 初始化触发器数组
        _playerInventoryTriggers = new GridTrigger[InventorySize];
        _battleFieldTriggers = new GridTrigger[HexMapSizeX, HexMapSizeZ];
        
        // 创建玩家备战席触发器
        for (int i = 0; i < InventorySize; i++)
        {
            GameObject triggerGO = CreateBoxTrigger(GridType.PlayerInventory, i);
            triggerGO.transform.SetParent(_triggerContainer.transform);
            triggerGO.transform.position = _playerInventoryPositions[i];
            triggerGO.name = $"PlayerInventoryTrigger_{i}";
            _playerInventoryTriggers[i] = triggerGO.GetComponent<GridTrigger>();
        }
        
        // 创建战斗场地触发器（只创建玩家一侧）
        for (int x = 0; x < HexMapSizeX; x++)
        {
            for (int z = 0; z < HexMapSizeZ / 2; z++)
            {
                GameObject triggerGO = CreateSphereTrigger(GridType.BattleField, x, z);
                triggerGO.transform.SetParent(_triggerContainer.transform);
                triggerGO.transform.position = _battleFieldPositions[x, z];
                triggerGO.name = $"BattleFieldTrigger_{x}_{z}";
                _battleFieldTriggers[x, z] = triggerGO.GetComponent<GridTrigger>();
            }
        }
    }
    
    /// <summary>
    /// 创建盒子触发器（用于备战席）
    /// </summary>
    private GameObject CreateBoxTrigger(GridType gridType, int gridX)
    {
        GameObject triggerGO = new GameObject();
        BoxCollider collider = triggerGO.AddComponent<BoxCollider>();
        collider.size = _mapConfig.inventoryTriggerSize;
        collider.isTrigger = true;
        
        GridTrigger trigger = triggerGO.AddComponent<GridTrigger>();
        trigger.Initialize(gridType, gridX);
        
        // 设置触发器图层
        triggerGO.layer = LayerMask.NameToLayer("Triggers");
        
        return triggerGO;
    }
    
    /// <summary>
    /// 创建球体触发器（用于六边形战斗场地）
    /// </summary>
    private GameObject CreateSphereTrigger(GridType gridType, int gridX, int gridZ)
    {
        GameObject triggerGO = new GameObject();
        SphereCollider collider = triggerGO.AddComponent<SphereCollider>();
        collider.radius = _mapConfig.hexTriggerRadius;
        collider.isTrigger = true;
        
        GridTrigger trigger = triggerGO.AddComponent<GridTrigger>();
        trigger.Initialize(gridType, gridX, gridZ);
        
        // 设置触发器图层
        triggerGO.layer = LayerMask.NameToLayer("Triggers");
        
        return triggerGO;
    }
    
    /// <summary>
    /// 获取地面碰撞点（使用射线检测）
    /// </summary>
    private Vector3 GetGroundHitPoint(Vector3 position)
    {
        Vector3 rayOrigin = position + Vector3.up * 10f;
        RaycastHit hit;
        
        if (Physics.Raycast(rayOrigin, Vector3.down, out hit, 15f))
        {
            return hit.point;
        }
        
        return position;
    }
    
    #region 公共接口
    
    /// <summary>
    /// 获取玩家备战席位置
    /// </summary>
    public Vector3 GetPlayerInventoryPosition(int index)
    {
        if (index >= 0 && index < InventorySize)
        {
            return _playerInventoryPositions[index];
        }
        return Vector3.zero;
    }
    
    /// <summary>
    /// 获取敌方备战席位置
    /// </summary>
    public Vector3 GetEnemyInventoryPosition(int index)
    {
        if (index >= 0 && index < InventorySize)
        {
            return _enemyInventoryPositions[index];
        }
        return Vector3.zero;
    }
    
    /// <summary>
    /// 获取战斗场地位置
    /// </summary>
    public Vector3 GetBattleFieldPosition(int x, int z)
    {
        if (x >= 0 && x < HexMapSizeX && z >= 0 && z < HexMapSizeZ)
        {
            return _battleFieldPositions[x, z];
        }
        return Vector3.zero;
    }
    
    /// <summary>
    /// 获取战斗场地位置（使用Vector2Int）
    /// </summary>
    public Vector3 GetBattleFieldPosition(Vector2Int gridPos)
    {
        return GetBattleFieldPosition(gridPos.x, gridPos.y);
    }
    
    /// <summary>
    /// 检查战斗场地位置是否有效
    /// </summary>
    public bool IsValidBattleFieldPosition(int x, int z)
    {
        return x >= 0 && x < HexMapSizeX && z >= 0 && z < HexMapSizeZ;
    }
    
    /// <summary>
    /// 检查战斗场地位置是否有效（使用Vector2Int）
    /// </summary>
    public bool IsValidBattleFieldPosition(Vector2Int gridPos)
    {
        return IsValidBattleFieldPosition(gridPos.x, gridPos.y);
    }
    
    /// <summary>
    /// 获取玩家一侧的战斗场地位置（z < HexMapSizeZ / 2）
    /// </summary>
    public List<Vector2Int> GetPlayerSideBattleFieldPositions()
    {
        List<Vector2Int> positions = new List<Vector2Int>();
        int halfZ = HexMapSizeZ / 2;
        
        for (int x = 0; x < HexMapSizeX; x++)
        {
            for (int z = 0; z < halfZ; z++)
            {
                positions.Add(new Vector2Int(x, z));
            }
        }
        
        return positions;
    }
    
    /// <summary>
    /// 获取敌方一侧的战斗场地位置（z >= HexMapSizeZ / 2）
    /// </summary>
    public List<Vector2Int> GetEnemySideBattleFieldPositions()
    {
        List<Vector2Int> positions = new List<Vector2Int>();
        int halfZ = HexMapSizeZ / 2;
        
        for (int x = 0; x < HexMapSizeX; x++)
        {
            for (int z = halfZ; z < HexMapSizeZ; z++)
            {
                positions.Add(new Vector2Int(x, z));
            }
        }
        
        return positions;
    }
    
    /// <summary>
    /// 显示/隐藏指示器
    /// </summary>
    public void SetIndicatorsVisible(bool visible)
    {
        if (_indicatorContainer != null)
        {
            _indicatorContainer.SetActive(visible);
        }
        _showIndicators = visible;
    }
    
    /// <summary>
    /// 重置所有指示器颜色为默认颜色
    /// </summary>
    public void ResetIndicatorsColor()
    {
        if (_mapConfig == null) return;
        
        // 重置玩家备战席指示器
        for (int i = 0; i < InventorySize; i++)
        {
            if (_playerInventoryIndicators[i] != null)
            {
                var renderer = _playerInventoryIndicators[i].GetComponent<MeshRenderer>();
                if (renderer != null)
                {
                    renderer.material.color = _mapConfig.indicatorDefaultColor;
                }
            }
        }
        
        // 重置战斗场地指示器
        for (int x = 0; x < HexMapSizeX; x++)
        {
            for (int z = 0; z < HexMapSizeZ / 2; z++)
            {
                if (_battleFieldIndicators[x, z] != null)
                {
                    var renderer = _battleFieldIndicators[x, z].GetComponent<MeshRenderer>();
                    if (renderer != null)
                    {
                        renderer.material.color = _mapConfig.indicatorDefaultColor;
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// 根据触发器获取对应的指示器
    /// </summary>
    public GameObject GetIndicatorFromTrigger(GridTrigger trigger)
    {
        if (trigger == null) return null;
        
        switch (trigger.GridType)
        {
            case GridType.PlayerInventory:
                if (trigger.GridX >= 0 && trigger.GridX < InventorySize)
                {
                    return _playerInventoryIndicators[trigger.GridX];
                }
                break;
                
            case GridType.BattleField:
                if (trigger.GridX >= 0 && trigger.GridX < HexMapSizeX &&
                    trigger.GridZ >= 0 && trigger.GridZ < HexMapSizeZ)
                {
                    return _battleFieldIndicators[trigger.GridX, trigger.GridZ];
                }
                break;
        }
        
        return null;
    }
    
    /// <summary>
    /// 高亮显示指定位置的指示器
    /// </summary>
    public void HighlightIndicator(GridType gridType, int gridX, int gridZ = -1)
    {
        if (_mapConfig == null) return;
        
        GameObject indicator = null;
        
        switch (gridType)
        {
            case GridType.PlayerInventory:
                if (gridX >= 0 && gridX < InventorySize)
                {
                    indicator = _playerInventoryIndicators[gridX];
                }
                break;
                
            case GridType.BattleField:
                if (gridX >= 0 && gridX < HexMapSizeX &&
                    gridZ >= 0 && gridZ < HexMapSizeZ)
                {
                    indicator = _battleFieldIndicators[gridX, gridZ];
                }
                break;
        }
        
        if (indicator != null)
        {
            var renderer = indicator.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.material.color = _mapConfig.indicatorActiveColor;
            }
        }
    }
    
    #endregion
}

