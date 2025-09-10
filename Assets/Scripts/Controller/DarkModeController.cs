using System;
using System.Collections.Generic;
using Desktop.View;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Desktop.Controller
{
    public class DarkModeController : MonoBehaviour
    {
        [SerializeField] PlayerInput playerInput;
        [SerializeField] UnityEvent darkModeEnabled;
        [SerializeField] UnityEvent darkModeDisabled;

        bool isDarkModeEnabled;
        List<DarkModeElement> darkModeElements;

        public event Action DarkModeEnabled;
        public event Action DarkModeDisabled;

        void Awake()
        {
            var darkModeElements = FindObjectsByType<DarkModeElement>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (var element in darkModeElements)
            {
                DarkModeEnabled += element.EnableDarkMode;
                DarkModeDisabled += element.DisableDarkMode;
            }
        }

        public void AddElement(DarkModeElement element)
        {
            if (darkModeElements == null) { darkModeElements = new List<DarkModeElement>(); }
            darkModeElements.Add(element);
            DarkModeEnabled += element.EnableDarkMode;
            DarkModeDisabled += element.DisableDarkMode;
        }

        public void RemoveElement(DarkModeElement element)
        {
            if (darkModeElements == null) { return; }
            darkModeElements.Remove(element);
            DarkModeEnabled -= element.EnableDarkMode;
            DarkModeDisabled -= element.DisableDarkMode;
        }

        public void ToggleDarkMode()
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

        public void EnableDarkMode()
        {
            if (isDarkModeEnabled) { return; }

            isDarkModeEnabled = true;
            darkModeEnabled?.Invoke();
            DarkModeEnabled?.Invoke();
        }

        public void DisableDarkMode()
        {
            if (!isDarkModeEnabled) { return; }

            isDarkModeEnabled = false;
            darkModeDisabled?.Invoke();
            DarkModeDisabled?.Invoke();
        }
    }
}
