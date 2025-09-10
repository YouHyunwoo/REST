using System;
using System.Runtime.InteropServices;

public class WinAPI
{
    #region Error

    [DllImport("kernel32.dll")]
    public static extern uint GetLastError();

    #endregion

    #region Procedure Hooking

    [DllImport("user32.dll")]
    public static extern IntPtr CallWindowProc(IntPtr lpPrevWndFunc, IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);
    public delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    #endregion

    #region Process & Thread

    [DllImport("kernel32.dll")]
    public static extern bool SetPriorityClass(IntPtr hProcess, uint dwPriorityClass);

    [DllImport("kernel32.dll")]
    public static extern IntPtr GetCurrentProcess();

    [DllImport("kernel32.dll")]
    public static extern uint GetCurrentThreadId();

    [DllImport("user32.dll", CharSet = CharSet.Auto, SetLastError = true)]
    public static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

    [DllImport("user32.dll")]
    public static extern bool AttachThreadInput(uint idAttach, uint idAttachTo, bool fAttach);

    #endregion

    #region Window

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr FindWindow(
        [MarshalAs(UnmanagedType.LPTStr)] string lpClassName,
        [MarshalAs(UnmanagedType.LPTStr)] string lpWindowName);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern IntPtr FindWindowEx(
        IntPtr hwndParent,
        IntPtr hwndChildAfter,
        string lpszClass,
        string lpszWindow);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern uint GetWindowLong(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern int SetWindowLong(IntPtr hWnd, int nIndex, uint dwNewLong);

    // 32비트와 64비트 환경을 위한 오버로드
    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
    public static extern IntPtr GetWindowLongPtr_x86(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongPtr")]
    public static extern IntPtr GetWindowLongPtr_x64(IntPtr hWnd, int nIndex);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
    public static extern IntPtr SetWindowLongPtr_x86(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    [DllImport("user32.dll", EntryPoint = "SetWindowLongPtr")]
    public static extern IntPtr SetWindowLongPtr_x64(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

    // 32비트와 64비트를 자동으로 처리하는 도우미 메서드
    public static IntPtr GetWindowLongPtr(IntPtr hWnd, int nIndex)
    {
        if (IntPtr.Size == 8) // 64비트
            return GetWindowLongPtr_x64(hWnd, nIndex);
        else // 32비트
            return GetWindowLongPtr_x86(hWnd, nIndex);
    }

    public static IntPtr SetWindowLongPtr(IntPtr hWnd, int nIndex, IntPtr dwNewLong)
    {
        if (IntPtr.Size == 8) // 64비트
            return SetWindowLongPtr_x64(hWnd, nIndex, dwNewLong);
        else // 32비트
            return SetWindowLongPtr_x86(hWnd, nIndex, dwNewLong);
    }

    public class GWL
    {
        public const int WNDPROC = -4; // 윈도우 프로시저
        public const int HINSTANCE = -6; // 인스턴스 핸들
        public const int EXSTYLE = -20; // 확장 스타일
        public const int STYLE = -16; // 스타일
        public const int USERDATA = -21; // 사용자 데이터
        public const int ID = -12; // ID
    }

    public class WS {
        public const uint POPUP = 0x80000000; // 팝업 윈도우
        public const uint CAPTION = 0x00C00000; // 제목 표시줄
        public const uint BORDER = 0x00800000; // 테두리
        public const uint THICKFRAME = 0x00040000; // 두꺼운 테두리
        public const uint SIZEBOX = 0x00040000; // 크기 조절 상자
        public const uint MINIMIZEBOX = 0x00020000; // 최소화 버튼
        public const uint MAXIMIZEBOX = 0x00010000; // 최대화 버튼
        public const uint SYSMENU = 0x00080000; // 시스템 메뉴
        public const uint BORDER_STYLES = CAPTION | THICKFRAME | MINIMIZEBOX | SYSMENU;
        public const uint EX_TOPMOST = 0x0008;
        public const uint EX_LAYERED = 0x00080000; // 레이어드 윈도우
        public const uint EX_TRANSPARENT = 0x20; // 투명 윈도우
    }

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    public static extern IntPtr SendMessageTimeout(
        IntPtr hWnd,
        int Msg,
        IntPtr wParam,
        IntPtr lParam,
        uint fuFlags,
        uint uTimeout,
        out IntPtr lpdwResult);
    public class SMTO
    {
        public const uint NORMAL = 0x0000; // 기본 동작
    }

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);
    public delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern int GetSystemMetrics(int nIndex);
    public class SM
    {
        public const int CXSCREEN = 0; // 화면 너비
        public const int CYSCREEN = 1; // 화면 높이
    }

    [DllImport("user32.dll")]
    public static extern bool SetWindowPos(
        IntPtr hWnd,
        IntPtr hWndInsertAfter,
        int x,
        int y,
        int width,
        int height,
        uint uFlags);
    public class SWP
    {
        public const uint NOSIZE = 0x0001; // 크기 변경 안함
        public const uint NOMOVE = 0x0002; // 위치 변경 안함
        public const uint NOZORDER = 0x0004; // Z 순서 변경 안함
        public const uint NOACTIVATE = 0x0010; // 활성화 안함
        public const uint SHOWWINDOW = 0x0040; // 창 표시
        public const uint HIDEWINDOW = 0x0080; // 창 숨김
        public const uint NOOWNERZORDER = 0x0200; // 소유자 Z 순서 변경 안함
        public const uint FRAMECHANGED = 0x0020; // 프레임 변경
        public const uint ASYNCWINDOWPOS = 0x4000; // 비동기적으로 위치 변경
        public const uint DEFERERASE = 0x2000; // 지연 지우기
        public const uint NOCOPYBITS = 0x0100; // 비트맵 복사 안함
        public const uint NOREDRAW = 0x0008; // 다시 그리지 않음
        public const uint TOPMOST = NOMOVE | NOSIZE | NOOWNERZORDER;
    }

    [DllImport("user32.dll")]
    public static extern IntPtr SetParent(
        IntPtr hWndChild,      // handle to window
        IntPtr hWndNewParent   // new parent window
    );




    [Serializable]
    [StructLayout(LayoutKind.Sequential)]
    public struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll")]
    public static extern bool GetWindowRect(IntPtr hwnd, out RECT rect);

    public struct MARGINS
    {
        public int cxLeftWidth;
        public int cxRightWidth;
        public int cyTopHeight;
        public int cyBottomHeight;
    }

    [DllImport("Dwmapi.dll")]
    public static extern uint DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS margins);

    [DllImport("user32.dll")]
    public static extern IntPtr SendMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    public static extern bool PostMessage(IntPtr hWnd, uint Msg, IntPtr wParam, IntPtr lParam);

    public class WM
    {
        public const int SYSCOLORCHANGE = 0x0015; // 시스템 색상 변경 메시지
        // public const int SYNCPAINT = 0x0088; // 동기화 페인트 메시지

        public const int CLOSE = 0x0010; // 창 닫기 메시지
        // public const int ACTIVATE = 0x0006; // 활성화 메시지
        // public const int ACTIVATEAPP = 0x001C; // 애플리케이션 활성화 메시지
        // public const int CLOSE = 0x0010; // 창 닫기 메시지
        // public const int DESTROY = 0x0002; // 창 파괴 메시지
        // public const int PAINT = 0x000F; // 그리기 메시지
        // public const int NCHITTEST = 0x0084; // HitTest 메시지

        // Keyboard Messages
        public const int KEYDOWN = 0x0100; // 키 누름 메시지
        public const int KEYUP = 0x0101; // 키 뗌 메시지
        // public const int CHAR = 0x0102; // 문자 입력 메시지
        public const int SYSKEYDOWN = 0x0104; // 시스템 키 누름 메시지
        public const int SYSKEYUP = 0x0105; // 시스템 키 뗌 메시지
        // public const int SYSCHAR = 0x0106; // 시스템 문자 입력 메시지

        // Mouse Messages
        public const int MOUSEMOVE = 0x0200; // 마우스 이동 메시지
        public const int LBUTTONDOWN = 0x0201; // 왼쪽 버튼 누름 메시지
        public const int LBUTTONUP = 0x0202; // 왼쪽 버튼 뗌 메시지
        public const int RBUTTONDOWN = 0x0204; // 오른쪽 버튼 누름 메시지
        public const int RBUTTONUP = 0x0205; // 오른쪽 버튼 뗌 메시지
        // public const int MOUSEWHEEL = 0x020A; // 마우스 휠 메시지
    }


    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool InvalidateRect(IntPtr hWnd, IntPtr lpRect, bool bErase);

    [DllImport("user32.dll")]
    public static extern bool UpdateWindow(IntPtr hWnd);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool RedrawWindow(IntPtr hWnd, IntPtr lprcUpdate, IntPtr hrgnUpdate, uint flags);
    public const int RDW_ERASE = 0x0004;
    public const int RDW_INVALIDATE = 0x0001;
    public const int RDW_ERASENOW = 0x0200;
    public const int RDW_UPDATENOW = 0x0100;
    public const int RDW_ALLCHILDREN = 0x0080;
    public const int RDW_FRAME = 0x0400;
    public const int RDW_PIPE = RDW_ERASE | RDW_INVALIDATE | RDW_ERASENOW | RDW_UPDATENOW | RDW_FRAME;

    [DllImport("user32.dll")]
    public static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    public static extern bool SetForegroundWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr SetFocus(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern IntPtr SetActiveWindow(IntPtr hWnd);

    [DllImport("user32.dll")]
    public static extern bool ShowWindow(IntPtr hWnd, int nCmdShow);
    public class SW
    {
        public const int HIDE = 0; // 숨기기
        public const int SHOWNORMAL = 1; // 보이기 (정상 크기)
        public const int SHOWMINIMIZED = 2; // 최소화
        public const int SHOWMAXIMIZED = 3; // 최대화
        public const int SHOWNOACTIVATE = 4; // 활성화하지 않고 보이기
        public const int RESTORE = 9; // 복원
    }

    [DllImport("user32.dll")]
    public static extern bool BringWindowToTop(IntPtr hWnd);

    public class VK
    {
        public const int SHIFT = 0x10; // Shift 키
        public const int CONTROL = 0x11; // Ctrl 키
        public const int LCONTROL = 0xA2; // 왼쪽 Ctrl 키
        public const int RCONTROL = 0xA3; // 오른쪽 Ctrl 키
        public const int MENU = 0x12; // Alt 키
        public const int LMENU = 0xA4; // 왼쪽 Alt 키
        public const int RMENU = 0xA5; // 오른쪽 Alt 키
        public const int RETURN = 0x0D; // Enter 키
        public const int CANCEL = 0x13; // Pause 키
        public const int PAGEUP = 0x21; // Page Up 키
        public const int PAGEDOWN = 0x22; // Page Down 키
        public const int HOME = 0x24; // Home 키
        public const int END = 0x23; // End 키
        public const int DELETE = 0x2E; // Delete 키
        public const int INSERT = 0x2D; // Insert 키
        public const int P = 0x50; // P 키
        public const int L = 0x4C; // L 키
        public const int F11 = 0x7A; // F11 키
        public const int F12 = 0x7B; // F12 키
    }

    #endregion


}