using System.Collections;
using UnityEngine;

namespace Desktop.Controller
{
    public class RestAlarmController : MonoBehaviour
    {
        [SerializeField] Data.Phrase phraseData;
        [SerializeField] View.Flicker flicker;
        [SerializeField] View.RestAlarmSound alarmSound;
        [SerializeField] View.RestAlarmPopup alarmPopup;
        [SerializeField] float alarmInterval;
        [SerializeField] float alarmDuration;
        [SerializeField] View.ToggleButton waterBorderButton;
        [SerializeField] View.ToggleButton eyeBorderButton;
        [SerializeField] View.ToggleButton exerciseBorderButton;

        bool isActive;
        int taskMask;

        void Awake()
        {
            waterBorderButton.onActivated += () => OnButtonActivated(0);
            waterBorderButton.onDeactivated += () => OnButtonDeactivated(0);
            eyeBorderButton.onActivated += () => OnButtonActivated(1);
            eyeBorderButton.onDeactivated += () => OnButtonDeactivated(1);
            exerciseBorderButton.onActivated += () => OnButtonActivated(2);
            exerciseBorderButton.onDeactivated += () => OnButtonDeactivated(2);
        }

        void OnButtonActivated(int task)
        {
            taskMask |= 1 << task;

            if (taskMask == 7)
            {
                waterBorderButton.Deactivate();
                eyeBorderButton.Deactivate();
                exerciseBorderButton.Deactivate();
                Deactivate();
                Activate();
            }
        }

        void OnButtonDeactivated(int task)
        {
            taskMask &= ~(1 << task);
        }

        public void Activate()
        {
            StartCoroutine(AlarmRoutine());
        }

        IEnumerator AlarmRoutine()
        {
            isActive = true;

            var time = Time.time;
            var waitingForSeconds = new WaitForSeconds(1f);

            while (isActive)
            {
                if (Time.time - time > alarmInterval)
                {
                    time = Time.time;
                    alarmPopup.SetPhrase(phraseData.phrases[Random.Range(0, phraseData.phrases.Length)]);
                    alarmPopup.Show();
                    alarmSound.PlayAlarm();
                    flicker.StartFlickering();
                    yield return new WaitForSeconds(alarmDuration);
                    flicker.StopFlickering();
                    alarmSound.StopAlarm();
                    alarmPopup.Hide();
                }

                yield return waitingForSeconds;
            }

            isActive = false;
        }

        public void Deactivate()
        {
            StopAllCoroutines();
            isActive = false;
            taskMask = 0;
            flicker.StopFlickering();
            alarmSound.StopAlarm();
            alarmPopup.Hide();
        }
    }
}