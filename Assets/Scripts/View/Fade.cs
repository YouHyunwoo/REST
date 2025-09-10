using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Desktop.View
{
    public class Fade : MonoBehaviour
    {
        [SerializeField] Image image;

        public Action fadeInAnimationFinishedEvent;
        public Action fadeOutAnimationFinishedEvent;

        public void FadeIn(float duration = 0.5f)
        {
            if (image == null) { return; }
            image.gameObject.SetActive(true);
            image.DOFade(0, duration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                image.gameObject.SetActive(false);
                fadeInAnimationFinishedEvent?.Invoke();
            });
        }

        public void FadeOut(float duration = 0.5f)
        {
            if (image == null) { return; }
            image.gameObject.SetActive(true);
            image.DOFade(1, duration).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                fadeOutAnimationFinishedEvent?.Invoke();
            });
        }
    }
}