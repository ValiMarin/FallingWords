using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using DG.Tweening;
using UnityEngine.SceneManagement;

public class LongWordSelected : WordSelected
{
    protected new void Start()
    {
        thisBtn = GetComponent<Button>();
        thisImage = GetComponent<Image>();
        thisImage.color = InfoPanel.colorsList[randomColor];
        thisBtn.onClick.AddListener(Select);

        textPlaceholder.text = LanguageManager.SelectedLanguage.Long[Random.Range(0, 7)];
        thisBtn.image.rectTransform.sizeDelta = new Vector2(280, 48);
        var sh = FallingVFX.shape;
        sh.scale *= 2f;

        seq = DOTween.Sequence();
        seq.Append(transform.DOLocalMoveY(0, 100).SetEase(Ease.Linear)).OnComplete(GameOver);
    }
}
