using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Desktop.Controller
{
    public class DebugModeController : MonoBehaviour
    {
        [SerializeField] bool isDebugModeEnabled;
        [SerializeField] Logger logger;
        [SerializeField] PlayerInput playerInput;
        [SerializeField] UnityEvent onDebugModeEnabledEvent;
        [SerializeField] UnityEvent onDebugModeDisabledEvent;

        InputAction debugModeToggleAction;


        public event Action OnDebugModeEnabled;
        public event Action OnDebugModeDisabled;

        void Log(string message) { if (isDebugModeEnabled) logger.Log(message); }

        void Awake()
        {
            debugModeToggleAction = playerInput.actions.FindActionMap("Application").FindAction("Debug Mode Toggle");
            if (isDebugModeEnabled)
            {
                logger.Show();
            }
            else
            {
                logger.Hide();
            }
        }

        void OnEnable()
        {
            debugModeToggleAction.performed += OnDebugModeToggled;
            debugModeToggleAction.Enable();
        }

        void OnDisable()
        {
            debugModeToggleAction.performed -= OnDebugModeToggled;
            debugModeToggleAction.Disable();
        }

        void OnDebugModeToggled(InputAction.CallbackContext ctx)
        {
            ToggleDebugMode();
        }

        public void ToggleDebugMode()
        {
            if (isDebugModeEnabled)
            {
                DisableDebugMode();
            }
            else
            {
                EnableDebugMode();
            }
        }

        public void EnableDebugMode()
        {
            if (isDebugModeEnabled) { return; }

            isDebugModeEnabled = true;
            logger.Show();
            onDebugModeEnabledEvent?.Invoke();
            OnDebugModeEnabled?.Invoke();
            Log("Debug mode enabled.");
        }

        public void DisableDebugMode()
        {
            if (!isDebugModeEnabled) { return; }

            isDebugModeEnabled = false;
            logger.Hide();
            onDebugModeDisabledEvent?.Invoke();
            OnDebugModeDisabled?.Invoke();
            Log("Debug mode disabled.");
        }
    }
}