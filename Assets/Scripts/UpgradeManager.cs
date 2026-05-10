using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : MonoBehaviour
{
    Dictionary<UpgradeData, int> upgrades = new Dictionary<UpgradeData, int>();

    public void Reset(){
        upgrades = new Dictionary<UpgradeData, int>();
    }

    public void AddUpgrade(UpgradeData data){
        if (!upgrades.TryAdd(data, 1)){
            upgrades[data]++;
        }
    }

    public int GetUpgradeLevel(UpgradeData data){
        return upgrades.TryGetValue(data, out int level) ? level : 0;
    }
}