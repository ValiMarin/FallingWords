using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class AudioManager : MonoBehaviour
{
    public AudioSource EffectsSource;
    public AudioSource MusicSource;

    public static AudioManager Instance = null;

    [SerializeField] AudioClip[] sounds;
    [SerializeField] GameObject Camera;

    private bool same;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
            Destroy(Camera);
            same = true;
        }

        if (!same)
        {
            DontDestroyOnLoad(gameObject);
            DontDestroyOnLoad(Camera);

            Application.targetFrameRate = 60;
            LoadGame();
        }
    }

    public void PlayEffect(int soundIndex)
    {
        EffectsSource.PlayOneShot(sounds[soundIndex]);
    }

    public void FadeMusic()
    {
        MusicSource.DOFade(0.02f, 0.4f).SetLoops(2,LoopType.Yoyo);
    }

    void OnApplicationQuit()
    {
        SaveSystem.SaveGame();
    }

    void OnApplicationPause(bool paused = true)
    {
        if (paused == true)
        {
            SaveSystem.SaveGame();
 
        }
    }

    private void LoadGame()
    {
        PackDataSaves data = SaveSystem.LoadGame();

        LanguageManager.LanguageSelected = data.language;
        LevelsGallery.currentLevel = data.LevelsUnlocked;
        MainMenu.TheBestScore = data.bestScore;

        EffectsSource.volume = data.volumeEffects;
        if (!data.musicStarter)
        {
            MusicSource.playOnAwake = false;
            MusicSource.Stop();
        }

        for (int i = 0; i < data.LevelsBestScore.Length; i++)
        {
            LevelsGallery.bestScoreAllLevels[i] = data.LevelsBestScore[i];
        }

        for (int i = 0; i < data.LevelsGrade.Length; i++)
        {
            LevelsGallery.gradeAllLevels[i] = data.LevelsGrade[i];
        }
    }
}
