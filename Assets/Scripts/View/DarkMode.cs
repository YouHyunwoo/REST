using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

namespace Desktop.View
{
    public class DarkMode : MonoBehaviour
    {
        [SerializeField] Image backgroundImage;
        [SerializeField] Image lightIconImage;
        [SerializeField] Image darkIconImage;

        public void SetDarkMode(bool isDarkModeEnabled)
        {
            backgroundImage.DOColor(isDarkModeEnabled ? new Color(0.1f, 0.1f, 0.1f) : new Color(0.95f, 0.95f, 0.95f), 0.3f);
            lightIconImage.DOFade(isDarkModeEnabled ? 0 : 1, 0.3f);
            darkIconImage.DOFade(isDarkModeEnabled ? 1 : 0, 0.3f);
        }
    }
}