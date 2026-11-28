using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class WordSelected : MonoBehaviour
{
    public static TMP_Text WordPlaceholder;
    public static TMP_Text WordWrote;
    public static GameObject wordObject, SelectorPanel;
    public static bool isSelected;
    public static bool isQuitting;
    public static int colorIndexBtn;

    protected Button thisBtn;
    protected Image thisImage;
    protected Sequence seq;

    protected int randomColor;
    protected int rand;

    public TMP_Text textWrote;
    public TMP_Text textPlaceholder;
    public GameObject selectPanel, explosion;
    public ParticleSystem FallingVFX;

    private string messageWord;
    private bool lostLive;

    protected void Awake()
    {
        randomColor = Random.Range(0, 6);
        if (InfoPanel.colorChanged) 
        {
            randomColor = InfoPanel.colorIndexPanel;
            InfoPanel.colorChanged = false;
        }
        AutoSelect.allWords.Add(this.transform);
        //isQuitting = false;
    }

    protected void Start()
    {
        thisBtn = GetComponent<Button>();
        thisImage = GetComponent<Image>();
        thisImage.color = InfoPanel.colorsList[randomColor];
        thisBtn.onClick.AddListener(Select);

        rand = Random.Range(1, 4);
        GetTextRandom(rand);
        go(rand);
    }

    protected void GetTextRandom(int rand)
    {
        if (rand == 1)
        {
            messageWord = LanguageManager.SelectedLanguage.Small[Random.Range(0, 10)];
            thisBtn.image.rectTransform.sizeDelta = new Vector2(90, 48);
            var sh = FallingVFX.shape;
            sh.scale /= 2;
        }
        else if (rand == 2)
        {
            messageWord = LanguageManager.SelectedLanguage.Medium[Random.Range(0, 10)];
            thisBtn.image.rectTransform.sizeDelta = new Vector2(140, 48);
        }
        else if (rand == 3)
        {
            messageWord = LanguageManager.SelectedLanguage.Big[Random.Range(0, 10)];
            thisBtn.image.rectTransform.sizeDelta = new Vector2(210, 48);
            var sh = FallingVFX.shape;
            sh.scale *= 1.3f;
        }
        
        textPlaceholder.text = messageWord;
    }

    public virtual void Select()
    {
        textWrote.fontSize = textPlaceholder.fontSize;
        WordPlaceholder = textPlaceholder;
        WordWrote = textWrote;
        colorIndexBtn = randomColor;
        wordObject = this.gameObject;
        isSelected = true;
        WordBlocker.blocker = false;
        if (SelectorPanel != null)
        {
            SelectorPanel.SetActive(false);
        }
        selectPanel.SetActive(true);
        SelectorPanel = selectPanel;
        transform.SetAsLastSibling();
        if (!AudioManager.Instance.EffectsSource.isPlaying)
            AudioManager.Instance.PlayEffect(5);
        Barrier.barrierSelected = false;
    }

    protected virtual void go(int speed)
    {
        seq = DOTween.Sequence();
        seq.Append(transform.DOLocalMoveY(0, 15 + 20 * speed).SetEase(Ease.Linear)).OnComplete(GameOver);
    }

    protected void OnDestroy()
    {
        seq.Kill();
        AutoSelect.allWords.Remove(this.transform);
        if (!isQuitting)
        {
            explosion.SetActive(true);
            explosion.transform.SetParent(transform.parent);
            Destroy(explosion, 3);
            if (lostLive)
            {
                AudioManager.Instance.PlayEffect(11);
                lostLive = false;
            }
            else
                AudioManager.Instance.PlayEffect(2); 
        }
    }

    protected void GameOver()
    {
        InfoPanel.lifes--;
        lostLive = true;
        Destroy(this.gameObject);
        //AutoSelect.allWords.Remove(this.transform);
        AutoSelect.Instance.lives.text = InfoPanel.lifes.ToString();
        InfoPanel.score -= 30;
        InfoPanel.scored = true;

        if (InfoPanel.lifes <= 0)
        {
            //isQuitting = true;
            AutoSelect.Instance.Rewards();
        }
        else
        {
            LifeLost.redFlash();
        }
    }

    private void OnApplicationQuit()
    {
        isQuitting = true;
    }
}
