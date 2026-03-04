using UnityEngine;

/// <summary>
/// 玩家等级配置数据
/// </summary>
[System.Serializable]
public class LevelConfig
{
    public int level;
    public int experienceRequired;  // 升级所需总经验值
    public int populationLimit;     // 该等级的人口上限
}

/// <summary>
/// 玩家等级和经验系统
/// </summary>
public class PlayerLevelSystem
{
    private LevelConfig[] _levelConfigs;
    private int _currentLevel = 1;
    private int _currentExperience = 0;
    
    public int CurrentLevel => _currentLevel;
    public int CurrentExperience => _currentExperience;
    public int MaxLevel => _levelConfigs != null ? _levelConfigs.Length : 10;
    
    /// <summary>
    /// 获取当前等级的人口上限
    /// </summary>
    public int GetPopulationLimit()
    {
        if (_levelConfigs == null || _currentLevel < 1 || _currentLevel > _levelConfigs.Length)
        {
            return _currentLevel; 
        }
        return _levelConfigs[_currentLevel - 1].populationLimit;
    }
    
    /// <summary>
    /// 获取升级所需经验值（从当前等级到下一级）
    /// </summary>
    public int GetExperienceRequiredForNextLevel()
    {
        if (_currentLevel >= MaxLevel) return 0;
        
        int nextLevelExp = GetRequiredExperienceForLevel(_currentLevel + 1);
        int currentLevelExp = GetRequiredExperienceForLevel(_currentLevel);
        
        return nextLevelExp - currentLevelExp;
    }
    
    /// <summary>
    /// 获取当前等级已获得的经验值（从当前等级开始计算）
    /// </summary>
    public int GetExperienceInCurrentLevel()
    {
        int currentLevelExp = GetRequiredExperienceForLevel(_currentLevel);
        return _currentExperience - currentLevelExp;
    }
    
    /// <summary>
    /// 添加经验值
    /// </summary>
    public bool AddExperience(int amount, out bool leveledUp)
    {
        leveledUp = false;
        
        if (_currentLevel >= MaxLevel)
        {
            return false; // 已达到最高等级
        }
        
        _currentExperience += amount;
        
        // 检查是否升级
        while (_currentLevel < MaxLevel)
        {
            int requiredExp = GetRequiredExperienceForLevel(_currentLevel + 1);
            if (_currentExperience >= requiredExp)
            {
                _currentLevel++;
                leveledUp = true;
            }
            else
            {
                break;
            }
        }
        
        return true;
    }
    
    /// <summary>
    /// 获取指定等级所需的总经验值
    /// </summary>
    private int GetRequiredExperienceForLevel(int level)
    {
        if (_levelConfigs == null || level < 1 || level > _levelConfigs.Length)
        {
            // 默认经验值计算
            int totalExp = 0;
            for (int i = 2; i <= level; i++)
            {
                totalExp += (i - 1) * 4;
            }
            return totalExp;
        }
        return _levelConfigs[level - 1].experienceRequired;
    }
    
    /// <summary>
    /// 初始化等级配置（使用默认配置或自定义配置）
    /// </summary>
    public void Initialize(LevelConfig[] customConfigs = null)
    {
        if (customConfigs != null && customConfigs.Length > 0)
        {
            _levelConfigs = customConfigs;
        }
        else
        {
            // 使用默认配置
            _levelConfigs = CreateDefaultLevelConfigs();
        }
        
        _currentLevel = 1;
        _currentExperience = 0;
    }
    
    /// <summary>
    /// 创建默认等级配置
    /// </summary>
    private LevelConfig[] CreateDefaultLevelConfigs()
    {
        LevelConfig[] configs = new LevelConfig[10];
        int totalExp = 0;
        
        for (int i = 0; i < 10; i++)
        {
            configs[i] = new LevelConfig
            {
                level = i + 1,
                experienceRequired = totalExp,
                populationLimit = i
            };
            
            // 计算下一级所需经验（当前等级 * 4）
            // 等级1->2需要4经验，等级2->3需要8经验，等级3->4需要12经验...
            if (i < 9)
            {
                totalExp += (i + 1) * 4;
            }
        }
        
        return configs;
    }
}

