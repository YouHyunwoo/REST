using System;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace Desktop.Controller
{
    public class AttachmentController : MonoBehaviour
    {
        [SerializeField] bool debug;
        [SerializeField] Logger logger;
        [SerializeField] PlayerInput playerInput;
        [SerializeField] UnityEvent onAttachedEvent;
        [SerializeField] UnityEvent onDetachedEvent;

        InputAction attachmentToggleAction;
        Model.Window window;
        bool isAttached;

        void Log(string message) { if (debug) logger.Log(message); }

        public Action OnAttached;
        public Action OnDetached;

        void Awake()
        {
            attachmentToggleAction = playerInput.actions.FindActionMap("Application").FindAction("Attachment Toggle");

            window = new();
            window.logged += Log;

            var isSuccess = window.Initialize(Application.productName);
            if (!isSuccess) { return; }

            // Attach();
        }

        void OnEnable()
        {
            attachmentToggleAction.performed += OnAttachmentToggled;
            attachmentToggleAction.Enable();
        }

        void OnDisable()
        {
            attachmentToggleAction.performed -= OnAttachmentToggled;
            attachmentToggleAction.Disable();
        }

        void OnDestroy()
        {
            window.ClearDesktop();
        }

        void OnAttachmentToggled(InputAction.CallbackContext ctx)
        {
#if UNITY_EDITOR
            Log("Unity Editor에서는 Toggle Attachment 이벤트가 발생하지 않음");
#elif UNITY_STANDALONE_WIN
            if (ctx.action.triggered) { ToggleAttachment(); }
#else
            Log("Windows를 제외한 플랫폼에서는 Toggle Attachment 이벤트가 발생하지 않음");
#endif
        }

        public IntPtr GetMainWindowHandle() => window.mainWindowHandle;

        public void ToggleAttachment()
        {
            if (isAttached)
            {
                Detach();
            }
            else
            {
                Attach();
            }
        }

        public void Attach()
        {
            if (isAttached) { return; }

            isAttached = true;
            window.AttachToDesktop();
            onAttachedEvent?.Invoke();
            OnAttached?.Invoke();
            Log("Attached to Desktop");
        }

        public void Detach()
        {
            if (!isAttached) { return; }

            isAttached = false;
            window.DetachFromDesktop();
            onDetachedEvent?.Invoke();
            OnDetached?.Invoke();
            Log("Detached to Desktop");
        }
    }
}