using DG.Tweening;
using UnityEngine;

namespace Desktop.View
{
    public class BackgroundPopup : MonoBehaviour
    {
        [SerializeField] CanvasGroup canvasGroup;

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
    }
}