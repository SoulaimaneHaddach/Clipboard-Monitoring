using System;
using System.Windows;
using System.Windows.Threading;

namespace ClipboardManager.Services;

public class ClipboardMonitor
{
    private readonly DispatcherTimer _timer;

    private string _lastClipboardText = string.Empty;

    public event Action<string>? ClipboardChanged;

    public ClipboardMonitor()
    {
        _timer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };

        _timer.Tick += CheckClipboard;
    }

    public void Start()
    {
        _timer.Start();
    }

    public void Stop()
    {
        _timer.Stop();
    }

    private void CheckClipboard(object? sender, EventArgs e)
    {
        try
        {
            if (!Clipboard.ContainsText())
                return;

            string text = Clipboard.GetText();

            if (string.IsNullOrWhiteSpace(text))
                return;

            if (text == _lastClipboardText)
                return;

            _lastClipboardText = text;

            ClipboardChanged?.Invoke(text);
        }
        catch
        {
            // Clipboard can temporarily be locked by another application.
        }
    }
}