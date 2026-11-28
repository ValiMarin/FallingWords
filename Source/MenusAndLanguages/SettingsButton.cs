using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SettingsButton : MonoBehaviour
{
    [SerializeField] GameObject PanelSettings;
    [SerializeField] Button AutoSelectBtn;
    private Button thisBtn;

    private void Start()
    {
        thisBtn = GetComponent<Button>();
        thisBtn.onClick.AddListener(ShowPanel);
        AutoSelectBtn.onClick.AddListener(SelectAgain);
    }

    private void ShowPanel()
    {
        PanelSettings.SetActive(true);
        AudioManager.Instance.PlayEffect(4);
        Ads.Instance.DestroyBanner();
        Time.timeScale = 0;
    }

    private void SelectAgain()
    {
        AutoSelect.Instance.SlectNextWord();
    }
}
