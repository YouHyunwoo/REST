using System;
using System.Diagnostics;
using System.Threading;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Desktop.Controller
{
    public class Controller : MonoBehaviour
    {
        static Mutex mutex = null;

        [SerializeField] bool debug;
        [SerializeField] Logger logger;
        [SerializeField] PlayerInput playerInput;
        [SerializeField] AttachmentController attachmentController;
        [SerializeField] DebugModeController debugModeController;
        [SerializeField] LockController lockController;
        [SerializeField] View.Fade fade;

        const string MutexName = "DesktopApplication_Mutex";
        bool createdNew;

        Model.DesktopIconMonitor desktopIconMonitor;

        void Log(string message) { if (debug) logger.Log(message); }

        void Awake()
        {
            mutex = new(true, MutexName, out createdNew);

            if (!createdNew)
            {
                KillExistingProcess();
                Thread.Sleep(500);
                mutex = new(true, MutexName, out createdNew);
            }

            Application.targetFrameRate = 30;

            fade.fadeOutAnimationFinishedEvent += OnFadeOutAnimationFinished;

            desktopIconMonitor = new();
            desktopIconMonitor.logged += Log;
            desktopIconMonitor.attachmentToggleEvent += attachmentController.ToggleAttachment;
            desktopIconMonitor.debugToggleEvent += debugModeController.ToggleDebugMode;
            desktopIconMonitor.lockToggleEvent += lockController.ToggleLock;
            desktopIconMonitor.quitEvent += Quit;

            attachmentController.OnAttached += () => desktopIconMonitor.Start(attachmentController.GetMainWindowHandle());
            attachmentController.OnDetached += () => desktopIconMonitor.Stop();
        }

        void KillExistingProcess()
        {
            string processName = Process.GetCurrentProcess().ProcessName;
            Process[] processes = Process.GetProcessesByName(processName);

            foreach (Process process in processes)
            {
                // 현재 프로세스가 아닌 다른 같은 이름의 프로세스를 종료
                if (process.Id != Process.GetCurrentProcess().Id)
                {
                    try
                    {
                        IntPtr mainWindowHandleOfProcess = process.MainWindowHandle;
                        if (mainWindowHandleOfProcess != IntPtr.Zero)
                        {
                            WinAPI.SendMessage(mainWindowHandleOfProcess, WinAPI.WM.CLOSE, IntPtr.Zero, IntPtr.Zero);

                            if (!process.WaitForExit(3000))
                            {
                                // 프로세스가 종료되지 않으면 강제 종료
                                process.Kill();
                                process.WaitForExit(1000); // 프로세스가 완전히 종료될 때까지 최대 1초 대기
                                Log($"기존 프로세스(ID: {process.Id})를 강제로 종료했습니다.");
                            }
                        }
                        else
                        {
                            process.Kill();
                            Log($"기존 프로세스(ID: {process.Id})의 메인 윈도우 핸들이 없습니다.");
                        }
                    }
                    catch (Exception e)
                    {
                        Log($"프로세스 종료 중 오류 발생: {e.Message}");
                    }
                }
            }
        }

        void OnFadeOutAnimationFinished()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        void OnDestroy()
        {
            desktopIconMonitor.Stop();
            mutex?.ReleaseMutex();
            mutex?.Dispose();
        }

        public void Quit() => fade.FadeOut();
    }
}
