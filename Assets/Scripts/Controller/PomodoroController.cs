using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace Desktop.Controller
{
    public enum PomodoroState { None, Work, Break }

    public class PomodoroController : MonoBehaviour
    {
        static readonly float MinuteInSeconds = 60f;
        static readonly float[] WorkDurations = { 5f, 10f, 15f, 20f, 25f, 30f, 35f, 40f, 45f, 50f, 55f, 60f };

        [Header("Property")]
        public View.PomodoroTimerPopup pomodoroTimerView;
        public View.Flicker flicker;
        public View.RestAlarmSound alarmSound;
        public float BreakDuration = 5f;
        public float LongBreakDuration = 20f;
        public float AlarmDuration = 2.448f;

        [Header("Event")]
        public UnityEvent onPhaseChanged;

        [Header("Viewer")]
        public int CurrentDurationIndex;
        public float WorkDuration;
        public float WorkDurationSeconds;
        public float BreakDurationSeconds;
        public float LongBreakDurationSeconds;
        public float ElapsedTime;
        public PomodoroState State;
        public int CurrentPomodoroIndex;

        void Awake()
        {
            CurrentDurationIndex = 4;
            WorkDuration = WorkDurations[CurrentDurationIndex];
            WorkDurationSeconds = WorkDuration * MinuteInSeconds;
            BreakDurationSeconds = BreakDuration * MinuteInSeconds;
            LongBreakDurationSeconds = LongBreakDuration * MinuteInSeconds;
            ElapsedTime = 0f;
            State = PomodoroState.None;
        }

        void Start()
        {
            UpdateTimeLeft();
            pomodoroTimerView.ClearPomodoroProgress();
            enabled = false;
        }

        public void ChangeDuration()
        {
            CurrentDurationIndex = (CurrentDurationIndex + 1) % WorkDurations.Length;
            WorkDuration = WorkDurations[CurrentDurationIndex];
            WorkDurationSeconds = WorkDuration * MinuteInSeconds;
            UpdateTimeLeft();
        }

        public void TogglePomodoro()
        {
            if (State == PomodoroState.None)
            {
                ElapsedTime = 0f;
                CurrentPomodoroIndex = 0;
                State = PomodoroState.Work;
                pomodoroTimerView.ToggleButtonSprite(false);
                pomodoroTimerView.SetPomodoroProgressState(CurrentPomodoroIndex, 1);
                enabled = true;
            }
            else
            {
                ElapsedTime = 0f;
                CurrentPomodoroIndex = 0;
                State = PomodoroState.None;
                pomodoroTimerView.ToggleButtonSprite(true);
                pomodoroTimerView.ClearPomodoroProgress();
                UpdateTimeLeft();
                enabled = false;
            }
        }

        public void SkipPomodoro()
        {
            if (State == PomodoroState.Work)
            {
                ElapsedTime = 0f;
                State = PomodoroState.Break;
                pomodoroTimerView.SetPomodoroProgressState(CurrentPomodoroIndex, 2);
            }
            else if (State == PomodoroState.Break)
            {
                ElapsedTime = 0f;
                CurrentPomodoroIndex++;
                if (CurrentPomodoroIndex >= 4)
                {
                    pomodoroTimerView.ClearPomodoroProgress();
                    CurrentPomodoroIndex = 0;
                }
                State = PomodoroState.Work;
                pomodoroTimerView.SetPomodoroProgressState(CurrentPomodoroIndex, 1);
            }
        }

        void Update()
        {
            ElapsedTime += Time.deltaTime;

            if (State == PomodoroState.Work)
            {
                // if (ElapsedTime >= WorkDurationSeconds - 1f)
                // {
                //     // sound fade out
                // }
                if (ElapsedTime >= WorkDurationSeconds)
                {
                    ElapsedTime = 0f;
                    State = PomodoroState.Break;
                    pomodoroTimerView.SetPomodoroProgressState(CurrentPomodoroIndex, 2);
                    StartCoroutine(AlarmRoutine());
                }
            }
            else if (State == PomodoroState.Break)
            {
                var breakDurationInSeconds = CurrentPomodoroIndex < 3 ? BreakDurationSeconds : LongBreakDurationSeconds;
                // if (ElapsedTime >= breakDurationInSeconds - 1f)
                // {
                //     // sound fade out
                // }
                if (ElapsedTime >= breakDurationInSeconds)
                {
                    ElapsedTime = 0f;
                    State = PomodoroState.Work;
                    CurrentPomodoroIndex++;
                    if (CurrentPomodoroIndex >= 4)
                    {
                        pomodoroTimerView.ClearPomodoroProgress();
                        CurrentPomodoroIndex = 0;
                    }
                    pomodoroTimerView.SetPomodoroProgressState(CurrentPomodoroIndex, 1);
                    StartCoroutine(AlarmRoutine());
                }
            }

            UpdateTimeLeft();
        }

        void UpdateTimeLeft()
        {
            var durationInSeconds = State != PomodoroState.Break ? WorkDurationSeconds : (CurrentPomodoroIndex < 3 ? BreakDurationSeconds : LongBreakDurationSeconds);
            var timeLeft = durationInSeconds - ElapsedTime;
            var ratio = timeLeft / durationInSeconds;

            pomodoroTimerView.SetTimeLeftRatio(ratio);

            var minutes = ((int)timeLeft / 60).ToString("00");
            var seconds = ((int)timeLeft % 60).ToString("00");
            var formattedMinutes = $"<mspace=0.6em>{minutes:mm}</mspace>";
            var formattedSeconds = $"<mspace=0.6em>{seconds:ss}</mspace>";
            var formattedTime = $"{formattedMinutes}:{formattedSeconds}";

            pomodoroTimerView.SetTimeLeftText(formattedTime);
        }

        IEnumerator AlarmRoutine()
        {
            alarmSound.PlayAlarm();
            flicker.StartFlickering();
            yield return new WaitForSeconds(AlarmDuration);
            flicker.StopFlickering();
            alarmSound.StopAlarm();
        }
    }
}