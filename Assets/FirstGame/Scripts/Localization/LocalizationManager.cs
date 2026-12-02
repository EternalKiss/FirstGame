using System;
using UnityEngine;
using YG;

public class LocalizationManager : MonoBehaviour
{
    public static LocalizationManager Instance;
    [SerializeField] private LocalizationData[] _allLanguages;
    private LocalizationData _currentLanguage;

    public event Action OnLanguageChanged;

    private void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else { Destroy(gameObject); return; }

        YG2.onSwitchLang += SetLanguage;
        SetLanguage(YG2.lang);
    }

    public void SetLanguage(string langCode)
    {
        foreach (var lang in _allLanguages)
        {
            if (lang.LanguageCode == langCode) { _currentLanguage = lang; break; }
        }

        if (_currentLanguage == null && _allLanguages.Length > 0)
            _currentLanguage = _allLanguages[0];

        OnLanguageChanged?.Invoke();
    }

    public string GetText(string key)
    {
        if (_currentLanguage == null)
        {
            Debug.LogError("[Loc] КРИТИЧЕСКАЯ ОШИБКА: _currentLanguage is NULL!");
            return key;
        }

        var entry = _currentLanguage.Entries.Find(e => e.Key == key);

        if (entry.Value == null)
        {
            Debug.LogWarning($"[Loc] КЛЮЧ НЕ НАЙДЕН: '{key}' в словаре '{_currentLanguage.LanguageCode}'");
        }

        return entry.Value ?? key;
    }
}
