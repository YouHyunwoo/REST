using System;
using System.Runtime.InteropServices;

namespace Desktop.Model
{
    public class DesktopIconMonitor
    {
        [DllImport("Hook.dll")]
        private static extern void SetTargetWindow(IntPtr hwnd);

        [DllImport("Hook.dll")]
        private static extern bool InstallMouseHook();

        [DllImport("Hook.dll")]
        private static extern bool UninstallMouseHook();

        [DllImport("Hook.dll")]
        private static extern bool InstallKeyboardHook();

        [DllImport("Hook.dll")]
        private static extern bool UninstallKeyboardHook();

        IntPtr originalWndProc;
        WinAPI.WndProcDelegate wndProc;

        IntPtr mainWindowHandle;

        public Action<string> logged;
        public Action attachmentToggleEvent;
        public Action quitEvent;
        public Action debugToggleEvent;
        public Action lockToggleEvent;

        void Log(string message) => logged?.Invoke(message);

        public void Start(IntPtr mainWindowHandle)
        {
            // 유니티 윈도우 핸들 획득
            this.mainWindowHandle = mainWindowHandle;

            // 윈도우 프로시저 교체
            wndProc = new WinAPI.WndProcDelegate(WndProc);
            originalWndProc = WinAPI.GetWindowLongPtr(this.mainWindowHandle, WinAPI.GWL.WNDPROC);
            WinAPI.SetWindowLongPtr(mainWindowHandle, WinAPI.GWL.WNDPROC, Marshal.GetFunctionPointerForDelegate(wndProc));

            // 타겟 윈도우 설정 및 후킹 설치
            SetTargetWindow(mainWindowHandle);

            if (InstallMouseHook())
            {
                Log("바탕화면 아이콘 뷰 마우스 후킹 설치 성공");
            }
            else
            {
                Log("바탕화면 아이콘 뷰 마우스 후킹 설치 실패");
            }

            if (InstallKeyboardHook()) // 전역 키보드 후킹 (바탕화면 활성화 여부는 DLL 내에서 확인)
            {
                Log("키보드 후킹 설치 성공");
            }
            else
            {
                Log("키보드 후킹 설치 실패");
            }
        }

        IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            var vkCode = (int)wParam;
            var keyState = (int)lParam;
            var altKeyState = (keyState & 0x20000000) != 0 ? 1 : 0;
            var repeatedKeyState = (keyState & 0x40000000) != 0 ? 1 : 0;

            switch (msg)
            {
                case WinAPI.WM.KEYDOWN:
                    break;
                case WinAPI.WM.KEYUP:
                    if (altKeyState == 1)
                    {
                        if (vkCode == WinAPI.VK.INSERT)
                        {
                            attachmentToggleEvent?.Invoke();
                            return IntPtr.Zero; // Alt + Insert 키 조합을 처리했으므로 더 이상 처리하지 않음
                        }
                        else if (vkCode == WinAPI.VK.CANCEL)
                        {
                            debugToggleEvent?.Invoke();
                            return IntPtr.Zero; // Alt + Pause 키 조합을 처리했으므로 더 이상 처리하지 않음
                        }
                        else if (vkCode == WinAPI.VK.L)
                        {
                            lockToggleEvent?.Invoke();
                            return IntPtr.Zero; // Alt + L 키 조합을 처리했으므로 더 이상 처리하지 않음
                        }
                        else if (vkCode == WinAPI.VK.END)
                        {
                            quitEvent?.Invoke();
                        }
                    }
                    break;
            }

            // 원래 윈도우 프로시저 호출
            return WinAPI.CallWindowProc(originalWndProc, hWnd, msg, wParam, lParam);
        }

        public void Stop()
        {
            // 후킹 제거
            if (UninstallMouseHook())
            {
                Log("바탕화면 아이콘 뷰 마우스 후킹 제거 성공");
            }

            if (UninstallKeyboardHook())
            {
                Log("키보드 후킹 제거 성공");
            }

            // 원래 윈도우 프로시저 복원
            if (mainWindowHandle != IntPtr.Zero && originalWndProc != IntPtr.Zero)
            {
                WinAPI.SetWindowLongPtr(mainWindowHandle, WinAPI.GWL.WNDPROC, originalWndProc);
            }
        }
    }
}
