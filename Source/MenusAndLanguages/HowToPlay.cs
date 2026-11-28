using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HowToPlay : MonoBehaviour
{
    [SerializeField] GameObject[] Panels;
    [SerializeField] Button[] Buttons;

    public void SwichPanel(int index)
    {
        for (int i = 0; i < Buttons.Length; i++)
        {
            if (i == index)
            {
                Buttons[i].interactable = false;
                Panels[i].SetActive(true);
            }
            else
            {
                Buttons[i].interactable = true;
                Panels[i].SetActive(false);
            }
        }
        AudioManager.Instance.PlayEffect(3);
    }
}
