using System.Collections.Generic;
using UnityEngine;

public class DebuffLibrary : MonoBehaviour
{
    public Debuff[] debuffLibrary;

    [HideInInspector]
    public Dictionary<string, Debuff> Library = new Dictionary<string, Debuff>();

    private void Start()
    {
        foreach (var item in debuffLibrary)
        {
            Library.Add(item.uiname, item);
        }
    }

    //{
    //    { "流血1", new Debuff("生命回复量减少20%", 4f) },
    //    { "流血2", new Debuff("生命回复量减少50%", 4f) },
    //    { "流血3", new Debuff("无法通过任何方式回复生命（不包括复活等特殊机制）", 4f) },
    //    { "中毒1", new Debuff("每秒流失2%生命值", 4f) },
    //    { "中毒2", new Debuff("每秒流失5%生命值", 4f) },
    //    { "中毒3", new Debuff("每秒流失10%生命值", 4f) },
    //    { "黑暗1", new Debuff("攻击距离缩短1格（只有一格的则攻速减慢20%）", 8f) },
    //    { "黑暗2", new Debuff("攻击距离缩短3格且攻速减慢40%", 8f) },
    //    { "黑暗3", new Debuff("攻击距离仅1格且攻速减慢60%", 8f) },
    //    { "诅咒1", new Debuff("无法释放技能", 3f) },
    //    { "诅咒2", new Debuff("无法攻击，但仍可以移动，召唤物不受影响", 3f) },
    //    { "诅咒3", new Debuff("无法造成任何伤害，但仍可以移动，召唤物也无伤害", 3f) },
    //    { "困惑", new Debuff("无差别的攻击任何棋子（距离优先）", 6f) },
    //    { "虚弱1", new Debuff("伤害降低10%，移速降低10%，攻速降低20%", 4f) },
    //    { "虚弱2", new Debuff("伤害降低30%，移速降低50%，攻速降低40%", 4f) },
    //    { "虚弱3", new Debuff("伤害降低50%，移速降低100%，攻速降低60%", 4f) },
    //    { "碎甲1", new Debuff("防御降低20%", 4f) },
    //    { "碎甲2", new Debuff("防御降低50%", 4f) },
    //    { "碎甲3", new Debuff("防御降低100%", 4f) },
    //    { "寒冷1", new Debuff("双攻降低10%，减伤降低20%", 4f) },
    //    { "寒冷2", new Debuff("双攻降低20%，减伤降低50%", 4f) },
    //    { "寒冷3", new Debuff("双攻降低40%，减伤降低100%", 4f) },
    //    { "耐药性", new Debuff("无法接受友方单位的治疗", 10f) },
    //    { "热恋", new Debuff("为敌方而战，但伤害减少80%", 4f) },
    //    { "恶臭1", new Debuff("所受伤害提高20%", 4f) },
    //    { "恶臭2", new Debuff("所受伤害提高50%", 4f) },
    //    { "恶臭3", new Debuff("所受伤害提高100%", 4f) },
    //    { "水蜡烛", new Debuff("所有敌方棋子均以你为目标", 0f) }, // 0表示永久效果
    //    { "眩晕1", new Debuff("棋子被控制无法进行任何操作", 2f) },
    //    { "眩晕2", new Debuff("棋子被控制无法进行任何操作，且清空蓝条", 2f) },
    //    { "眩晕3", new Debuff("棋子被控制无法进行任何操作，且清空蓝条和装备效果", 2f) },
    //    { "带电1", new Debuff("释放技能时受到蓝条上限数值4倍的魔法伤害", 8f) },
    //    { "带电2", new Debuff("释放技能时受到蓝条上限数值8倍的魔法伤害", 8f) },
    //    { "带电3", new Debuff("释放技能时受到蓝条上限数值16倍的魔法伤害", 8f) },
    //    { "灵液", new Debuff("防御减少30，减伤减少10%", 5f) },
    //    { "咒火", new Debuff("每秒造成100伤害", 5f) },
    //    { "火焰", new Debuff("每秒造成50伤害，生命回复减少10%", 5f) }
    //};
}