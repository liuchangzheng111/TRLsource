using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class EquipmentLibrary : MonoBehaviour
{
    public Equipment[] normalEquipmentLibrary;

    public Equipment[] high_endEquipmentLibrary;

    public Equipment[] superEquipmentLibrary;

    public Equipment[] functionalEquipmentLibrary;

    public Equipment[] restsEquipmentLibrary;

    [HideInInspector]
    public Dictionary<string, Equipment> normalEquipment = new Dictionary<string, Equipment>();

    public Dictionary<string, Equipment> high_endEquipment = new Dictionary<string, Equipment>();

    public Dictionary<string, Equipment> superEquipment = new Dictionary<string, Equipment>();

    public Dictionary<string, Equipment> functionalEquipment = new Dictionary<string, Equipment>();

    public Dictionary<string, Equipment> restsEquipment = new Dictionary<string, Equipment>();

    private void Start()
    {
        foreach (var item in normalEquipmentLibrary)
        {
            normalEquipment.Add(item.uiname, item);
        }
        foreach (var item in high_endEquipmentLibrary)
        {
            high_endEquipment.Add(item.uiname, item);
        }
        foreach (var item in superEquipmentLibrary)
        {
            superEquipment.Add(item.uiname, item);
        }
        foreach (var item in functionalEquipmentLibrary)
        {
            functionalEquipment.Add(item.uiname, item);
        }
        foreach (var item in restsEquipmentLibrary)
        {
            restsEquipment.Add(item.uiname, item);
        }
    }

    public Equipment GetEquipmentByName(string name)
    {
        if (normalEquipment.ContainsKey(name))
        {
            return normalEquipment[name];
        }
        else if (high_endEquipment.ContainsKey(name))
        {
            return high_endEquipment[name];
        }
        else if (superEquipment.ContainsKey(name))
        {
            return superEquipment[name];
        }
        else if (functionalEquipment.ContainsKey(name))
        {
            return functionalEquipment[name];
        }
        else if (restsEquipment.ContainsKey(name))
        {
            return restsEquipment[name];
        }
        else {
            return null;
        }
    }

    public Equipment GetEquipmentByImage(Image image)
    {
        var normal = normalEquipment.Where(n => n.Value.icon == image.sprite).ToList();        
        
        var high_end = high_endEquipment.Where(n => n.Value.icon == image.sprite).ToList();    
        
        var super = superEquipment.Where(n => n.Value.icon == image.sprite).ToList();

        var functional = functionalEquipment.Where(n => n.Value.icon == image.sprite).ToList();

        var rests = restsEquipment.Where(n => n.Value.icon == image.sprite).ToList();

        if (normal.Count != 0)
        {
            return normal[0].Value;
        }
        else if (high_end.Count != 0)
        {
            return high_end[0].Value;
        }
        else if (super.Count != 0)
        {
            return super[0].Value;
        }
        else if (functional.Count != 0)
        {
            return functional[0].Value;
        }
        else if (rests.Count != 0)
        {
            return rests[0].Value;
        }
        else
        {
            return null;
        }
    }

    public Equipment GetRandomEquipmentInSameQuality(Equipment equipment)
    {
        System.Random random = new System.Random();

        switch (equipment.id)
        {
            case 1:
                int count1 = random.Next(0, 25);
                return normalEquipmentLibrary[count1];
            case 2:
                int count2 = random.Next(0, 25);
                return high_endEquipmentLibrary[count2];
            case 3:
                int count3 = random.Next(0, 20);
                return superEquipmentLibrary[count3];
            default:
                return null;
        }
    }
}