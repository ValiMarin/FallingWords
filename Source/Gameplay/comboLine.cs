using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class comboLine : MonoBehaviour
{
    [SerializeField] TMP_Text txt;
    [SerializeField] string message;

    private void OnEnable()
    {
        txt.text = message;
        StartCoroutine(printCooldown());
    }

    private IEnumerator printCooldown()
    {
        yield return new WaitForSeconds(1);
        txt.text = "";
    }
}
