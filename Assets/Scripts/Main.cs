using UnityEngine;
using TMPro;

public class Main : MonoBehaviour
{
    public GameObject player;

    public GameObject menu;
    public GameObject pause;
    bool isPlaying;
    bool isPause;

    public PlayerMovement playerMovement;
    public MeteoFactory meteoFactory;

    public UpgradeManager upgradeManager;
    public UpgradeFactory upgradeFactory;
    public TimerManager timerManager;
    public ScoreManager scoreManager;
    public CardsUI cardsUI;
    public StatsUI statsUI;

    public GameObject upgradeTextObject;
    public GameObject fightTextObject;

    public UpgradeData fog;
    public UpgradeData rain;
    public UpgradeData time;

    public TextMeshProUGUI musicText;
    public int musicValue;
    public TextMeshProUGUI sfxText;
    public int sfxValue;
    public TextMeshProUGUI highscoreText;

    public AudioSource musicSource;
    public AudioSource sfxSource;

    public Animator camAnimator;


    void Update(){
        if (Input.GetKeyDown(KeyCode.Escape)){
            if (isPlaying == false) return;

            SetPause(!isPause);
        }
    }
    public void SetPause(bool isPause){
        if (isPause){
            pause.SetActive(true);
            Time.timeScale = 0f;
            return;
        }

        pause.SetActive(false);
        Time.timeScale = 1f;
    }


    public void Quit(){
        Application.Quit();
    }
    public void Play(){
        scoreManager.ResetScore();

        cardsUI.SetBlock(false);
        isPlaying = true;
        musicSource.pitch = 1f;
        playerMovement.movementSpeed = playerMovement.movementSpeedBase;        
        timerManager.ResetTimeMaxBonus();
        playerMovement.SetEnd(false);
        player.SetActive(true);
        menu.SetActive(false);
        upgradeManager.Reset();
        Time.timeScale = 1f;
        upgradeTextObject.SetActive(true);
        fightTextObject.SetActive(false);
        statsUI.Display(false, false);
        StartUpgrade(true);
    }
    public void Menu(){
        pause.SetActive(false);
        isPlaying = false;
        Time.timeScale = 1f;
        player.SetActive(false);
        menu.SetActive(true);

        highscoreText.text = "Best: " + PlayerPrefs.GetInt("Highscore").ToString();
    }
    public void MusicModifier(int value){
        musicValue += value;

        if (musicValue > 100) musicValue = 100;
        else if (musicValue < 0) musicValue = 0; 

        musicText.text = musicValue.ToString();
        musicSource.volume = musicValue/100f;
    }
    public void SfxModifier(int value){
        sfxValue += value;

        if (sfxValue > 100) sfxValue = 100;
        else if (sfxValue < 0) sfxValue = 0; 

        sfxText.text = sfxValue.ToString();
        sfxSource.volume = sfxValue/100f;
    }


    void Awake(){
        if (PlayerPrefs.GetInt("Reset") != 1){
            PlayerPrefs.SetInt("Highscore", 0);
            PlayerPrefs.SetInt("Reset", 1);
        }
    }

    void Start(){
        scoreManager.ResetScore();
        isPlaying = false;
        musicText.text = musicValue.ToString();
        sfxText.text = sfxValue.ToString();

        musicSource.volume = musicValue/100f;
        sfxSource.volume = sfxValue/100f;

        highscoreText.text = "Best: " + PlayerPrefs.GetInt("Highscore").ToString();
    }


    public void SelectUpgrade(int index){
        upgradeManager.AddUpgrade(upgradeFactory.GetUpgrades()[index]);

        if (fog == upgradeFactory.GetUpgrades()[index]) meteoFactory.AddFog();
        if (rain == upgradeFactory.GetUpgrades()[index]){
            meteoFactory.AddRain();
            playerMovement.movementSpeed /= rain.value;
            playerMovement.acceleration /= rain.value;
            playerMovement.deceleration /= rain.value;
        }
        if (time == upgradeFactory.GetUpgrades()[index]){
            timerManager.AddTimeMaxBonus((int)time.value);
        }

        StartFight();
    }

    public void ApplyWin(){
        cardsUI.SetBlock(true);
        playerMovement.SetEnd(true);
        timerManager.StopTimer();
        meteoFactory.KillMeteo();
        meteoFactory.KillSpecials();
        Time.timeScale = 0.25f;
        statsUI.Display(true, true);
    }
    public void ApplyLose(){
        cardsUI.SetBlock(true);
        musicSource.pitch = 0.5f;
        playerMovement.SetEnd(true);
        meteoFactory.KillMeteo();
        meteoFactory.KillSpecials();
        Time.timeScale = 0.25f;
        statsUI.Display(true, false);
    }

    void StartFight(){
        cardsUI.Play("exit");
        camAnimator.Play("play");
        timerManager.StartTimer();

        upgradeTextObject.SetActive(false);
        fightTextObject.SetActive(true);

        meteoFactory.SummonMeteo();
        playerMovement.GetTornadoArray();

        playerMovement.SetCanDash(true);
    }

    public void StartUpgrade(bool start = false){
        //scoreManager.Add();

        if (start == false) upgradeFactory.RefreshUpgrades();
        else upgradeFactory.RefreshUpgradesStarter();

        cardsUI.RefreshCards(upgradeFactory.GetUpgrades());
        cardsUI.Play("enter");
        camAnimator.Play("menu");
        timerManager.StopTimer();

        Invoke("StartUpgradeDelayed", 0.25f);

        meteoFactory.KillMeteo();
    }
    void StartUpgradeDelayed(){
        upgradeTextObject.SetActive(true);
        fightTextObject.SetActive(false);

        playerMovement.SetCanDash(false);
    }
}
