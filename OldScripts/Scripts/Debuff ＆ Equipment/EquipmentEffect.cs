

using System.Linq;
using UnityEngine;

public class EquipmentEffect : MonoBehaviour
{
    public EquipmentLibrary equipmentLibrary;

    public GamePlayController playController;

    private ChessController currentChess;

    /// <summary>
    /// 为指定棋子应用其已装备的所有装备效果
    /// </summary>
    /// <param name="equipment"></param>
    public void ApplyEquipmentEffects(ChessController ChessController)
    {
        currentChess = ChessController;

        //常规装备
        int count = ChessController.equipmentManager.equippedItems.Count;

        if (count == 1)
        {
            SortEquipmentEffects(ChessController.equipmentManager.equippedItems[0]);
        }
        else if (count == 2)
        {
            SortEquipmentEffects(ChessController.equipmentManager.equippedItems[0]);
            SortEquipmentEffects(ChessController.equipmentManager.equippedItems[1]);
        }
        else if (count == 3)
        {
            SortEquipmentEffects(ChessController.equipmentManager.equippedItems[0]);
            SortEquipmentEffects(ChessController.equipmentManager.equippedItems[1]);
            SortEquipmentEffects(ChessController.equipmentManager.equippedItems[2]);
        }

        //不占空间的装备
        foreach(var item in ChessController.equipmentManager.Space_savingEquipments)
        {
            SortEquipmentEffects(item);
        }
    }

    /// <summary>
    /// 根据装备ID分类，调用对应等级装备的效果处理方法
    /// </summary>
    /// <param name="equipment"></param>
    public void SortEquipmentEffects(Equipment equipment)
    {
        if (equipment.id == 1)
        {
            ApplyNormalEffects(equipment);
        }
        else if (equipment.id == 2)
        {
            ApplyHigh_endEffects(equipment);
        }
        else if (equipment.id == 3)
        {
            ApplySuperEffects(equipment);
        }
        else if (equipment.id == 5)
        {
            ApplyRestsEffects(equipment);
        }
    }

    /// <summary>
    /// 处理普通装备的效果应用，根据装备名称匹配对应的效果方法
    /// </summary>
    /// <param name="equipment">普通装备实例</param>
    public void ApplyNormalEffects(Equipment equipment)
    {
        switch (equipment.uiname)
        {
            case "金属带扣": Aglet(); break;
            case "幸运马掌": LuckyHorseshoe(); break;
            case "再生手环": BandOfRegeneration(); break;
            case "星力手环": BandOfStarpower(); break;
            case "泰坦手套": TitanGlove(); break;
            case "暖手宝": HandWarmer(); break;
            case "魔法箭袋": MagicQuiver(); break;
            case "岩浆石": MagmaStone(); break;
            case "黑曜石玫瑰": ObsidianRose(); break;
            case "恐慌项链": PanicNecklace(); break;
            case "腐香囊": PutridScent(); break;
            case "邪眼": Nazar(); break;
            case "维生素": Vitamins(); break;
            case "粘性绷带": AdhesiveBandage(); break;
            case "盔甲抛光剂": ArmorPolish(); break;
            case "扩音器": Megaphone(); break;
            case "蒙眼布": Blindfold(); break;
            case "牛黄": Bezoar(); break;
            case "三折地图": TrifoldMap(); break;
            case "袖珍镜": PocketMirror(); break;
            case "丛林玫瑰": JungleRose(); break;
            case "快走时钟": FastClock(); break;
            case "死灵卷轴": NecromanticScroll(); break;
            case "脚镣": Shackle(); break;
            case "飞毯": FlyingCarpet(); break;
            default: break;
        }
    }

    /// <summary>
    /// 处理高端装备的效果应用，根据装备名称匹配对应的效果方法
    /// </summary>
    /// <param name="equipment">高端装备实例</param>
    public void ApplyHigh_endEffects(Equipment equipment)
    {
        switch (equipment.uiname)
        {
            case "圣骑士护盾": PaladinsShield(); break;
            case "熔火骷髅头玫瑰": MoltenSkullRose(); break;
            case "血肉指关节": FleshKnuckles(); break;
            case "冰龟壳": FrozenTurtleShell(); break;
            case "石巨人之眼": EyeOfTheGolem(); break;
            case "十字项链": CrossNecklace(); break;
            case "月亮贝壳": MoonShell(); break;
            case "天界徽章": CelestialEmblem(); break;
            case "炫彩斗篷": ChromaticCloak(); break;
            case "复仇者徽章": AvengerEmblem(); break;
            case "鲨牙项链": SharkToothNecklace(); break;
            case "战士徽章": WarriorEmblem(); break;
            case "巫师徽章": SorcererEmblem(); break;
            case "射手徽章": RangerEmblem(); break;
            case "召唤师徽章": SummonerEmblem(); break;
            case "点金石": PhilosophersStone(); break;
            case "魔力再生手环": ManaRegenerationBand(); break;
            case "贪婪戒指": GreedyRing(); break;
            case "灵液瓶": FlaskOfIchor(); break;
            case "咒火瓶": FlaskOfCursedFlames(); break;
            case "蠕虫围巾": WormScarf(); break;
            case "混乱之脑": BrainOfConfusion(); break;
            case "黑曜石护盾": ObsidianShield(); break;
            case "气球束": BundleOfBalloons(); break;
            case "魔力花": ManaFlower(); break;
            default: break;
        }
    }

    /// <summary>
    /// 处理超级装备的效果应用，根据装备名称匹配对应的效果方法
    /// </summary>
    /// <param name="equipment">超级装备实例</param>
    public void ApplySuperEffects(Equipment equipment)
    {
        switch (equipment.uiname)
        {
            case "十字章护盾": AnkhShield(); break;
            case "狂战士手套": BerserkersGlove(); break;
            case "天界贝壳": CelestialShell(); break;
            case "毁灭者徽章": DestroyerEmblem(); break;
            case "烈火手套": FireGauntlet(); break;
            case "冰冻护盾": FrozenShield(); break;
            case "英雄护盾": HeroShield(); break;
            case "狙击镜": SniperScope(); break;
            case "星星面纱": StarVeil(); break;
            case "甲虫莎草纸": PapyrusScarab(); break;
            case "蜜蜂斗篷": BeeCloak(); break;
            case "宝藏磁铁": TreasureMagnet(); break;
            case "悠悠球袋": YoyoBag(); break;
            case "创造之手": HandOfCreation(); break;
            case "手机": CellPhone(); break;
            case "神话护身符": CharmOfMyths(); break;
            case "磁花": MagnetFlower(); break;
            case "天界手铐": CelestialCuffs(); break;
            case "孢子囊": SporeSac(); break;
            case "闪亮石": ShinyStone(); break;
            default: break;
        }
    }

    /// <summary>
    /// 处理特殊装备的效果应用，根据装备名称匹配对应的效果方法
    /// </summary>
    /// <param name="equipment">超级装备实例</param>
    public void ApplyRestsEffects(Equipment equipment)
    {
        switch (equipment.uiname)
        {
            case "自然之力": JunglePower(); break;
            default: break;
        }
    }

    #region 普通装备效果方法
    /// <summary>
    /// 金属带扣效果
    /// </summary>
    private void Aglet() 
    {
        currentChess.statsManager.AddModifier(StatType.MoveSpeed, new AdditiveModifier(0.2f, 60));
        currentChess.statsManager.AddModifier(StatType.AttackSpeed, new AdditiveModifier(0.2f, 60));
    }

    /// <summary>
    /// 粘性绷带效果
    /// </summary>
    private void AdhesiveBandage() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(10f, 60));
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.05f, 60));
    }

    /// <summary>
    /// 盔甲抛光剂效果
    /// </summary>
    private void ArmorPolish() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 再生手环效果
    /// </summary>
    private void BandOfRegeneration() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(300f, 60));
    }

    /// <summary>
    /// 星力手环效果
    /// </summary>
    private void BandOfStarpower() 
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(10f, 60));
        currentChess.manaSystem.AddMana(15);
        currentChess.manaSystem.manaRegenRate += 3;
    }

    /// <summary>
    /// 牛黄效果
    /// </summary>
    private void Bezoar() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(200f, 60));
    }

    /// <summary>
    /// 蒙眼布效果
    /// </summary>
    private void Blindfold() 
    {
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.05f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(5f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(5f, 60));
    }

    /// <summary>
    /// 快走时钟效果
    /// </summary>
    private void FastClock() 
    {
        currentChess.statsManager.AddModifier(StatType.CriticalDamage, new AdditiveModifier(0.3f, 60));
    }

    /// <summary>
    /// 飞毯效果
    /// </summary>
    private void FlyingCarpet() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(15f, 60));
    }

    /// <summary>
    /// 暖手宝效果
    /// </summary>
    private void HandWarmer() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(15f, 60));
    }

    /// <summary>
    /// 丛林玫瑰效果
    /// </summary>
    private void JungleRose() 
    {
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.15f, 60));
    }

    /// <summary>
    /// 幸运马掌效果
    /// </summary>
    private void LuckyHorseshoe()
    {
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.25f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(5f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(5f, 60));
        currentChess.skillManager.YesForCanCritical();
    }

    /// <summary>
    /// 魔法箭袋效果
    /// </summary>
    private void MagicQuiver() 
    {
        currentChess.statsManager.AddModifier(StatType.AttackRange, new AdditiveModifier(6f, 60));
        currentChess.statsManager.AddModifier(StatType.AttackSpeed, new AdditiveModifier(0.3f, 60));
        currentChess.manaSystem.AddMana(15);
    }

    /// <summary>
    /// 岩浆石效果
    /// </summary>
    private void MagmaStone() 
    {
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(0.05f, 60));
    }

    /// <summary>
    /// 扩音器效果
    /// </summary>
    private void Megaphone() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(10f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(10f, 60));
    }

    /// <summary>
    /// 邪眼效果
    /// </summary>
    private void Nazar() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(5f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(5f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(10f, 60));
    }

    /// <summary>
    /// 死灵卷轴效果
    /// </summary>
    private void NecromanticScroll() 
    {
        if (currentChess.Chess.career == Career.Summoner)
        {
            currentChess.summonMax += 1;
            currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(10f, 60));
        }
        else 
        {
            currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(30f, 60));
        }
    }

    /// <summary>
    /// 黑曜石玫瑰效果
    /// </summary>
    private void ObsidianRose() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(15f, 60));
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.08f, 60));
    }

    /// <summary>
    /// 恐慌项链效果
    /// </summary>
    private void PanicNecklace() 
    { 
        
    }

    /// <summary>
    /// 袖珍镜效果
    /// </summary>
    private void PocketMirror() 
    {
        currentChess.manaSystem.AddMana(30);
    }

    /// <summary>
    /// 腐香囊效果
    /// </summary>
    private void PutridScent() 
    {
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.1f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(10f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(10f, 60));
        currentChess.enmityValue -= 5;
    }

    /// <summary>
    /// 脚镣效果
    /// </summary>
    private void Shackle() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(25f, 60));
    }

    /// <summary>
    /// 泰坦手套效果
    /// </summary>
    private void TitanGlove() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(10f, 60));
    }

    /// <summary>
    /// 三折地图效果
    /// </summary>
    private void TrifoldMap() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(10f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(10f, 60));
    }

    /// <summary>
    /// 维生素效果
    /// </summary>
    private void Vitamins() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(100f, 60));
        currentChess.manaSystem.AddMana(10);
    }
    #endregion

    #region 高端装备效果方法
    /// <summary>
    /// 复仇者徽章效果
    /// </summary>
    private void AvengerEmblem() 
    {
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(0.10f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(15f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(15f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.1f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalDamage, new AdditiveModifier(0.2f, 60));
    }

    /// <summary>
    /// 混乱之脑效果
    /// </summary>
    private void BrainOfConfusion() 
    { 

    }

    /// <summary>
    /// 气球束效果
    /// </summary>
    private void BundleOfBalloons() 
    {
        currentChess.statsManager.AddModifier(StatType.AttackSpeed, new AdditiveModifier(0.4f, 60));
        currentChess.statsManager.AddModifier(StatType.MoveSpeed, new AdditiveModifier(0.4f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(10f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(10f, 60));
    }

    /// <summary>
    /// 天界徽章效果
    /// </summary>
    private void CelestialEmblem() 
    {
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(0.1f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(20f, 60));
        currentChess.manaSystem.AddMana(20);
        currentChess.skillManager.YesForCanCritical();
    }

    /// <summary>
    /// 炫彩斗篷效果
    /// </summary>
    private void ChromaticCloak() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(200f, 60));
    }

    /// <summary>
    /// 十字项链效果
    /// </summary>
    private void CrossNecklace() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(15f, 60));
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.05f, 60));
    }

    /// <summary>
    /// 石巨人之眼效果
    /// </summary>
    private void EyeOfTheGolem() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(20f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.35f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalDamage, new AdditiveModifier(0.5f, 60));
        currentChess.skillManager.YesForCanCritical();
    }

    /// <summary>
    /// 咒火瓶效果
    /// </summary>
    private void FlaskOfCursedFlames() 
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 灵液瓶效果
    /// </summary>
    private void FlaskOfIchor() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 血肉指关节效果
    /// </summary>
    private void FleshKnuckles() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(40f, 60));
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.08f, 60));
        currentChess.enmityValue += 5;
    }

    /// <summary>
    /// 冰龟壳效果
    /// </summary>
    private void FrozenTurtleShell() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(15f, 60));
    }

    /// <summary>
    /// 贪婪戒指效果
    /// </summary>
    private void GreedyRing() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(20f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 魔力花效果
    /// </summary>
    private void ManaFlower() 
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(5f, 60));
        currentChess.manaSystem.AddMana(30);
    }

    /// <summary>
    /// 魔力再生手环效果
    /// </summary>
    private void ManaRegenerationBand()
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(15f, 60));
        currentChess.manaSystem.manaRegenRate += 5;
        currentChess.manaSystem.AddMana(15);
    }

    /// <summary>
    /// 熔火骷髅头玫瑰效果
    /// </summary>
    private void MoltenSkullRose() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(25f, 60));
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(0.1f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(10f, 60));
    }

    /// <summary>
    /// 月亮贝壳效果
    /// </summary>
    private void MoonShell() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(300f, 60));
    }

    /// <summary>
    /// 黑曜石护盾效果
    /// </summary>
    private void ObsidianShield() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(25f, 60));
        currentChess.ChessShield.AddShield("黑曜石护盾", currentChess.maxHealth * 0.5f, 15);
    }

    /// <summary>
    /// 圣骑士护盾效果
    /// </summary>
    private void PaladinsShield() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(20f, 60));
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.12f, 60));
        foreach (var item in currentChess.adjacentChesss)
        {
            item.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.08f, 60));
        }
    }

    /// <summary>
    /// 点金石效果
    /// </summary>
    private void PhilosophersStone() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(400f, 60));
    }

    /// <summary>
    /// 射手徽章效果
    /// </summary>
    private void RangerEmblem() 
    {
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(1f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalDamage, new AdditiveModifier(0.5f, 60));
        currentChess.skillManager.YesForCanCritical();
    }

    /// <summary>
    /// 鲨牙项链效果
    /// </summary>
    private void SharkToothNecklace() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(15f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(15f, 60));
        currentChess.manaSystem.AddMana(15);
    }

    /// <summary>
    /// 巫师徽章效果
    /// </summary>
    private void SorcererEmblem() 
    {
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(0.1f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(30f, 60));
        currentChess.manaSystem.AddMana(20);
    }

    /// <summary>
    /// 召唤师徽章效果
    /// </summary>
    private void SummonerEmblem() 
    {
        if (currentChess.Chess.career == Career.Summoner)
        {
            currentChess.summonMax += 1;
            currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(20f, 60));
        }
        else
        {
            currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(40f, 60));
        }
        currentChess.manaSystem.AddMana(10);
    }

    /// <summary>
    /// 战士徽章效果
    /// </summary>
    private void WarriorEmblem() 
    {
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(0.05f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(20, 60));
        currentChess.statsManager.AddModifier(StatType.StealHP, new AdditiveModifier(0.2f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 蠕虫围巾效果
    /// </summary>
    private void WormScarf() 
    {
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.17f, 60));
    }
    #endregion

    #region 超级装备效果方法
    /// <summary>
    /// 十字章护盾效果
    /// </summary>
    private void AnkhShield() 
    {
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(40f, 60));
        currentChess.manaSystem.AddMana(20);
    }

    /// <summary>
    /// 蜜蜂斗篷效果
    /// </summary>
    private void BeeCloak() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(800f, 60));
    }

    /// <summary>
    /// 狂战士手套效果
    /// </summary>
    private void BerserkersGlove() 
    {
        currentChess.statsManager.AddModifier(StatType.AttackSpeed, new AdditiveModifier(0.4f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(20f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 天界手铐效果
    /// </summary>
    private void CelestialCuffs() 
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(30f, 60));
        currentChess.manaSystem.AddMana(30);
    }

    /// <summary>
    /// 天界贝壳效果
    /// </summary>
    private void CelestialShell() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(200f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(20f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(20f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(15f, 60));
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.5f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.15f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalDamage, new AdditiveModifier(0.25f, 60));
        currentChess.statsManager.AddModifier(StatType.StealHP, new AdditiveModifier(0.2f, 60));
        currentChess.manaSystem.AddMana(10);
    }

    /// <summary>
    /// 手机效果
    /// </summary>
    private void CellPhone() 
    {

    }

    /// <summary>
    /// 神话护身符效果
    /// </summary>
    private void CharmOfMyths() 
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(20f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 毁灭者徽章效果
    /// </summary>
    private void DestroyerEmblem() 
    {
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.6f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalDamage, new AdditiveModifier(1f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(30f, 60));
    }

    /// <summary>
    /// 烈火手套效果
    /// </summary>
    private void FireGauntlet() 
    {
        currentChess.statsManager.AddModifier(StatType.AttackSpeed, new AdditiveModifier(0.2f, 60));
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(25f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalChance, new AdditiveModifier(0.2f, 60));
        currentChess.statsManager.AddModifier(StatType.CriticalDamage, new AdditiveModifier(0.4f, 60));
    }

    /// <summary>
    /// 冰冻护盾效果
    /// </summary>
    private void FrozenShield() 
    {
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.1f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(15f, 60));
    }

    /// <summary>
    /// 创造之手效果
    /// </summary>
    private void HandOfCreation() 
    { 
        
    }

    /// <summary>
    /// 英雄护盾效果
    /// </summary>
    private void HeroShield() 
    {
        currentChess.statsManager.AddModifier(StatType.Reduction, new AdditiveModifier(0.12f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(40f, 60));
        currentChess.enmityValue += 5;
    }

    /// <summary>
    /// 磁花效果
    /// </summary>
    private void MagnetFlower()
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(30f, 60));
        currentChess.manaSystem.AddMana(30);
    }

    /// <summary>
    /// 甲虫莎草纸效果
    /// </summary>
    private void PapyrusScarab() 
    {
        if (currentChess.Chess.career == Career.Summoner)
        {
            currentChess.summonMax += 1;
            currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(40f, 60));
        }
        else
        {
            currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(60f, 60));
        }
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(0.15f, 60));
    }

    /// <summary>
    /// 闪亮石效果
    /// </summary>
    private void ShinyStone() 
    {
        currentChess.statsManager.AddModifier(StatType.Health, new AdditiveModifier(500f, 60));
    }

    /// <summary>
    /// 狙击镜效果
    /// </summary>
    private void SniperScope() 
    {
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(0.3f, 60));
        currentChess.statsManager.AddModifier(StatType.AttackRange, new AdditiveModifier(9f, 60));
        currentChess.skillManager.YesForCanCritical();
    }

    /// <summary>
    /// 孢子囊效果
    /// </summary>
    private void SporeSac() 
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(25f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 星星面纱效果
    /// </summary>
    private void StarVeil()
    {
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(20f, 60));
        currentChess.statsManager.AddModifier(StatType.Defense, new AdditiveModifier(20f, 60));
    }

    /// <summary>
    /// 宝藏磁铁效果
    /// </summary>
    private void TreasureMagnet() 
    {
        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(30f, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(30f, 60));
        currentChess.manaSystem.AddMana(15);
    }

    /// <summary>
    /// 悠悠球袋效果
    /// </summary>
    private void YoyoBag() 
    {
        currentChess.statsManager.AddModifier(StatType.DamageIncrease, new AdditiveModifier(1f, 60));
        currentChess.statsManager.AddModifier(StatType.AttackRange, new AdditiveModifier(6f, 60));
    }
    #endregion

    #region 特殊装备效果方法

    private void JunglePower()
    {
        ChessType ChessType = playController.gameData.ChessTypesArray.ToList().Find(n => n.displayName == "密林");

        int level = playController.ChessBonusEffect.GetBonusLevel(currentChess.teamID, ChessType);

        int[] levels = playController.ChessBonusEffect.GetBonusLevels(ChessType);

        float damage = 0f;
        float spellPower = 0f;
        float health = 0f;

        if (level >= levels[0] && level < levels[1])
        {
            damage = 10f;
            spellPower = 10f;
            health = 0.1f;
        }
        else if (level >= levels[1] && level < levels[2])
        {
            damage = 20f;
            spellPower = 20f;
            health = 0.15f;
        }
        else if (level >= levels[2] && level < levels[3])
        {
            damage = 30f;
            spellPower = 30f;
            health = 0.2f;
        }
        else if (level >= levels[3])
        {
            damage = 50f;
            spellPower = 50f;
            health = 0.4f;
        }

        currentChess.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(damage, 60));
        currentChess.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(spellPower, 60));
        currentChess.statsManager.AddModifier(StatType.Health, new MultiplicativeModifier(health, 60));

        foreach (var item in currentChess.adjacentChesss)
        {
            item.statsManager.AddModifier(StatType.Damage, new AdditiveModifier(damage / 2, 60));
            item.statsManager.AddModifier(StatType.SpellPower, new AdditiveModifier(spellPower / 2, 60));
            item.statsManager.AddModifier(StatType.Health, new MultiplicativeModifier(health / 2, 60));
        }
    }

    #endregion
}