using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

public class InfoPanel : MonoBehaviour
{
    public static bool scored, superScored, colorChanged, validate;
    public static int score, colorIndexPanel, lifes;

    private int combo = 5, comboIndex;
    private bool fullCombo;

    [SerializeField] TMP_Text scoreText;
    [SerializeField] Image panelColor;
    [SerializeField] Image fadePanel;
    [SerializeField] GameObject resetCombo;

    [SerializeField] GameObject[] comboScore = new GameObject[3];

    public static Color[] colorsList = new Color[6] { Color.red, Color.green, Color.blue, Color.cyan, Color.yellow, Color.grey };

    private void Start()
    {
        score = 0;
        scored = false;
        superScored = false;
        colorChanged = true;
        colorIndexPanel = 0;
        if (LevelsGallery.levelGallery)
        {
            if (LevelsGallery.levelNR > 16)
            {
                lifes = 10;
            }
            else if (LevelsGallery.levelNR > 10)
            {
                lifes = 8;
            }
            else if (LevelsGallery.levelNR > 4)
            {
                lifes = 5;
            }
            else
            {
                lifes = 3;
            }
        }
        else
        {
            lifes = 10;
        }

        if (LevelsGallery.multyLives)
        {
            lifes *= 3;
        }
        fadePanel.DOFade(0, 0.4f);
        AutoSelect.Instance.lives.text = lifes.ToString();
        WordSelected.isQuitting = false;
    }

    void Update()
    {
        if (scored)
        {
            Combo();
            scored = false;
            superScored = false;
        }
    }

    private void Combo()
    {
        if (superScored && !fullCombo)
        {
            if (comboIndex >= 3)
            {
                combo = 5;
                comboIndex = 0;
            }
            else
            {
                comboScore[comboIndex].SetActive(true);
            }

            combo *= 2;
            ChangeColor();
            colorChanged = true;
            comboIndex++;

            if (comboIndex >= 3)
            {
                StartCoroutine(FullCombo());
                fullCombo = true;
            }
        }
        else
        {
            if (combo != 5)
            {
                for (int i = 0; i < comboScore.Length; i++)
                {
                    comboScore[i].SetActive(false);
                }
            }
            combo = 5;
            comboIndex = 0;
            //fullCombo = false;
        }
        score += combo;
        scoreText.text = score.ToString();
    }

    private void ChangeColor()
    {
        int col = Random.Range(0, 6);
        colorIndexPanel = col;
        panelColor.color = colorsList[col];
        validate = true;
    }

    public async void BackToMenu()
    {
        Time.timeScale = 1;
        fadePanel.raycastTarget = true;
        WordSelected.isQuitting = true;
        Sequence seq = DOTween.Sequence();
        seq.Append(fadePanel.DOFade(1, 0.4f));
        AudioManager.Instance.PlayEffect(3);
        AudioManager.Instance.FadeMusic();
        string backScene = "Menu";
        if (LevelsGallery.levelGallery)
            backScene = "LevelsGallery";
        LevelsGallery.levelGallery = false;
        Ads.Instance.RequestInterstitial();

        await seq.AsyncWaitForCompletion();
        SceneManager.LoadScene(backScene);
    }

    private IEnumerator FullCombo()
    {
        comboIndex = 0;
        resetCombo.SetActive(true);
        Sequence seq = DOTween.Sequence();
        seq.Append(resetCombo.transform.DORotate(new Vector3(0, 0, -800), 1.9f).SetEase(Ease.Linear));
        yield return new WaitForSeconds(2);
        resetCombo.SetActive(false);
        for (int i = 0; i < comboScore.Length; i++)
        {
            comboScore[i].SetActive(false);
        }

        fullCombo = false;
        combo = 5;
    }
}
