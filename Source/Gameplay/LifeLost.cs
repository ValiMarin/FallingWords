using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Threading.Tasks;
using System;

public class LifeLost : MonoBehaviour
{
    private static Image thisIMG;

    void Start()
    {
        thisIMG = GetComponent<Image>();
    }

    public static async void  redFlash()
    {
        thisIMG.enabled = true;
        await UniTask.Delay(TimeSpan.FromSeconds(0.1f), ignoreTimeScale: false);
        thisIMG.enabled = false;
    }
}
