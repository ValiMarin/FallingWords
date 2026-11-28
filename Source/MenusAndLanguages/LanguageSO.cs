using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Language", menuName = "Language")]
public class LanguageSO : ScriptableObject
{
    public string[] Small;
    public string[] Medium;
    public string[] Big;
    public string[] Long;
}
