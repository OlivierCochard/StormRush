using UnityEngine;

public class TimerManager : MonoBehaviour
{
    public Main main;
    public ScoreManager scoreManager;

    public Transform fill;
    public int timeMaxBase;
    int timeMaxBonus;

    float currentTime;
    bool stop = true;

    public SpriteRenderer[] numbersScoreRenderer;

    int lastDisplayedNumber = -1;

    public SfxManager sfxManager;

    void FixedUpdate(){
        if (stop || currentTime >= GetTimeMax()) return;

        currentTime += Time.fixedDeltaTime;

        RefreshBar();
        RefreshNumbers();
    }

    public void StopTimer(){
        stop = true;
    }

    public void StartTimer(){
        stop = false;
        currentTime = 0;
        lastDisplayedNumber = -1;

        fill.localPosition = new Vector3(4.375f, 0);
        fill.localScale = new Vector3(-3.875f, 0.5f);

        RefreshNumbers();
    }

    void RefreshBar(){
        float tmp = Mathf.Min(1, currentTime/GetTimeMax());
        tmp = 1-tmp;

        fill.localPosition = new Vector3(2.4375f+tmp* 1.875f, 0);
        fill.localScale = new Vector3(tmp*-3.875f, 0.5f);


        if (currentTime >= GetTimeMax()){
            main.StartUpgrade();
            scoreManager.Add();
            sfxManager.ApplySFX("win");
            sfxManager.ApplySFX("transition");
            StopTimer();
        }
    } 

    void RefreshNumbers(){
        int remainingTime = Mathf.CeilToInt(GetTimeMax() - currentTime);
        remainingTime = Mathf.Max(0, remainingTime);

        if (remainingTime == lastDisplayedNumber) return;

        if (remainingTime != 0) sfxManager.ApplySFX("timeTick");
        lastDisplayedNumber = remainingTime;
        numbersScoreRenderer[0].sprite = scoreManager.numbersSprite[remainingTime % 10];
        numbersScoreRenderer[1].sprite = scoreManager.numbersSprite[(remainingTime / 10) % 10];
    }

    public void ResetTimeMaxBonus(){
        timeMaxBonus = 0;
    }
    public void AddTimeMaxBonus(int value){
        timeMaxBonus += value;
    }
    public int GetTimeMax(){ return timeMaxBase + timeMaxBonus; }
}
