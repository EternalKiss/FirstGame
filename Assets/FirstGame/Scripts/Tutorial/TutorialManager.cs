using UnityEngine;
using UnityEngine.UI;
using TMPro;
using YG;

namespace FirstGame.GameTutorial
{
    public class TutorialManager : MonoBehaviour
    {
        public static TutorialManager Instance { get; private set; }

        [Header("UI Elements")]
        [SerializeField] private GameObject _tutorialRoot;
        [SerializeField] private Image _darkOverlay;
        [SerializeField] private TMP_Text _tutorialText;
        [SerializeField] private RectTransform _handPointer;

        private int _step = 0;
        private bool _isTutorialActive = false;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void OnEnable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged += UpdateText;
            }
        }

        private void OnDisable()
        {
            if (LocalizationManager.Instance != null)
            {
                LocalizationManager.Instance.OnLanguageChanged -= UpdateText;
            }
        }

        private void Start()
        {
            YG2.saves.isTutorialCompleted = 0;

            Time.timeScale = 1f;

            if (YG2.saves.isTutorialCompleted == 1)
            {
                if (_tutorialRoot != null) _tutorialRoot.SetActive(false);
                return;
            }

            StartTutorial();
        }

        private void StartTutorial()
        {
            _isTutorialActive = true;

            if (_tutorialRoot != null) _tutorialRoot.SetActive(true);
            if (_darkOverlay != null) _darkOverlay.gameObject.SetActive(true);

            Time.timeScale = 0f;
            SetStep(1);
        }

        public void SetStep(int stepIndex)
        {
            _step = stepIndex;

            if (_handPointer != null)
            {
                _handPointer.gameObject.SetActive(_step == 1);
            }

            UpdateText();
        }
        private void UpdateText()
        {
            if (_tutorialText == null || LocalizationManager.Instance == null) return;

            string key = "";

            switch (_step)
            {
                case 1: key = "tut_step_1"; break;
                case 2: key = "tut_step_2"; break;
                case 3: key = "tut_step_3"; break;
                case 4: key = "tut_step_4"; break;
                default: _tutorialText.text = ""; return;
            }

            _tutorialText.text = LocalizationManager.Instance.GetText(key);
        }

        public void OnPlayerMoved()
        {
            if (!_isTutorialActive) return;

            if (_step == 1)
            {
                Time.timeScale = 1f;
                if (_darkOverlay != null) _darkOverlay.gameObject.SetActive(false);
                SetStep(2);
            }
        }

        public void OnTreeChopped()
        {
            if (!_isTutorialActive) return;
            if (_step == 2) SetStep(3);
        }

        public void OnBaseEntered()
        {
            if (!_isTutorialActive) return;
            if (_step == 3) SetStep(4);
        }

        public void OnUpgradePurchased()
        {
            if (!_isTutorialActive) return;

            if (_step == 4)
            {
                CompleteTutorial();
            }
        }

        public void SkipTutorial()
        {
            if (!_isTutorialActive) return;
            CompleteTutorial();
        }

        private void CompleteTutorial()
        {
            _isTutorialActive = false;

            if (_tutorialRoot != null) _tutorialRoot.SetActive(false);
            Time.timeScale = 1f;

            YG2.saves.isTutorialCompleted = 1;
            YG2.SaveProgress();
        }
    }
}