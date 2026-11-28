using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LanguageManager : MonoBehaviour
{
    [SerializeField] LanguageSO[] languages;
    [SerializeField] GameObject[] Selectors;
    [SerializeField] GameObject langueagesPanel, instructionsPanel;
    [SerializeField] TMP_Text wordDemonstration;
    [SerializeField] Button instructions;

    public static LanguageSO SelectedLanguage;
    public static int LanguageSelected;

    private Button thisBtn;
    private GameObject currentSelector;
    private string[] wordText = new string[9] { "WORD", "CUVANT", "WORT", "PAROLA", "MOT", "PALABRA", "PALAVRA", "KELIME", "ORD" };

    private void Start()
    {
        thisBtn = GetComponent<Button>();
        thisBtn.onClick.AddListener(ShowAndClosePanel);
        instructions.onClick.AddListener(ShowAndCloseInsPanel);

        SelectedLanguage = languages[LanguageSelected];
        wordDemonstration.text = wordText[LanguageSelected];
        currentSelector = Selectors[0];
        currentSelector.SetActive(false);
        currentSelector = Selectors[LanguageSelected];
        currentSelector.SetActive(true);
    }

    public void ShowAndClosePanel()
    {
        if (langueagesPanel.activeSelf)
        {
            langueagesPanel.SetActive(false);
            AudioManager.Instance.PlayEffect(3);
        }
        else
        {
            langueagesPanel.SetActive(true);
            AudioManager.Instance.PlayEffect(4);
        }
    }

    public void ShowAndCloseInsPanel()
    {
        if (instructionsPanel.activeSelf)
        {
            instructionsPanel.SetActive(false);
            AudioManager.Instance.PlayEffect(3);
        }
        else
        {
            instructionsPanel.SetActive(true);
            AudioManager.Instance.PlayEffect(4);
        }
    }

    public void ChnageLanguage(int index)
    {
        SelectedLanguage = languages[index];
        wordDemonstration.text = wordText[index];
        currentSelector.SetActive(false);
        currentSelector = Selectors[index];
        currentSelector.SetActive(true);
        LanguageSelected = index;
        AudioManager.Instance.PlayEffect(5);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (langueagesPanel.activeSelf)
                ShowAndClosePanel();
            else if (instructionsPanel.activeSelf)
                ShowAndCloseInsPanel();
            else
                Application.Quit();
        }
    }
}
