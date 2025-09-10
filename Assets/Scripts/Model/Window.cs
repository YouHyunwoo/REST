using System;
using System.Diagnostics;

namespace Desktop.Model
{
    public class Window
    {
        public IntPtr mainWindowHandle;
        IntPtr programManagerWindowHandle;
        IntPtr shellDllWindowHandle;
        IntPtr desktopIconViewWindowHandle;
        IntPtr attachmentTargetWindowHandle;
        uint mainWindowStyle;

        public Action<string> logged;

        public bool Initialize(string applicationProductName)
        {
#if UNITY_EDITOR
            logged?.Invoke("Unity Editor에서는 Initialize가 호출되지 않음");
            return false;
#elif UNITY_STANDALONE_WIN
            var isSuccess = LowerProcessPriority();
            if (!isSuccess) { logged?.Invoke("Failed to lower process priority. Done."); return false; }

            isSuccess = FindWindowHandle();
            if (!isSuccess) { logged?.Invoke("Failed to get window handle. Done."); return false; }

            isSuccess = SetWindowStyle(out mainWindowStyle);
            if (!isSuccess) { logged?.Invoke("Failed to set window style. Done."); return false; }

            isSuccess = FindDesktopWindowHandle();
            if (!isSuccess) { logged?.Invoke("Failed to find desktop window handle. Done."); return false; }

            isSuccess = SetFullscreen();
            if (!isSuccess) { logged?.Invoke("Failed to set fullscreen. Done."); return false; }

            logged?.Invoke("Window initialized successfully.");
            return true;
#else
            logged?.Invoke("Windows를 제외한 플랫폼에서는 Initialize가 호출되지 않음");
            return false;
#endif
        }

        bool LowerProcessPriority()
        {
            var processHandle = WinAPI.GetCurrentProcess();
            if (processHandle == IntPtr.Zero) { return false; }

            WinAPI.SetPriorityClass(processHandle, 0x00004000); // TODO: 플래그로 변경 -> BELOW_NORMAL_PRIORITY_CLASS
            return true;
        }

        int processId;
        bool FindWindowHandle()
        {
            processId = Process.GetCurrentProcess().Id;
            WinAPI.EnumWindows(EnumWindowsToFindMainWindow, IntPtr.Zero);
            logged?.Invoke($"Process ID: {processId} - Main Window Handle: {mainWindowHandle}");
            return mainWindowHandle != IntPtr.Zero;
        }

        bool EnumWindowsToFindMainWindow(IntPtr windowHandle, IntPtr lParam)
        {
            WinAPI.GetWindowThreadProcessId(windowHandle, out var windowProcessId);
            if (windowProcessId != processId) { return true; } // 프로세스 ID가 일치하지 않으면 계속 진행합니다.

            mainWindowHandle = windowHandle;

            return false;
        }

        bool SetWindowStyle(out uint mainWindowStyle)
        {
            mainWindowStyle = WinAPI.GetWindowLong(mainWindowHandle, WinAPI.GWL.STYLE);
            if (mainWindowStyle == 0) { return false; }

            mainWindowStyle = mainWindowStyle | WinAPI.WS.SIZEBOX | WinAPI.WS.MAXIMIZEBOX;

            WinAPI.SetWindowLong(mainWindowHandle, WinAPI.GWL.STYLE, mainWindowStyle);
            WinAPI.SetWindowPos(mainWindowHandle, IntPtr.Zero, 0, 0, 0, 0,
                WinAPI.SWP.NOMOVE | WinAPI.SWP.NOSIZE | WinAPI.SWP.NOZORDER | WinAPI.SWP.FRAMECHANGED);
            return true;
        }

        bool FindDesktopWindowHandle()
        {
            programManagerWindowHandle = WinAPI.FindWindow("Progman", null);
            if (programManagerWindowHandle == IntPtr.Zero) { return false; }

            WinAPI.SendMessageTimeout(programManagerWindowHandle, 0x052C, IntPtr.Zero, IntPtr.Zero, WinAPI.SMTO.NORMAL, 1000, out IntPtr _);
            WinAPI.EnumWindows(EnumWindowsToFindDesktopWindow, programManagerWindowHandle);

            return desktopIconViewWindowHandle != IntPtr.Zero && attachmentTargetWindowHandle != IntPtr.Zero;
        }

        bool EnumWindowsToFindDesktopWindow(IntPtr windowHandle, IntPtr lParam)
        {
            var shellDllWindowHandle = WinAPI.FindWindowEx(windowHandle, IntPtr.Zero, "SHELLDLL_DefView", null);
            if (shellDllWindowHandle != IntPtr.Zero)
            {
                this.shellDllWindowHandle = shellDllWindowHandle;
                desktopIconViewWindowHandle = WinAPI.FindWindowEx(shellDllWindowHandle, IntPtr.Zero, null, "FolderView");
                attachmentTargetWindowHandle = WinAPI.FindWindowEx(IntPtr.Zero, windowHandle, "WorkerW", null);
                return false; // 핸들이 일치하면 EnumWindows를 중지합니다.
            }

            return true; // 핸들이 일치하지 않으면 계속 진행합니다.
        }

        bool SetFullscreen()
        {
            int width = WinAPI.GetSystemMetrics(WinAPI.SM.CXSCREEN);
            int height = WinAPI.GetSystemMetrics(WinAPI.SM.CYSCREEN);

            int x = 0;
            int y = 0;
            int w = width;
            int h = height;

            return WinAPI.SetWindowPos(mainWindowHandle, IntPtr.Zero, x, y, w, h, WinAPI.SWP.SHOWWINDOW);
        }

        public void AttachToDesktop()
        {
            WinAPI.SetWindowLongPtr(mainWindowHandle, WinAPI.GWL.STYLE, new IntPtr(mainWindowStyle & ~WinAPI.WS.BORDER_STYLES));
            WinAPI.SetParent(mainWindowHandle, attachmentTargetWindowHandle);
        }

        public void DetachFromDesktop()
        {
            WinAPI.SetParent(mainWindowHandle, IntPtr.Zero);
            WinAPI.SetWindowLongPtr(mainWindowHandle, WinAPI.GWL.STYLE, new IntPtr(mainWindowStyle));
            ClearDesktop();
        }

        void FocusWindowImproved()
        {
            // 현재 포그라운드 창의 스레드 ID 가져오기
            IntPtr foregroundWindow = WinAPI.GetForegroundWindow();
            uint currentThreadId = WinAPI.GetCurrentThreadId();
            uint foregroundThreadId = WinAPI.GetWindowThreadProcessId(foregroundWindow, out var _);

            // 스레드 입력을 연결하고 창을 활성화
            bool threadAttached = false;

            if (currentThreadId != foregroundThreadId)
            {
                threadAttached = WinAPI.AttachThreadInput(currentThreadId, foregroundThreadId, true);
            }

            // 창을 보이게 하고 최상위로 가져오기
            WinAPI.ShowWindow(mainWindowHandle, WinAPI.SW.RESTORE);
            WinAPI.BringWindowToTop(mainWindowHandle);
            WinAPI.SetForegroundWindow(mainWindowHandle);

            // 스레드 입력 연결 해제
            if (threadAttached)
            {
                WinAPI.AttachThreadInput(currentThreadId, foregroundThreadId, false);
            }
        }

        public void ClearDesktop()
        {
            WinAPI.PostMessage(programManagerWindowHandle, WinAPI.WM.SYSCOLORCHANGE, IntPtr.Zero, IntPtr.Zero);
        }
    }
}