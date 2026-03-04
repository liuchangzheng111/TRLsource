/// <summary>
/// 属性类型枚举 - 定义所有可修改的属性类型
/// </summary>
public enum StatType
{
    // 生命值
    MaxHealth,              // 最大生命值
    CurrentHealth,          // 当前生命值（通常不直接修改，由HealthSystem管理）
    
    // 攻击力
    PhysicalAttack,         // 物理攻击力
    MagicPower,             // 魔法强度
    
    // 防御力
    PhysicalArmor,          // 物理护甲
    MagicResist,            // 魔法抗性
    Reduction,              // 伤害减免（0-1）
    
    // 速度与范围
    AttackSpeed,            // 攻击速度（每秒攻击次数）
    MoveSpeed,              // 移动速度
    AttackRange,            // 攻击范围
    
    // 法力值
    MaxMana,                // 最大法力值
    StartingMana,           // 初始法力值
    
    // 暴击和增幅
    CriticalChance,         // 暴击几率（0-1）
    CriticalMultiplier,     // 暴击倍率
    AmplificationMultiplier, // 伤害增幅
    
    // 吸血
    BloodSuckingMultiplier  // 吸血倍率（0-1）
}
