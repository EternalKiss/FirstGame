using FirstGame.Common;
using FirstGame.Players.Level;
using TMPro;
using UnityEngine;

namespace FirstGame.PlayerUI
{
    public class LevelTextViewer : MonoBehaviour
    {
        [SerializeField] private Experience _experience;
        [SerializeField] private TMP_Text _levelText;

        private readonly UniversalEventBinder _eventBinder = new UniversalEventBinder();
        private int _currentLevel = 1;

        private void Awake()
        {
            if (_experience == null)
            {
                _experience = GetComponentInParent<Experience>();
            }
        }

        private void OnEnable()
        {
            if (_experience == null) return;

            _eventBinder.Bind<int>(
                callback => _experience.OnLevelUp += callback,
                callback => _experience.OnLevelUp -= callback,
                HandleLevelUp);

            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged += UpdateText;
            }

            HandleLevelUp(_experience.CurrentLevel);
        }

        private void OnDisable()
        {
            _eventBinder.UnbindAll();

            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -= UpdateText;
            }
        }

        private void HandleLevelUp(int level)
        {
            _currentLevel = level;
            UpdateText();
        }

        private void UpdateText()
        {
            if (_levelText == null) return;

            string lvlPrefix = "LVL";
            if (LocalizationManager.Instance != null)
            {
                lvlPrefix = LocalizationManager.Instance.GetText("ui_lvl");
            }

            _levelText.text = $"{lvlPrefix} {_currentLevel}";
        }
    }
}