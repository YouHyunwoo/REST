using UnityEngine;

namespace Desktop.View
{
    public class RestAlarmSound : MonoBehaviour
    {
        [SerializeField] AudioSource audioSource;
        [SerializeField] float volume;

        public void PlayAlarm()
        {
            audioSource.Play();
        }

        public void StopAlarm()
        {
            audioSource.Stop();
        }
    }
}