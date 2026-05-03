using System;
using System.Collections.ObjectModel;
using NexusChat.Models;

namespace NexusChat.Services;

public sealed class NotificationService
{
    public ObservableCollection<Notification> Notifications { get; } = new();

    public event EventHandler<Notification>? Received;

    public void Add(Notification notification)
    {
        Notifications.Insert(0, notification);
        Received?.Invoke(this, notification);
    }

    public void MarkAllRead()
    {
        foreach (var n in Notifications) n.IsRead = true;
    }

    public int UnreadCount
    {
        get
        {
            var c = 0;
            foreach (var n in Notifications) if (!n.IsRead) c++;
            return c;
        }
    }
}
