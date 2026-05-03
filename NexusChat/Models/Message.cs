using System;
using System.Collections.ObjectModel;

namespace NexusChat.Models;

public enum MessageType
{
    Text,
    Image,
    File,
    Voice,
    Sticker,
    System
}

public enum MessageStatus
{
    Sending,
    Sent,
    Delivered,
    Read
}

public sealed class Message : BaseObservable
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public User? Sender { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.Now;
    public MessageType Type { get; set; } = MessageType.Text;
    public bool IsOutgoing { get; set; }
    public string? AttachmentName { get; set; }
    public string? AttachmentSize { get; set; }
    public double? VoiceDurationSeconds { get; set; }
    public Message? ReplyTo { get; set; }
    public ObservableCollection<MessageReaction> Reactions { get; } = new();

    private MessageStatus _status = MessageStatus.Sent;
    public MessageStatus Status
    {
        get => _status;
        set { if (_status != value) { _status = value; OnPropertyChanged(nameof(Status)); } }
    }

    public bool IsSystem => Type == MessageType.System;

    public string DisplayTime => Timestamp.ToString("HH:mm");
}

public sealed class MessageReaction : BaseObservable
{
    public string Emoji { get; set; } = string.Empty;
    private int _count;
    public int Count
    {
        get => _count;
        set { if (_count != value) { _count = value; OnPropertyChanged(nameof(Count)); } }
    }
}
