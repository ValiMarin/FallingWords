using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using DG.Tweening;
using Cysharp.Threading.Tasks;

public class Barrier : MonoBehaviour
{
    [SerializeField] TMP_Text TextPlaceholder;
    [SerializeField] TMP_Text TextWrote;
    public TMP_Text Timer;
    [SerializeField] GameObject selectPanel;
    [SerializeField] bool right;

    private Button thisBtn;
    private Vector2 inactivePosition;
    private Sequence seq;

    public static TMP_Text Placeholder;
    public static TMP_Text Wrote;
    public static TMP_Text TimerStatic;
    public static bool barrierSelected;

    void Start()
    {
        thisBtn = GetComponent<Button>();
        thisBtn.onClick.AddListener(BarrierSelected);
        if (right)
            inactivePosition = new Vector2(-Screen.width, transform.position.y);
        else
            inactivePosition = new Vector2(Screen.width * 2, transform.position.y);
        transform.position = inactivePosition;
        TextPlaceholder.text = LanguageManager.SelectedLanguage.Medium[Random.Range(0, 10)];
    }

    private void BarrierSelected()
    {
        TextWrote.fontSize = TextPlaceholder.fontSize;
        Placeholder = TextPlaceholder;
        Wrote = TextWrote;
        barrierSelected = true;
        if (WordSelected.SelectorPanel != null)
        {
            WordSelected.SelectorPanel.SetActive(false);
        }
        selectPanel.SetActive(true);
        WordSelected.SelectorPanel = selectPanel;
        TimerStatic = Timer;
        WordSelected.isSelected = false;
        if (!AudioManager.Instance.EffectsSource.isPlaying)
            AudioManager.Instance.PlayEffect(5);
    }

    public void Actions(int time)
    {
        seq = DOTween.Sequence();
        if (right)
            seq.Append(transform.DOMoveX(0, 5).SetEase(Ease.Linear));
        else
            seq.Append(transform.DOMoveX(Screen.width, 5).SetEase(Ease.Linear));
        TextWrote.text = "";
        thisBtn.interactable = true;
        StartCoroutine(TimerCount(time));
    }

    private IEnumerator TimerCount(int time)
    {
        Timer.text = time.ToString();
        while (Timer.text != "0")
        {
            yield return new WaitForSeconds(1);
            int.TryParse(Timer.text, out time);
            time--;
            Timer.text = time.ToString();
            if (time <= 0)
            {
                Timer.text = "0";
                if (selectPanel.activeSelf)
                    AutoSelect.Instance.SlectNextWord();
            }
        }
        seq = DOTween.Sequence();
        if (right)
            seq.Append(transform.DOMoveX(-Screen.width, 3).SetEase(Ease.Linear));
        else
            seq.Append(transform.DOMoveX(Screen.width * 2, 3).SetEase(Ease.Linear));

        thisBtn.interactable = false;
    }
}
