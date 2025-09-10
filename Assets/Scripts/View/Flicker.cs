using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Desktop.View
{
    public class Flicker : MonoBehaviour
    {
        [SerializeField] Image image;
        [SerializeField] float flickerDuration = 0.5f;
        [SerializeField] Color flickerColor = Color.white;

        public void StartFlickering()
        {
            image.DOColor(flickerColor, flickerDuration).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.Linear);
        }

        public void StopFlickering()
        {
            image.DOKill();
            image.color = Color.clear;
        }
    }
}