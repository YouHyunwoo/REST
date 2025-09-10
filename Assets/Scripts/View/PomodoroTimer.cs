using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Desktop.View
{
    public class PomodoroTimerPopup : MonoBehaviour
    {
        [Header("Property")]
        public CanvasGroup canvasGroup;
        public Image timeLeftImage;
        public Button ToggleButton;
        public Image ToggleButtonIconImage;
        public Sprite StartSprite;
        public Sprite StopSprite;
        public Button SkipButton;
        public TextMeshProUGUI timeLeftText;
        public PomodoroProgress[] pomodoroProgressList;

        [Header("Event")]
        [SerializeField] UnityEvent onDurationChanged;
        [SerializeField] UnityEvent onToggleButtonClicked;
        [SerializeField] UnityEvent onSkipButtonClicked;

        void Awake()
        {
            timeLeftText.GetComponent<Button>().onClick.AddListener(OnDurationChanged);
            ToggleButton.onClick.AddListener(OnToggleButtonClicked);
            SkipButton.onClick.AddListener(OnSkipButtonClicked);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            canvasGroup.alpha = 0;
            canvasGroup.DOFade(1, 0.3f);
        }

        public void Hide()
        {
            canvasGroup.DOFade(0, 0.3f).OnComplete(() =>
            {
                gameObject.SetActive(false);
            });
        }

        void OnDurationChanged() => onDurationChanged?.Invoke();
        void OnToggleButtonClicked() => onToggleButtonClicked?.Invoke();
        void OnSkipButtonClicked() => onSkipButtonClicked?.Invoke();

        public void ToggleButtonSprite(bool isStart) => ToggleButtonIconImage.sprite = isStart ? StartSprite : StopSprite;
        public void SetTimeLeftRatio(float ratio) => timeLeftImage.fillAmount = ratio;
        public void SetTimeLeftText(string text) => timeLeftText.text = text;
        public void ClearPomodoroProgress() { foreach (var progress in pomodoroProgressList) progress.SetProgress(0); }
        public void SetPomodoroProgressState(int index, int state) => pomodoroProgressList[index].SetProgress(state);
    }
}