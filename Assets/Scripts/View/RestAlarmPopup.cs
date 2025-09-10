using DG.Tweening;
using TMPro;
using UnityEngine;

namespace Desktop.View
{
    public class RestAlarmPopup : MonoBehaviour
    {
        [SerializeField] RectTransform rectTransform;
        [SerializeField] CanvasGroup canvasGroup;
        [SerializeField] TextMeshProUGUI phraseText;
        [SerializeField] ToggleButton waterBorderButton;
        [SerializeField] ToggleButton eyeBorderButton;
        [SerializeField] ToggleButton exerciseBorderButton;
        [SerializeField] float fadeDuration = 0.5f;

        public void SetPhrase(string phrase) => phraseText.text = phrase;

        public void Show()
        {
            waterBorderButton.Deactivate();
            eyeBorderButton.Deactivate();
            exerciseBorderButton.Deactivate();

            transform.gameObject.SetActive(true);
            canvasGroup.alpha = 0;
            rectTransform.anchoredPosition = new Vector2(0, rectTransform.anchoredPosition.y - 20);
            DOTween.Sequence()
                .Append(canvasGroup.DOFade(1, fadeDuration).SetEase(Ease.OutCubic))
                .Join(rectTransform.DOAnchorPosY(0, fadeDuration).SetEase(Ease.OutCubic));
        }

        public void Hide()
        {
            DOTween.Sequence()
                .Append(canvasGroup.DOFade(0, fadeDuration).SetEase(Ease.OutCubic))
                .Join(rectTransform.DOAnchorPosY(rectTransform.anchoredPosition.y - 20, fadeDuration).SetEase(Ease.OutCubic))
                .OnComplete(() =>
                {
                    transform.gameObject.SetActive(false);
                    waterBorderButton.Deactivate();
                    eyeBorderButton.Deactivate();
                    exerciseBorderButton.Deactivate();
                });
        }
    }
}