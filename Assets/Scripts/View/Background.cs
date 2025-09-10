using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Desktop.View
{
    public class Background : DarkModeElement
    {
        [Header("View")]
        [SerializeField] Image lightModeImage;
        [SerializeField] Image darkModeImage;
        [SerializeField] GameObject loadingView;
        [SerializeField] GameObject errorView;

        public void SetLightModeSprite(Sprite sprite)
        {
            lightModeImage.sprite = sprite;
        }

        public void SetDarkModeSprite(Sprite sprite)
        {
            darkModeImage.sprite = sprite;
        }

        public void UpdateImage()
        {
            if (isDarkModeEnabled)
            {
                OnDarkModeEnabled();
            }
            else
            {
                OnDarkModeDisabled();
            }
        }

        public void ToggleSprite()
        {
            if (isDarkModeEnabled)
            {
                OnDarkModeDisabled();
            }
            else
            {
                OnDarkModeEnabled();
            }
        }

        public void ShowLoading()
        {
            loadingView.SetActive(true);
            errorView.SetActive(false);
            lightModeImage.DOFade(0, 0.3f);
            darkModeImage.DOFade(0, 0.3f);
        }

        public void HideLoading()
        {
            loadingView.SetActive(false);
        }

        public void ShowError()
        {
            loadingView.SetActive(false);
            errorView.SetActive(true);
        }

        public void HideError()
        {
            errorView.SetActive(false);
        }

        protected override void OnDarkModeEnabled()
        {
            lightModeImage.gameObject.SetActive(true);
            darkModeImage.gameObject.SetActive(true);
            lightModeImage.DOFade(0, 1f);
            darkModeImage.DOFade(1, 1f);
        }

        protected override void OnDarkModeDisabled()
        {
            lightModeImage.gameObject.SetActive(true);
            darkModeImage.gameObject.SetActive(true);
            lightModeImage.DOFade(1, 1f);
            darkModeImage.DOFade(0, 1f);
        }
    }
}