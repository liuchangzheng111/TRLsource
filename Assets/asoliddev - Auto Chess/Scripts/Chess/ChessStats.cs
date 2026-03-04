using UnityEngine;

/// <summary>
/// 棋子运行时属性 - 可动态修改
/// </summary>
[System.Serializable]
public class ChessStats
{
    // 生命值
    public float MaxHealth { get; set; }                // 最大生命值
    public float CurrentHealth { get; set; }            // 当前生命值
    public float Shield { get; set; }                   // 护盾
    
    // 攻击力
    public float PhysicalAttack { get; set; }           // 物理攻击力
    public float MagicPower { get; set; }               // 法强

    // 防御力
    public float PhysicalArmor { get; set; }            // 物理护甲
    public float MagicResist { get; set; }              // 魔法抗性
    public float Reduction { get; set; }                // 伤害减免

    // 速度与范围
    public float AttackSpeed { get; set; }              // 攻击速度（每秒攻击次数）
    public float MoveSpeed { get; set; }                // 移动速度
    public float AttackRange { get; set; }              // 攻击范围
    
    // 法力值
    public float MaxMana { get; set; }                  // 最大法力值
    public float StartingMana { get; set; }             // 初始法力值
    public float CurrentMana { get; set; }              // 当前法力值
    
    // 暴击和增幅
    public float CriticalChance { get; set; }           // 暴击几率
    public float CriticalMultiplier { get; set; }       // 暴击倍率
    public float AmplificationMultiplier { get; set; }  // 伤害增幅
    
    // 吸血
    public float BloodSuckingMultiplier { get; set; }   // 吸血倍率
    
    // 职业
    //public Profession Profession { get; set; }  //TODO：职业系统
    
    public ChessStats(ChessData data)
    {
        UpdateFromData(data);
    }
    
    /// <summary>
    /// 从ChessData更新属性
    /// </summary>
    public void UpdateFromData(ChessData data)
    {
        if (data == null) return;
        
        MaxHealth = data.maxHealth;
        CurrentHealth = data.maxHealth; // 初始时当前生命值等于最大生命值
        PhysicalAttack = data.physicalAttack;
        MagicPower = data.magicPower;
        PhysicalArmor = data.physicalArmor;
        MagicResist = data.magicResist;
        Reduction = data.reduction;
        AttackSpeed = data.attackSpeed;
        MoveSpeed = data.moveSpeed;
        AttackRange = data.attackRange;
        MaxMana = data.maxMana;
        StartingMana = data.startingMana;
        CurrentMana = data.startingMana; // 初始时当前法力值等于初始法力值
        CriticalChance = data.criticalChance;
        CriticalMultiplier = data.criticalMultiplier;
        AmplificationMultiplier = data.amplificationMultiplier;
        BloodSuckingMultiplier = data.bloodSuckingMultiplier;
        // Profession 暂时不设置，等待职业系统实现
    }
    
    /// <summary>
    /// 应用星级倍数（视棋子而言，不同棋子星级倍数不同）
    /// </summary>
    public void ApplyStarMultiplier(float multiplier)
    {
        //TODO：实现星级倍数
    }
    
    /// <summary>
    /// 应用属性加成（来自各种来源，所以这里需要大型管理）
    /// </summary>
    public void ApplyChain()
    {
        //TODO：实现属性加成
    }
}

