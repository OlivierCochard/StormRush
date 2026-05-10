using System.Collections.Generic;
using UnityEngine;

public class UpgradeFactory : MonoBehaviour
{
    public Main main;
    public UpgradeData[] upgradeStarter;
    public UpgradeData[] upgradeArray;
    public UpgradeManager upgradeManager;
    UpgradeData[] upgrades;

    List<UpgradeData> GetAvailableUpgrades(){
        List<UpgradeData> res = new List<UpgradeData>();
        foreach (UpgradeData upgradeData in upgradeArray){
            if (upgradeManager.GetUpgradeLevel(upgradeData) == upgradeData.maxAmount) continue;
            if (upgradeData.upgradeToUnlockFirst != null && upgradeManager.GetUpgradeLevel(upgradeData.upgradeToUnlockFirst) == 0) continue;
            res.Add(upgradeData);
        }
        return res;
    }

    UpgradeData GetRandomUpgradeInList(List<UpgradeData> upgradeDataList){
        UpgradeData upgradeData = upgradeDataList[Random.Range(0, upgradeDataList.Count)];
        upgradeDataList.Remove(upgradeData);
        return upgradeData;
    }

    public void RefreshUpgrades(){
        upgrades = new UpgradeData[3];

        List<UpgradeData> availableUpgrades = GetAvailableUpgrades();
        if (availableUpgrades.Count == 0){
            main.ApplyWin();
            return;
        }

        for (int i = 0; i < 3; i++){
            if (availableUpgrades.Count == 0) break;
            upgrades[i] = GetRandomUpgradeInList(availableUpgrades);
        }
    }

    public void RefreshUpgradesStarter(){
        upgrades = upgradeStarter;
    }

    public UpgradeData[] GetUpgrades(){ return upgrades; }
}
