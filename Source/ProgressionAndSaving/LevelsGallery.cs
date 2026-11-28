using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

public class LevelsGallery : MonoBehaviour
{
    [SerializeField] Button mainMenu, playBtn, soundBtn, musicBtn;
    [SerializeField] TMP_Text bestScore, status, grade, level;
    public Image Fadepanel;
    [SerializeField] GameObject rewardPanel;
    [SerializeField] Button[] levelButtons;

    public static int[] bestScoreAllLevels = new int[21];
    public static int[] scoreGrades = new int[21] { 0, 600, 700, 900, 1000, 1050, 1050, 1250, 1300, 1050, 1400, 1400, 1500, 1400, 1500, 1650, 1800, 2100, 2450, 2600, 3000 };
    public static string[] gradeAllLevels = new string[21];

    private string playThis = "EndlessMode", MainMenu = "Menu";

    public static int totalWaves, specialWaveTime, beforeSpecial, afterSpecial, ResetWaves, startBarriers, levelNR,
        cldLongsWords, EvolveLongs, cldChangersWords, EvolveChangers, cldlockersWords, EvolveBlockers;
    public static int currentLevel = 1;
    public static float rateOfSpawn;
    public static bool levelGallery, multyLives;

    void Start()
    {
        mainMenu.onClick.AddListener(GoToMainMenu);
        playBtn.onClick.AddListener(RewardAd);
        soundBtn.onClick.AddListener(Sound);
        musicBtn.onClick.AddListener(Music);
        levelGallery = false;
        multyLives = false;

        if (AudioManager.Instance.EffectsSource.volume > 0)
        {
            soundBtn.image.color = Color.green;
        }
        else
        {
            soundBtn.image.color = Color.gray;
        }

        if (AudioManager.Instance.MusicSource.isPlaying)
        {
            musicBtn.image.color = Color.green;
        }
        else
        {
            musicBtn.image.color = Color.gray;
        }
        Fadepanel.DOFade(0, 0.4f);

        for (int i = 0; i < currentLevel; i++)  
        {
            if (levelButtons[i] != null)
            {
                levelButtons[i].interactable = true;

                if (i == currentLevel - 1)
                {
                    levelButtons[i].image.color = Color.gray;
                }
            }
        }
    }

    public void RewardAd()
    {
        if (Application.internetReachability == NetworkReachability.NotReachable)
        {
            PlayLevel(true);
        }
        else
        { 
            rewardPanel.SetActive(true);
            AudioManager.Instance.PlayEffect(4);
        }
    }

    public async void PlayLevel(bool closePnael)
    {
        Fadepanel.raycastTarget = true;
        Sequence seq = DOTween.Sequence();
        seq.Append(Fadepanel.DOFade(1, 0.4f));
        if (closePnael)
            AudioManager.Instance.FadeMusic();

        await seq.AsyncWaitForCompletion();
        if (closePnael)
            SceneManager.LoadScene(playThis);
        else
            Ads.Instance.CreateAndLoadRewardedAdinLS();
    }


    private async void GoToMainMenu()
    {
        Fadepanel.raycastTarget = true;
        Sequence seq = DOTween.Sequence();
        seq.Append(Fadepanel.DOFade(1, 0.4f));
        AudioManager.Instance.PlayEffect(3);
        AudioManager.Instance.FadeMusic();
        levelGallery = false;

        await seq.AsyncWaitForCompletion();
        SceneManager.LoadScene(MainMenu);
    }

    public void LevelSelected(int LevelNumber)
    {
        level.text = "LEVEL " + LevelNumber;
        levelNR = LevelNumber;
        playBtn.interactable = true;
        AudioManager.Instance.PlayEffect(3);
        if (LevelNumber == 1)
        {
            LevelStats(100, 3, 3, 5f, 12, 0, 5, 0, 0, 0, 0, 0, 0);
        }
        else if (LevelNumber == 2)
        {
            LevelStats(100, 3, 4, 5f, 12, 0, 5, 0, 0, 0, 0, 0, 0);
        }
        else if (LevelNumber == 3)
        {
            LevelStats(4, 4, 4, 4.6f, 10, 2, 3, 0, 0, 0, 0, 0, 0);
        }
        else if (LevelNumber == 4)
        {
            LevelStats(3, 4, 5, 4.4f, 12, 2, 2, 0, 0, 0, 0, 0, 0);
        }
        else if (LevelNumber == 5)
        {
            LevelStats(3, 4, 4, 4.2f, 8, 1, 2, 15, 1, 0, 0, 0, 0);
        }
        else if (LevelNumber == 6)
        {
            LevelStats(3, 4, 4, 4f, 8, 1, 2, 15, 2, 0, 0, 0, 0);
        }
        else if (LevelNumber == 7)
        {
            LevelStats(3, 5, 4, 4f, 5, 2, 3, 10, 1, 0, 0, 0, 0);
        }
        else if (LevelNumber == 8)
        {
            LevelStats(2, 5, 5, 3.9f, 3, 2, 2, 10, 1, 0, 0, 0, 0);
        }
        else if (LevelNumber == 9)
        {
            LevelStats(3, 4, 4, 3.9f, 4, 2, 2, 0, 0, 6, 3, 0, 0);
        }
        else if (LevelNumber == 10)
        {
            LevelStats(3, 5, 5, 3.9f, 5, 1, 2, 10, 1, 8, 1, 0, 0);
        }
        else if (LevelNumber == 11)
        {
            LevelStats(2, 5, 5, 3.8f, 2, 2, 2, 10, 1, 4, 2, 0, 0);
        }
        else if (LevelNumber == 12)
        {
            LevelStats(3, 6, 6, 3.8f, 2, 0, 3, 12, 1, 4, 3, 0, 0);
        }
        else if (LevelNumber == 13)
        {
            LevelStats(3, 5, 5, 3.7f, 5, 2, 2, 0, 0, 0, 0, 7, 2);
        }
        else if (LevelNumber == 14)
        {
            LevelStats(2, 6, 7, 3.7f, 3, 1, 2, 0, 0, 10, 1, 6, 1);
        }
        else if (LevelNumber == 15)
        {
            LevelStats(2, 6, 7, 3.6f, 4, 1, 2, 5, 0, 5, 1, 10, 1);
        }
        else if (LevelNumber == 16)
        {
            LevelStats(3, 7, 6, 3.6f, 2, 2, 2, 12, 1, 6, 2, 12, 1);
        }
        else if (LevelNumber == 17)
        {
            LevelStats(4, 7, 7, 3f, 12, 3, 3, 12, 0, 12, 0, 12, 0);
        }
        else if (LevelNumber == 18)
        {
            LevelStats(2, 8, 15, 4f, 2, 2, 2, 12, 1, 4, 2, 12, 0);
        }
        else if (LevelNumber == 19)
        {
            LevelStats(2, 8, 15, 3.5f, 5, 1, 3, 5, 2, 12, 1, 8, 0);
        }
        else if (LevelNumber == 20)
        {
            LevelStats(2, 10, 15, 3f, 2, 2, 2, 5, 0, 10, 0, 6, 2);
        }
    }

    private void LevelStats(int SpecialWaveStep, int TotalWaves, int BeforeSpecial, float Rate, int reset, int after,
        int Start_Barriers, int CLDlongs, int evolveLongs, int CLDchangers, int evolveChangers, int CLDblockers, int evolveBlockers)
    {
        specialWaveTime = SpecialWaveStep;
        totalWaves = TotalWaves;
        beforeSpecial = BeforeSpecial;
        rateOfSpawn = Rate;
        ResetWaves = reset;
        afterSpecial = after;
        startBarriers = Start_Barriers;
        cldLongsWords = CLDlongs;
        EvolveLongs = evolveLongs;
        cldChangersWords = CLDchangers;
        EvolveChangers = evolveChangers;
        cldlockersWords = CLDblockers;
        EvolveBlockers = evolveBlockers;
        if (bestScoreAllLevels[levelNR] != 0)
        {
            bestScore.text = "Best Score: " + bestScoreAllLevels[levelNR];
            status.text = "Status: COMPLETED";
            grade.text = "Hightest \n Grade \n" + gradeAllLevels[levelNR];
        }
        else
        {
            bestScore.text = "Best Score: ..." ;
            status.text = "Status: INCOMPLETED";
            grade.text = "Hightest \n Grade \n ...";
        }
        levelGallery = true;
    }

    private void Sound()
    {
        if (AudioManager.Instance.EffectsSource.volume > 0)
        {
            AudioManager.Instance.EffectsSource.volume = 0;
            soundBtn.image.color = Color.gray;
        }
        else
        {
            AudioManager.Instance.EffectsSource.volume = 1;
            soundBtn.image.color = Color.green;
        }
    }

    private void Music()
    {
        if (AudioManager.Instance.MusicSource.isPlaying)
        {
            AudioManager.Instance.MusicSource.Stop();
            musicBtn.image.color = Color.gray;
            AudioManager.Instance.MusicSource.playOnAwake = false;
        }
        else
        {
            AudioManager.Instance.MusicSource.Play();
            musicBtn.image.color = Color.green;
            AudioManager.Instance.MusicSource.playOnAwake = true;
        }
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
            GoToMainMenu();
    }
}
