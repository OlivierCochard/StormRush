using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    private int round;
    private int score;

    public SpriteRenderer[] numbersRenderer;
    public Sprite[] numbersSprite;


    void Start(){
        round = 0;
        score = 0;
    }

    public void Add(){
        round ++;
        score += round;
        RefreshScore();
    }

    public int GetScore(){
        return score;
    }

    public void ResetScore(){
        score = 0;
        round = 0;
        RefreshScore();
    }

    void RefreshScore(){
        if (score > 9999) return;

        numbersRenderer[0].sprite = numbersSprite[score % 10];
        numbersRenderer[1].sprite = numbersSprite[(score / 10) % 10];
        numbersRenderer[2].sprite = numbersSprite[(score / 100) % 10];
    }
}
