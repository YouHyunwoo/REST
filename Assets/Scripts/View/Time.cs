using TMPro;
using UnityEngine;

namespace Desktop.View
{
    public class TimeView : DarkModeElement
    {
        [Header("View")]
        [SerializeField] TextMeshProUGUI dateText;
        [SerializeField] TextMeshProUGUI timeText;
        [SerializeField] Color lightModeTextColor = Color.white;
        [SerializeField] Color darkModeTextColor = Color.black;

        protected override void OnDarkModeEnabled()
        {
            dateText.color = darkModeTextColor;
            timeText.color = darkModeTextColor;
        }

        protected override void OnDarkModeDisabled()
        {
            dateText.color = lightModeTextColor;
            timeText.color = lightModeTextColor;
        }
    }
}