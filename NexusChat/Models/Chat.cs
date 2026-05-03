using System;
using System.Collections.ObjectModel;

namespace NexusChat.Models;

public enum ChatKind
{
    Direct,
    Group,
    Channel,
    Bot,
    Saved
}

public sealed class Chat : BaseObservable
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Title { get; set; } = string.Empty;
    public string Subtitle { get; set; } = string.Empty;
    public string AvatarColorStart { get; set; } = "#7B61FF";
    public string AvatarColorEnd { get; set; } = "#00D4FF";
    public ChatKind Kind { get; set; } = ChatKind.Direct;
    public User? Counterpart { get; set; }
    public ObservableCollection<User> Members { get; } = new();
    public ObservableCollection<Message> Messages { get; } = new();

    private bool _isPinned;
    public bool IsPinned
    {
        get => _isPinned;
        set => SetField(ref _isPinned, value);
    }

    private bool _isMuted;
    public bool IsMuted
    {
        get => _isMuted;
        set => SetField(ref _isMuted, value);
    }

    private int _unreadCount;
    public int UnreadCount
    {
        get => _unreadCount;
        set
        {
            if (SetField(ref _unreadCount, value))
            {
                OnPropertyChanged(nameof(HasUnread));
                OnPropertyChanged(nameof(UnreadDisplay));
            }
        }
    }

    public bool HasUnread => UnreadCount > 0;
    public string UnreadDisplay => UnreadCount > 99 ? "99+" : UnreadCount.ToString();

    private string? _draftText;
    public string? DraftText
    {
        get => _draftText;
        set => SetField(ref _draftText, value);
    }

    public string Initials
    {
        get
        {
            if (Kind == ChatKind.Saved) return "S";
            if (string.IsNullOrWhiteSpace(Title)) return "?";
            var parts = Title.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2) return $"{char.ToUpper(parts[0][0])}{char.ToUpper(parts[1][0])}";
            return char.ToUpper(parts[0][0]).ToString();
        }
    }

    public Message? LastMessage => Messages.Count > 0 ? Messages[^1] : null;

    public DateTime LastActivity => LastMessage?.Timestamp ?? DateTime.Now;

    public string LastPreview
    {
        get
        {
            var m = LastMessage;
            if (m is null) return "Нет сообщений";
            return m.Type switch
            {
                MessageType.Image => "Фото",
                MessageType.File => "Файл: " + (m.AttachmentName ?? string.Empty),
                MessageType.Voice => "Голосовое сообщение",
                MessageType.Sticker => "Стикер",
                MessageType.System => m.Text,
                _ => m.Text
            };
        }
    }

    public bool IsOnline => Counterpart?.IsOnline == true;
}
