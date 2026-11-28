using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class KeyboardBtn : MonoBehaviour
{
    private Button thisBtn;

    void Start()
    {
        thisBtn = GetComponent<Button>();
        thisBtn.onClick.AddListener(Click);
    }

    private void Click()
    {
        if (WordSelected.isSelected)
        {
            string currentLetters = WordSelected.WordWrote.text + this.name;
            if (WordSelected.WordPlaceholder.text.StartsWith(currentLetters))
            {
                WordSelected.WordWrote.text += this.name;

                if (WordSelected.WordPlaceholder.text == WordSelected.WordWrote.text)
                {
                    if (!WordBlocker.blocker)
                    {
                        //AutoSelect.allWords.Remove(WordSelected.wordObject.transform);
                        WordSelected.isSelected = false;
                        StartCoroutine(wait());

                        if (InfoPanel.colorIndexPanel == WordSelected.colorIndexBtn)
                        {
                            InfoPanel.superScored = true;
                            InfoPanel.scored = true;
                        }
                        else
                        {
                            InfoPanel.scored = true;
                        }
                    }
                    Destroy(WordSelected.wordObject);
                    WordSelected.WordPlaceholder.text = "";
                }
                else
                {
                    AudioManager.Instance.PlayEffect(1);
                }
            }
            else
            {
                AudioManager.Instance.PlayEffect(0);
            }
        }
        else if (Barrier.barrierSelected)
        {
            string currentLetters = Barrier.Wrote.text + this.name;
            if (Barrier.Placeholder.text.StartsWith(currentLetters))
            {
                Barrier.Wrote.text += this.name;

                if (Barrier.Placeholder.text == Barrier.Wrote.text)
                {
                    int time;
                    int.TryParse(Barrier.TimerStatic.text, out time);
                    time -= 25;
                    Barrier.TimerStatic.text = time.ToString();
                    Barrier.Wrote.text = "";
                    Barrier.Placeholder.text = LanguageManager.SelectedLanguage.Medium[Random.Range(0, 10)];
                    AudioManager.Instance.PlayEffect(6);
                }
                else
                {
                    AudioManager.Instance.PlayEffect(1);
                }
            }
            else
            {
                AudioManager.Instance.PlayEffect(0);
            }
        }
    }

    private IEnumerator wait()
    {
        yield return new WaitForEndOfFrame();
        AutoSelect.Instance.SlectNextWord();
    }
}
