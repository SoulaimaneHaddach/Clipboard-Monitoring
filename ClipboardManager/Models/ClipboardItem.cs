namespace ClipboardManager.Models;

public class ClipboardItem
{
    public int Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public bool IsPinned { get; set; }
}