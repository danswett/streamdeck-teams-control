using System.Runtime.InteropServices;
using FlaUI.Core.AutomationElements;

namespace TeamsBridge;

/// <summary>
/// Clicks Teams controls by posting mouse messages straight to Chromium's
/// render widget.
///
/// UI Automation's Invoke pattern works, but Chromium activates its window when
/// it runs, so every key press pulled Teams to the front. A posted
/// WM_LBUTTONDOWN/UP goes directly into the target window's message queue
/// instead of through the window manager, so it needs no focus, raises no
/// window, and moves no cursor. Verified against both the toolbar and the
/// flyouts: the control fires and the foreground window never changes.
///
/// Messages must go to the child "Chrome_RenderWidgetHostHWND" window; the
/// top-level Teams window ignores them.
/// </summary>
internal static class InputPoster
{
    [StructLayout(LayoutKind.Sequential)]
    private struct POINT
    {
        public int X;
        public int Y;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool ScreenToClient(IntPtr hWnd, ref POINT point);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetClassNameW(IntPtr hWnd, char[] buffer, int count);

    private delegate bool EnumWindowProc(IntPtr hWnd, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool EnumChildWindows(IntPtr parent, EnumWindowProc callback, IntPtr lParam);

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool IsWindow(IntPtr hWnd);

    private const uint WM_MOUSEMOVE = 0x0200;
    private const uint WM_LBUTTONDOWN = 0x0201;
    private const uint WM_LBUTTONUP = 0x0202;
    private const uint MK_LBUTTON = 0x0001;

    private const string RenderWidgetClass = "Chrome_RenderWidgetHostHWND";

    /// <summary>Finds the Chromium render widget that accepts input for a Teams window.</summary>
    public static IntPtr FindRenderWidget(IntPtr topLevel)
    {
        if (topLevel == IntPtr.Zero || !IsWindow(topLevel)) return IntPtr.Zero;

        var found = IntPtr.Zero;
        EnumChildWindows(topLevel, (hwnd, _) =>
        {
            if (!ClassNameOf(hwnd).Equals(RenderWidgetClass, StringComparison.Ordinal)) return true;
            found = hwnd;
            return false;
        }, IntPtr.Zero);

        return found;
    }

    private static string ClassNameOf(IntPtr hwnd)
    {
        var buffer = new char[256];
        var length = GetClassNameW(hwnd, buffer, buffer.Length);
        return length > 0 ? new string(buffer, 0, length) : "";
    }

    /// <summary>Clicks the center of an element. Returns false if it has no usable bounds.</summary>
    public static bool TryClick(IntPtr renderWidget, AutomationElement element)
    {
        try
        {
            var rect = element.BoundingRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return false;
            return TryClickPoint(renderWidget, rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Clicks a screen point by posting to the render widget's queue.</summary>
    public static bool TryClickPoint(IntPtr renderWidget, int screenX, int screenY)
    {
        if (renderWidget == IntPtr.Zero || !IsWindow(renderWidget)) return false;

        var point = new POINT { X = screenX, Y = screenY };
        if (!ScreenToClient(renderWidget, ref point)) return false;

        var lParam = MakeLParam(point.X, point.Y);

        // The move first, so hover state is applied before the press.
        PostMessage(renderWidget, WM_MOUSEMOVE, IntPtr.Zero, lParam);
        if (!PostMessage(renderWidget, WM_LBUTTONDOWN, (IntPtr)MK_LBUTTON, lParam)) return false;
        return PostMessage(renderWidget, WM_LBUTTONUP, IntPtr.Zero, lParam);
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetClientRect(IntPtr hWnd, out RECT rect);

    /// <summary>
    /// Clicks the center of an element only if that point lies inside the
    /// render widget's client area.
    ///
    /// For a control in some window other than the meeting's. A posted click is
    /// delivered wherever its coordinates say, with no check that anything of
    /// the target is there, so a widget picked for the wrong window would take
    /// a click on whatever it happens to show at that spot.
    /// </summary>
    public static bool TryClickInside(IntPtr renderWidget, AutomationElement element)
    {
        try
        {
            if (renderWidget == IntPtr.Zero || !IsWindow(renderWidget)) return false;

            var rect = element.BoundingRectangle;
            if (rect.Width <= 0 || rect.Height <= 0) return false;

            var point = new POINT { X = rect.X + rect.Width / 2, Y = rect.Y + rect.Height / 2 };
            if (!ScreenToClient(renderWidget, ref point)) return false;
            if (!GetClientRect(renderWidget, out var client)) return false;
            if (!IsInside(client.Right - client.Left, client.Bottom - client.Top, point.X, point.Y)) return false;

            return TryClickPoint(renderWidget, rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
        }
        catch
        {
            return false;
        }
    }

    /// <summary>Whether a client-area point lies within a width by height area.</summary>
    internal static bool IsInside(int width, int height, int x, int y) =>
        x >= 0 && y >= 0 && x < width && y < height;

    /// <summary>
    /// Posts a mouse move to the middle of the render widget's client area,
    /// which is what hovering over the window looks like to Chromium. Nothing
    /// is clicked and the pointer does not move.
    /// </summary>
    public static bool TryHover(IntPtr renderWidget)
    {
        if (renderWidget == IntPtr.Zero || !IsWindow(renderWidget)) return false;
        if (!GetClientRect(renderWidget, out var client)) return false;

        int width = client.Right - client.Left, height = client.Bottom - client.Top;
        if (!IsInside(width, height, width / 2, height / 2)) return false;

        return PostMessage(renderWidget, WM_MOUSEMOVE, IntPtr.Zero, MakeLParam(width / 2, height / 2));
    }

    [DllImport("user32.dll")]
    private static extern IntPtr GetAncestor(IntPtr hWnd, uint flags);

    private const uint GA_ROOT = 2;
    private const uint WM_ACTIVATE = 0x0006;
    private const int WA_INACTIVE = 0;

    /// <summary>
    /// Posts a deactivation to the top-level window holding the render widget,
    /// which Chromium handles as the window losing focus. Nothing is activated
    /// in its place and no input is sent. Measured on Teams' sharing bar: two
    /// WM_KILLFOCUS variants changed nothing, while this folded it.
    /// </summary>
    public static bool TryDeactivate(IntPtr renderWidget)
    {
        if (renderWidget == IntPtr.Zero || !IsWindow(renderWidget)) return false;
        var root = GetAncestor(renderWidget, GA_ROOT);
        return root != IntPtr.Zero && PostMessage(root, WM_ACTIVATE, (IntPtr)WA_INACTIVE, IntPtr.Zero);
    }

    private static IntPtr MakeLParam(int x, int y) => (IntPtr)((y << 16) | (x & 0xFFFF));
}
