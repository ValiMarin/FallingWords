using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

[System.Serializable]
public class PackDataSaves
{
    public int LevelsUnlocked, bestScore, language;
    public int[] LevelsBestScore = new int[21];
    public string[] LevelsGrade = new string[21];
    public float volumeEffects = 1;
    public bool musicStarter = true;

    public PackDataSaves()
    {
        LevelsUnlocked = LevelsGallery.currentLevel;
        bestScore = MainMenu.TheBestScore;
        language = LanguageManager.LanguageSelected;

        volumeEffects = AudioManager.Instance.EffectsSource.volume;
        if (AudioManager.Instance.MusicSource.playOnAwake)
        {
            musicStarter = true;
        }
        else
        {
            musicStarter = false;
        }

        for(int i = 0; i < LevelsBestScore.Length; i++)
        {
            LevelsBestScore[i] = LevelsGallery.bestScoreAllLevels[i];
        }

        for (int i = 0; i < LevelsGrade.Length; i++)
        {
            LevelsGrade[i] = LevelsGallery.gradeAllLevels[i];
        }
    }
}
