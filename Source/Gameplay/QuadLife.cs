using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QuadLife : MonoBehaviour
{
    public WordBlocker wordParent;

    private void OnDestroy()
    {
        if (!WordSelected.isQuitting)
        {
            wordParent.lifesWord.Remove(this.gameObject);
            wordParent.looseLife();
        }
    }
}
