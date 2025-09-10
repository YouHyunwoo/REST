using TMPro;
using UnityEngine;

public class TimeController : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI dateText;
    [SerializeField] TextMeshProUGUI timeText;

    void Update()
    {
        // Get the current date and time
        System.DateTime currentDateTime = System.DateTime.Now;

        // Format the date and time as desired
        string formattedDate = currentDateTime.ToString("yyyy년 MM월 dd일");
        string formattedHours = $"<mspace=0.6em>{currentDateTime:HH}</mspace>";
        string formattedMinutes = $"<mspace=0.6em>{currentDateTime:mm}</mspace>";
        string formattedSeconds = $"<mspace=0.6em>{currentDateTime:ss}</mspace>";
        string formattedTime = $"{formattedHours}:{formattedMinutes}:{formattedSeconds}";

        // Update the text components with the formatted date and time
        dateText.text = formattedDate;
        timeText.text = formattedTime;
    }
}