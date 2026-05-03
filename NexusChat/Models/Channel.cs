using System;

namespace NexusChat.Models;

public sealed class Channel : BaseObservable
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public long SubscriberCount { get; set; }
    public string AvatarColorStart { get; set; } = "#7B61FF";
    public string AvatarColorEnd { get; set; } = "#00D4FF";

    private bool _isSubscribed;
    public bool IsSubscribed
    {
        get => _isSubscribed;
        set
        {
            if (SetField(ref _isSubscribed, value))
            {
                OnPropertyChanged(nameof(SubscribeButtonText));
            }
        }
    }

    public string SubscribeButtonText => IsSubscribed ? "Отписаться" : "Подписаться";

    public string SubscriberDisplay
    {
        get
        {
            if (SubscriberCount >= 1_000_000)
                return (SubscriberCount / 1_000_000d).ToString("0.#") + "M";
            if (SubscriberCount >= 1_000)
                return (SubscriberCount / 1_000d).ToString("0.#") + "K";
            return SubscriberCount.ToString();
        }
    }

    public string Initials
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Name)) return "?";
            var parts = Name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2) return $"{char.ToUpper(parts[0][0])}{char.ToUpper(parts[1][0])}";
            return char.ToUpper(parts[0][0]).ToString();
        }
    }
}
