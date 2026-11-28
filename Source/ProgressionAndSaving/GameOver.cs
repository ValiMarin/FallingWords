using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using TMPro;

public class GameOver : MonoBehaviour
{
    private string getCurrentScene, gradeString;
    public static int waveFinish;

    [SerializeField] Button retry;
    [SerializeField] TMP_Text score, wave, grade, title, newBestScore;

    void Start()
    {
        Time.timeScale = 0;
        Ads.Instance.DestroyBanner();
        Scene thisScene = SceneManager.GetActiveScene();
        getCurrentScene = thisScene.name;
        retry.onClick.AddListener(Retry);
        if (MainMenu.TheBestScore < InfoPanel.score && !LevelsGallery.levelGallery)
        {
            MainMenu.TheBestScore = InfoPanel.score;
            newBestScore.text = "NEW BEST SCORE!!!";
        }

        if (LevelsGallery.levelGallery)
        {
            CalculateResult(InfoPanel.score);
        }
        else
        {
            if (InfoPanel.score >= 3500)
            {
                gradeString = "A(10)";
            }
            else if (InfoPanel.score >= 3000) 
            {
                gradeString = "B(9)";
            }
            else if (InfoPanel.score >= 2400)
            {
                gradeString = "C(8)";
            }
            else if (InfoPanel.score >= 1800)
            {
                gradeString = "D(7)";
            }
            else if (InfoPanel.score >= 1200)
            {
                gradeString = "E(6)";
            }
            else if(InfoPanel.score >= 500)
            {
                gradeString = "F(5)";
            }
            else 
            {
                gradeString = "G(4)";
            }

            AudioManager.Instance.PlayEffect(7);
            StartCoroutine(Results());
        }
    }

    private void Retry()
    {
        WordSelected.isQuitting = true;
        SceneManager.LoadScene(getCurrentScene);
        Time.timeScale = 1;
        AudioManager.Instance.PlayEffect(3);
        Ads.Instance.RequestInterstitial();
    }

    private IEnumerator Results()
    {
        yield return new WaitForSecondsRealtime(2);
        AudioManager.Instance.PlayEffect(9);
        score.text = "Score            " + InfoPanel.score;
        yield return new WaitForSecondsRealtime(2);
        AudioManager.Instance.PlayEffect(9);
        wave.text = "Wave            " + waveFinish;
        yield return new WaitForSecondsRealtime(2);
        AudioManager.Instance.PlayEffect(9);
        grade.text = "Grade       " + gradeString;
    }

    private void CalculateResult(int reference)
    {
        if (LevelsGallery.levelGallery && waveFinish == LevelsGallery.totalWaves && InfoPanel.lifes > 0)
        {
            AudioManager.Instance.PlayEffect(8);
            title.text = "LEVEL " + LevelsGallery.levelNR + " COMPLETED";
            int result = LevelsGallery.scoreGrades[LevelsGallery.levelNR] - reference;

            if (LevelsGallery.levelNR == LevelsGallery.currentLevel) 
            {
                LevelsGallery.currentLevel++;
            }

            if (result <= 0)
            {
                gradeString = "A(10)";
            }
            else if (LevelsGallery.scoreGrades[LevelsGallery.levelNR] - LevelsGallery.scoreGrades[LevelsGallery.levelNR] * 20 / 100 <= reference) 
            {
                gradeString = "B(9)";
            }
            else if (LevelsGallery.scoreGrades[LevelsGallery.levelNR] - LevelsGallery.scoreGrades[LevelsGallery.levelNR] * 35 / 100 <= reference)
            {
                gradeString = "C(8)";
            }
            else if (LevelsGallery.scoreGrades[LevelsGallery.levelNR] - LevelsGallery.scoreGrades[LevelsGallery.levelNR] * 50 / 100 <= reference)
            {
                gradeString = "D(7)";
            }
            else if (LevelsGallery.scoreGrades[LevelsGallery.levelNR] - LevelsGallery.scoreGrades[LevelsGallery.levelNR] * 65 / 100 <= reference)
            {
                gradeString = "E(6)";
            }
            else
            {
                gradeString = "F(5)";
            }

            if (LevelsGallery.bestScoreAllLevels[LevelsGallery.levelNR] < InfoPanel.score)
            {
                LevelsGallery.bestScoreAllLevels[LevelsGallery.levelNR] = InfoPanel.score;
                LevelsGallery.gradeAllLevels[LevelsGallery.levelNR] = gradeString;
                newBestScore.text = "NEW BEST SCORE!!!";
            }
            StartCoroutine(Results());
        }
        else
        {
            title.text = "LEVEL " + LevelsGallery.levelNR + " FAILED";
            AudioManager.Instance.PlayEffect(7);
        }
    }
}
