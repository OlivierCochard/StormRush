using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "ScriptableObjects/Upgrade", order = 1)]
public class UpgradeData : ScriptableObject
{
    public string description;
    public int maxAmount;
    public Sprite icon;

    public float value;

    public UpgradeData upgradeToUnlockFirst;
}
