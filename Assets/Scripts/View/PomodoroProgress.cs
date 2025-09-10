using UnityEngine;
using UnityEngine.UI;

namespace Desktop.View
{
    public class PomodoroProgress : MonoBehaviour
    {
        public Image partialImage;
        public Image fillImage;

        public void SetProgress(int state)
        {
            if (state == 0)
            {
                partialImage.gameObject.SetActive(false);
                fillImage.gameObject.SetActive(false);
            }
            else if (state == 1)
            {
                partialImage.gameObject.SetActive(true);
                fillImage.gameObject.SetActive(false);
            }
            else if (state == 2)
            {
                partialImage.gameObject.SetActive(false);
                fillImage.gameObject.SetActive(true);
            }
            else
            {
                throw new System.ArgumentOutOfRangeException(nameof(state), state, null);
            }
        }
    }
}