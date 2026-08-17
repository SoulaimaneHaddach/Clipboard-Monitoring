using System;
using System.Windows;
using System.Windows.Interop;
using System.Runtime.InteropServices;

namespace ClipboardManager.Services
{
    public class ClipboardMonitor
    {
        private readonly Window _window;
        private HwndSource _source;
        private const int WM_CLIPBOARDUPDATE = 0x031D;

        public event Action<string> OnClipboardChanged;

        public ClipboardMonitor(Window window)
        {
            _window = window;
        }

        public void Start()
        {
            var helper = new WindowInteropHelper(_window);
            _source = HwndSource.FromHwnd(helper.Handle);
            _source.AddHook(WndProc);
            AddClipboardFormatListener(helper.Handle);
        }

        public void Stop()
        {
            if (_source != null)
            {
                var helper = new WindowInteropHelper(_window);
                RemoveClipboardFormatListener(helper.Handle);
                _source.RemoveHook(WndProc);
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == WM_CLIPBOARDUPDATE)
            {
                try
                {
                    if (System.Windows.Clipboard.ContainsText())
                    {
                        string text = System.Windows.Clipboard.GetText();
                        if (!string.IsNullOrWhiteSpace(text))
                        {
                            OnClipboardChanged?.Invoke(text);
                        }
                    }
                }
                catch
                {
                    // Clipboard can be locked by another app for a moment; ignore that case.
                }
            }
            return IntPtr.Zero;
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool AddClipboardFormatListener(IntPtr hwnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool RemoveClipboardFormatListener(IntPtr hwnd);
    }
}