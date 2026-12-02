using UnityEngine;
using UnityEngine.UI;
using YG;

namespace FirstGame.PlayerUI.Settings
{
    public class SettingsManager : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private GameObject _settingsPanel;
        [SerializeField] private Button _openButton;
        [SerializeField] private Button _closeButton;
        [SerializeField] private Slider _volumeSlider;

        private void Awake()
        {
            if (_openButton != null)
            {
                _openButton.onClick.AddListener(OpenSettings);
            }

            if (_closeButton != null)
            {
                _closeButton.onClick.AddListener(CloseSettings);
            }

            if (_volumeSlider != null)
            {
                _volumeSlider.onValueChanged.AddListener(SetVolume);
            }
        }

        private void Start()
        {
            if (_settingsPanel != null)
            {
                _settingsPanel.SetActive(false);
            }

            if (_volumeSlider != null)
            {
                float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
                _volumeSlider.value = savedVolume;
                AudioListener.volume = savedVolume;
            }
        }

        public void OpenSettings()
        {
            if (_settingsPanel != null)
            {
                _settingsPanel.SetActive(true);
            }
            Time.timeScale = 0f;
        }

        public void CloseSettings()
        {
            if (_settingsPanel != null)
            {
                _settingsPanel.SetActive(false);
            }
            Time.timeScale = 1f;
        }

        public void SetVolume(float value)
        {
            AudioListener.volume = value;
            PlayerPrefs.SetFloat("MasterVolume", value);
            PlayerPrefs.Save();
        }

        public void ChangeLanguageRU()
        {
            YG2.SwitchLanguage("ru");
        }

        public void ChangeLanguageEN()
        {
            YG2.SwitchLanguage("en");
        }

        public void ChangeLanguageTR()
        {
            YG2.SwitchLanguage("tr");
        }
    }
}
