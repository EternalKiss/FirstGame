using FirstGame.Players.Abilities;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FirstGame.PlayerUI
{
    public class AbilityCardView : MonoBehaviour
    {
        [SerializeField] private Image _icon;
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private Button _selectButton;

        private AbilityBase _ability;
        private Action<AbilityBase> _onSelected;
        private string _currentNameKey;
        private string _currentDescKey;

        private void Awake()
        {
            if (_selectButton != null)
            {
                _selectButton.onClick.AddListener(HandleClick);
            }
        }

        private void OnEnable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged += UpdateLocalizationTexts;
            }
        }

        private void OnDisable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -= UpdateLocalizationTexts;
            }
        }

        private void OnDestroy()
        {
            if (_selectButton != null)
            {
                _selectButton.onClick.RemoveListener(HandleClick);
            }
        }

        public void Setup(AbilityBase ability, string nameKey, string descKey, Sprite icon, Action<AbilityBase> onSelected)
        {
            _ability = ability;
            _onSelected = onSelected;
            _currentNameKey = nameKey;
            _currentDescKey = descKey;

            if (_icon != null && icon != null)
            {
                _icon.sprite = icon;
            }

            UpdateLocalizationTexts();
        }

        private void UpdateLocalizationTexts()
        {
            if (LocalizationManager.Instance == null) return;

            if (_nameText != null)
            {
                _nameText.text = LocalizationManager.Instance.GetText(_currentNameKey);
            }

            if (_descriptionText != null)
            {
                _descriptionText.text = LocalizationManager.Instance.GetText(_currentDescKey);
            }
        }

        private void HandleClick()
        {
            _onSelected?.Invoke(_ability);
        }
    }
}
