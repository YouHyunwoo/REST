using System;
using UnityEngine;
using UnityEngine.Events;

namespace Desktop.View
{
    public class DarkModeElement : MonoBehaviour
    {
        [SerializeField] UnityEvent darkModeEnabled;
        [SerializeField] UnityEvent darkModeDisabled;

        protected bool isDarkModeEnabled;

        public event Action DarkModeEnabled;
        public event Action DarkModeDisabled;

        public void SetDarkMode(bool isDarkModeEnabled)
        {
            if (isDarkModeEnabled)
            {
                EnableDarkMode();
            }
            else
            {
                DisableDarkMode();
            }
        }

        public void ToggleDarkMode()
        {
            if (isDarkModeEnabled)
            {
                DisableDarkMode();
            }
            else
            {
                EnableDarkMode();
            }
        }

        public void EnableDarkMode()
        {
            if (isDarkModeEnabled) { return; }
            isDarkModeEnabled = true;
            OnDarkModeEnabled();
            darkModeEnabled?.Invoke();
            DarkModeEnabled?.Invoke();
        }

        public void DisableDarkMode()
        {
            if (!isDarkModeEnabled) { return; }
            isDarkModeEnabled = false;
            OnDarkModeDisabled();
            darkModeDisabled?.Invoke();
            DarkModeDisabled?.Invoke();
        }

        protected virtual void OnDarkModeEnabled() {}
        protected virtual void OnDarkModeDisabled() {}
    }
}