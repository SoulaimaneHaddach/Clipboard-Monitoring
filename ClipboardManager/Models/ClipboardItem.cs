using System;

namespace ClipboardManager.Models
{
    public class ClipboardItem
    {
        public int Id { get; set; }
        public string Content { get; set; }
        public DateTime CopiedAt { get; set; }
        public bool IsPinned { get; set; }

        public ClipboardItem()
        {
            CopiedAt = DateTime.Now;
            IsPinned = false;
        }
    }
}