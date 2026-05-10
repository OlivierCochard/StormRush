using UnityEngine.UI;
using UnityEngine;

public class StatsUI : MonoBehaviour
{
    public ScoreManager scoreManager;
    public Image[] numbersScoreRenderer;
    public Image[] numbersHighscoreRenderer;
    public Animator animator;

    public Image imageTitle;
    public Sprite winTitle;
    public Sprite loseTitle;

    public void Display(bool display, bool win){
        if (display){
            animator.Play("enter");
            if (win) imageTitle.sprite = winTitle;
            else imageTitle.sprite = loseTitle;

            //SCORE
            int score = scoreManager.GetScore();
            numbersScoreRenderer[0].sprite = scoreManager.numbersSprite[score % 10];
            numbersScoreRenderer[1].sprite = scoreManager.numbersSprite[(score / 10) % 10];
            numbersScoreRenderer[2].sprite = scoreManager.numbersSprite[(score / 100) % 10];

            //HIGHSCORE
            int highscore = PlayerPrefs.GetInt("Highscore");
            if (score > highscore){
                PlayerPrefs.SetInt("Highscore", score);
                PlayerPrefs.Save();
                highscore = score;
            }
            numbersHighscoreRenderer[0].sprite = scoreManager.numbersSprite[highscore % 10];
            numbersHighscoreRenderer[1].sprite = scoreManager.numbersSprite[(highscore / 10) % 10];
            numbersHighscoreRenderer[2].sprite = scoreManager.numbersSprite[(highscore / 100) % 10];
        }
        else animator.Play("exit");
    }


}
