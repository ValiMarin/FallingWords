using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using DG.Tweening;

public class ChangerWord : WordSelected
{
    [SerializeField] Image reloading;
    Sequence Fill_seq;
    protected new void Awake()
    {
        base.Awake();
        Reloading();
    }

    private void Reloading()
    {
        Fill_seq = DOTween.Sequence();
        reloading.fillAmount = 0;
        Fill_seq.Append(reloading.DOFillAmount(1, 2 + rand).SetEase(Ease.Linear)).OnComplete(Change);
    }

    private async void Change()
    {
        GetTextRandom(rand);
        textWrote.text = "";
        await UniTask.WaitForEndOfFrame();
        if (selectPanel.activeSelf)
        {
            textWrote.fontSize = textPlaceholder.fontSize;
            WordPlaceholder = textPlaceholder;
            WordWrote = textWrote;
        }
        Reloading();
    }

    protected new void OnDestroy()
    {
        base.OnDestroy();
        Fill_seq.Kill();
    }
}
