using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class PanelSettings : MonoBehaviour
{
    [SerializeField] Button resume, retry, soundBtn, musicBtn;


    void Start()
    {
        resume.onClick.AddListener(Resume);
        retry.onClick.AddListener(Retry);
        soundBtn.onClick.AddListener(Sound);
        musicBtn.onClick.AddListener(Music);
        Scene thisScene = SceneManager.GetActiveScene();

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

    private void Resume()
    {
        gameObject.SetActive(false);
        Time.timeScale = 1;
        AudioManager.Instance.PlayEffect(3);
        Ads.Instance.RequestBanner();
    }

    private void Retry()
    {
        WordSelected.isQuitting = true;
        SceneManager.LoadScene("EndlessMode");
        Time.timeScale = 1;
        AudioManager.Instance.PlayEffect(3);
        Ads.Instance.RequestInterstitial();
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

}
