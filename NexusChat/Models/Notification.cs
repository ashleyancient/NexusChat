using System;

namespace NexusChat.Models;

public enum NotificationKind
{
    NewMessage,
    Mention,
    ContactRequest,
    Reaction,
    System
}

public sealed class Notification : BaseObservable
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public NotificationKind Kind { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Preview { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public Chat? RelatedChat { get; set; }

    private bool _isRead;
    public bool IsRead
    {
        get => _isRead;
        set => SetField(ref _isRead, value);
    }
}
