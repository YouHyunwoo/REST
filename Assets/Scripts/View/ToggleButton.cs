using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Desktop.View
{
    public class ToggleButton : DarkModeElement
    {
        [SerializeField] Button button;
        [SerializeField] Image iconImage;
        [SerializeField] bool isOn;

        [Header("Light Mode")]
        [SerializeField] Color activeButtonColorInLightMode;
        [SerializeField] Color inactiveButtonColorInLightMode;
        [SerializeField] Sprite activeIconInLightMode;
        [SerializeField] Sprite inactiveIconInLightMode;
        [SerializeField] Color activeIconColorInLightMode;
        [SerializeField] Color inactiveIconColorInLightMode;

        [Header("Dark Mode")]
        [SerializeField] Color activeButtonColorInDarkMode;
        [SerializeField] Color inactiveButtonColorInDarkMode;
        [SerializeField] Sprite activeIconInDarkMode;
        [SerializeField] Sprite inactiveIconInDarkMode;
        [SerializeField] Color activeIconColorInDarkMode;
        [SerializeField] Color inactiveIconColorInDarkMode;

        [Header("Event")]
        [SerializeField] UnityEvent onActivatedEvent;
        [SerializeField] UnityEvent onDeactivatedEvent;

        public Action onActivated;
        public Action onDeactivated;

        void Awake()
        {
            button.onClick.AddListener(Toggle);
            UpdateViews();
        }

        void Toggle()
        {
            if (!isOn)
            {
                Activate();
            }
            else
            {
                Deactivate();
            }
        }

        public void UpdateViews()
        {
            if (isOn)
            {
                ActivateViews();
            }
            else
            {
                DeactivateViews();
            }
        }

        public void Activate()
        {
            if (isOn) { return; }

            ActivateViews();
            onActivatedEvent?.Invoke();
            onActivated?.Invoke();
        }

        public void ActivateViews()
        {
            isOn = true;
            var buttonColor = isDarkModeEnabled ? activeButtonColorInDarkMode : activeButtonColorInLightMode;
            var icon = isDarkModeEnabled ? activeIconInDarkMode : activeIconInLightMode;
            var iconColor = isDarkModeEnabled ? activeIconColorInDarkMode : activeIconColorInLightMode;
            button.image.DOColor(buttonColor, 0.5f).SetEase(Ease.OutCubic);
            iconImage.sprite = icon;
            iconImage.color = iconColor;
        }

        public void Deactivate()
        {
            if (!isOn) { return; }

            DeactivateViews();
            onDeactivatedEvent?.Invoke();
            onDeactivated?.Invoke();
        }

        public void DeactivateViews()
        {
            isOn = false;
            var buttonColor = isDarkModeEnabled ? inactiveButtonColorInDarkMode : inactiveButtonColorInLightMode;
            var icon = isDarkModeEnabled ? inactiveIconInDarkMode : inactiveIconInLightMode;
            var iconColor = isDarkModeEnabled ? inactiveIconColorInDarkMode : inactiveIconColorInLightMode;
            button.image.DOColor(buttonColor, 0.5f).SetEase(Ease.OutCubic);
            iconImage.sprite = icon;
            iconImage.color = iconColor;
        }

        protected override void OnDarkModeEnabled()
        {
            UpdateViews();
        }

        protected override void OnDarkModeDisabled()
        {
            UpdateViews();
        }
    }
}