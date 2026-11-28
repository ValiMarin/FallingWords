using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using DG.Tweening;
using UnityEngine.UI;

public class AutoSelect : MonoBehaviour
{
    public static WordSelected nextWord;
    public static AutoSelect Instance = null;
    public static int extraLives;

    public static List<Transform> allWords = new List<Transform>();

    [SerializeField] GameObject gameOverPanel, rewardPanel;
    [SerializeField] Image fadePanel;
    [SerializeField] TMP_Text titleReward, livesReward, wordsToDestroy;
    public TMP_Text lives;

    private int nrOfRewards;
    private static bool firstWord;
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
        allWords.Clear();
        extraLives = 5;
        nrOfRewards = 2;
        firstWord = true;
    }

    public void SlectNextWord()
    {
        if (allWords.Count != 0)
        {
            Vector2 minPos = new Vector2(0, 10000);
            int i = 0, winner = 0;
            foreach (Transform word in allWords)
            {
                if (word.position.y < minPos.y) 
                {
                    minPos = new Vector2(word.position.x, word.position.y);
                    winner = i;
                }
                i++;
            }
            allWords[winner].SetAsFirstSibling();

            nextWord = GetComponentInChildren<WordSelected>();
            if (nextWord != null)
            {
                nextWord.Select();
            }
        }
    }

    public void Rewards()
    {
        if (firstWord)
        {
            if (Application.internetReachability == NetworkReachability.NotReachable)
            {
                GameOver();
            }
            else
            {
                Time.timeScale = 0;

                if (nrOfRewards > 0)
                {
                    rewardPanel.SetActive(true);
                    titleReward.text = "Watch a video to DESTROY\n all words and get " + extraLives + " lives?";
                    livesReward.text = extraLives.ToString();
                    wordsToDestroy.text = allWords.Count.ToString();
                    nrOfRewards--;
                }
                else
                {
                    GameOver();
                }
                AudioManager.Instance.PlayEffect(4);
                WordSelected.isQuitting = true;
                Ads.Instance.DestroyBanner();
                firstWord = false;
            }
        }
    }

    public void GameOver()
    { 
        rewardPanel.SetActive(false);
        gameOverPanel.SetActive(true);
        Ads.Instance.DestroyBanner();
    }

    public void RewardsAfterVideo()
    {
        Debug.Log("RewardddddDDD");
        InfoPanel.lifes = extraLives;
        lives.text = extraLives.ToString();
        extraLives = 1;
        rewardPanel.SetActive(false);
        Ads.Instance.RequestBanner();

        if (allWords.Count == 0 && LevelsGallery.levelGallery && LevelsGallery.totalWaves == Spawner.difficultyStep) 
        {
            StartCoroutine(Win());
            Debug.Log("GameOVER");
        }
        else
        {
            StartCoroutine(Contiune());
            //Ads.Instance.RequestBanner();
        }

        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        StartCoroutine(RewardSound());
        Time.timeScale = 1;
        allWords.Clear();
        firstWord = true;
    }

    private IEnumerator Win()
    {
        yield return new WaitForSeconds(1);
        GameOver();
    }

    private IEnumerator Contiune()
    {
        yield return new WaitForSeconds(1);
        WordSelected.isQuitting = false;
    }

    public async void pressedYes()
    {
        fadePanel.raycastTarget = true;
        Sequence seq = DOTween.Sequence();
        seq.Append(fadePanel.DOFade(1, 0.4f)).SetUpdate(true);

        await seq.AsyncWaitForCompletion();
        Ads.Instance.CreateAndLoadRewardedAd();
    }

    private IEnumerator RewardSound()
    {
        yield return new WaitForEndOfFrame();
        AudioManager.Instance.PlayEffect(10);
    }

    public void closeRewardAd()
    {
        fadePanel.raycastTarget = false;
        Sequence seq = DOTween.Sequence();
        seq.Append(fadePanel.DOFade(0, 0.4f)).SetUpdate(true);
        Debug.Log("CloseeeeeeeEEE");
    }
}

