using UnityEngine.UI;
using UnityEngine;
using TMPro;

public class CardsUI : MonoBehaviour
{
    public GameObject[] objs;
    public Image[] logos;
    public TextMeshProUGUI[] descs;
    public Animator animator;

    public void RefreshCards(UpgradeData[] upgradeDataArray){
        for (int i = 0; i < upgradeDataArray.Length; i++) RefreshCard(upgradeDataArray[i], i);
    }
    void RefreshCard(UpgradeData upgradeData, int index){
        objs[index].SetActive(upgradeData != null);
        if (upgradeData != null){
            logos[index].sprite = upgradeData.icon;
            descs[index].text = upgradeData.description;
        }
    }

    public void Play(string anim){
        animator.Play(anim);
    }
    

    public void SetBlock(bool boolean){
        foreach (GameObject obj in objs){
            obj.GetComponent<Button>().enabled = !boolean;
        }
    }
}
