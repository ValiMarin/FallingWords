using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using TMPro;

public class MainMenu : MonoBehaviour
{
    [SerializeField] Button start, campaign, soundBtn, musicBtn;
    [SerializeField] Image Fadepanel;
    [SerializeField] TMP_Text bestScore, campaignCompletation;
    private string endlessMode = "EndlessMode", campaignMode = "LevelsGallery";

    public static int TheBestScore = 0;

    void Start()
    {
        start.onClick.AddListener(StartEndless);
        campaign.onClick.AddListener(StartCampaign);
        soundBtn.onClick.AddListener(Sound);
        musicBtn.onClick.AddListener(Music);
        bestScore.text = "BEST SCORE \n" + TheBestScore;
        campaignCompletation.text = "CAMPAIGN \n 20/" + (LevelsGallery.currentLevel - 1).ToString();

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
    }

    private async void StartEndless()
    {
        Fadepanel.raycastTarget = true;
        Sequence seq = DOTween.Sequence();
        seq.Append(Fadepanel.DOFade(1, 0.4f));
        AudioManager.Instance.PlayEffect(3);
        AudioManager.Instance.FadeMusic();

        await seq.AsyncWaitForCompletion();
        SceneManager.LoadScene(endlessMode);
    }
    private async void StartCampaign()
    {
        Fadepanel.raycastTarget = true;
        Sequence seq = DOTween.Sequence();
        seq.Append(Fadepanel.DOFade(1, 0.4f));
        AudioManager.Instance.PlayEffect(3);
        AudioManager.Instance.FadeMusic();

        await seq.AsyncWaitForCompletion();
        SceneManager.LoadScene(campaignMode);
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

    public void ExitApp()
    {
        Application.Quit();
    }
}
