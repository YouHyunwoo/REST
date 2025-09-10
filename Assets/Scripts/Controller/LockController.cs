using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Desktop.Controller
{
    public class LockController : MonoBehaviour
    {
        [SerializeField] PlayerInput playerInput;
        [SerializeField] Image lockCoverImage;
        [SerializeField] UnityEvent onLockedEvent;
        [SerializeField] UnityEvent onUnlockedEvent;

        InputAction lockToggleAction;

        bool isLocked;

        public event Action OnLocked;
        public event Action OnUnlocked;

        void Awake()
        {
            lockToggleAction = playerInput.actions.FindActionMap("Application").FindAction("Lock Toggle");
        }

        void OnEnable()
        {
            lockToggleAction.performed += OnLockToggled;
            lockToggleAction.Enable();
        }

        void OnDisable()
        {
            lockToggleAction.performed -= OnLockToggled;
            lockToggleAction.Disable();
        }

        void OnLockToggled(InputAction.CallbackContext context) => ToggleLock();

        public void ToggleLock()
        {
            if (!isLocked)
            {
                Lock();
            }
            else
            {
                Unlock();
            }
        }

        public void Lock()
        {
            if (isLocked) { return; }

            isLocked = true;
            lockCoverImage.gameObject.SetActive(true);
            OnLocked?.Invoke();
            onLockedEvent?.Invoke();
        }

        public void Unlock()
        {
            if (!isLocked) { return; }

            isLocked = false;
            lockCoverImage.gameObject.SetActive(false);
            OnUnlocked?.Invoke();
            onUnlockedEvent?.Invoke();
        }
    }
}