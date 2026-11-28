using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;

public class WordBlocker : WordSelected
{
    public List<GameObject> lifesWord = new List<GameObject>();

    public static bool blocker;
    private bool isOver;

    public override void Select()
    {
        base.Select();
        if (lifesWord.Count > 1)  
        {
            wordObject = lifesWord[0];
            blocker = true;
        }
    }

    protected override void go(int speed)
    {
        seq = DOTween.Sequence();
        seq.Append(transform.DOLocalMoveY(0, 30 + 25 * speed).SetEase(Ease.Linear)).OnComplete(GameOver);
    }

    protected new void GameOver()
    {
        base.GameOver();
        isOver = true;
    }

    public async void looseLife()
    {
        if (!isOver)
        {
            if (lifesWord.Count > 1)
            {
                wordObject = lifesWord[0];
            }
            else
            {
                blocker = false;
                wordObject = this.gameObject;
            }

            GetTextRandom(rand);
            textWrote.text = "";

            await UniTask.WaitForEndOfFrame();
            textWrote.fontSize = textPlaceholder.fontSize;
            WordPlaceholder = textPlaceholder;
            WordWrote = textWrote;
            AudioManager.Instance.PlayEffect(6);
        }
    }
}
