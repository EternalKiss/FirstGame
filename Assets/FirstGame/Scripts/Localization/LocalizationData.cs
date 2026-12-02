using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "LocalizationData", menuName = "Localization/Language Data")]
public class LocalizationData : ScriptableObject
{
    public string LanguageCode;
    public List<LocalizationEntry> Entries = new();
}

[System.Serializable]
public struct LocalizationEntry
{
    public string Key;
    [TextArea] public string Value;
}
