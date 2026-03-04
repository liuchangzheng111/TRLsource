using UnityEngine;

/// <summary>
/// 玩家等级配置资源 - 使用ScriptableObject在编辑器中配置等级数据
/// </summary>
[CreateAssetMenu(fileName = "PlayerLevelConfig", menuName = "AutoChess/Player Level Config")]
public class PlayerLevelConfig : ScriptableObject
{
    [Header("等级配置列表")]
    [Tooltip("总共等级数")]
    public int level = 10;

    [Tooltip("每个等级对应的配置数据")]
    [SerializeField] private LevelConfig[] _levelConfigs;

    public LevelConfig[] LevelConfigs => _levelConfigs;

    /// <summary>
    /// 获取指定等级的配置
    /// </summary>
    public LevelConfig GetLevelConfig(int level)
    {
        if (level < 1 || level > _levelConfigs.Length)
            return null;
        
        return _levelConfigs[level - 1];
    }
    
    /// <summary>
    /// 验证配置数据
    /// </summary>
    private void OnValidate()
    {
        // 确保配置数组不为空
        if (_levelConfigs == null || _levelConfigs.Length == 0)
        {
            _levelConfigs = new LevelConfig[10];
        }
        
        // 初始化并验证每个等级配置
        for (int i = 0; i < _levelConfigs.Length; i++)
        {
            if (_levelConfigs[i] == null)
            {
                _levelConfigs[i] = new LevelConfig();
            }
            
            // 确保等级号正确
            _levelConfigs[i].level = i + 1;
            
            // 确保经验值递增
            if (i > 0 && _levelConfigs[i].experienceRequired < _levelConfigs[i - 1].experienceRequired)
            {
                Debug.LogWarning($"Level {i + 1} experience ({_levelConfigs[i].experienceRequired}) is less than previous level ({_levelConfigs[i - 1].experienceRequired}). This may cause issues.");
            }
        }
    }
    
    /// <summary>
    /// 创建默认配置（在编辑器中右键菜单使用）
    /// </summary>
    [ContextMenu("Generate Default Configs")]
    private void GenerateDefaultConfigs()
    {
        int totalExp = 0;
        
        for (int i = 0; i < _levelConfigs.Length; i++)
        {
            if (_levelConfigs[i] == null)
            {
                _levelConfigs[i] = new LevelConfig();
            }
            
            _levelConfigs[i].level = i + 1;
            _levelConfigs[i].experienceRequired = totalExp;
            _levelConfigs[i].populationLimit = i + 3; // 默认：等级1=3人口，等级2=4人口...
            
            // 计算下一级所需经验
            if (i < _levelConfigs.Length - 1)
            {
                totalExp += (i + 1) * 4; // 每级递增4经验
            }
        }
        
        Debug.Log("Default level configs generated!");
    }
}

