using System;

namespace NexusChat.Models;

public sealed class Story : BaseObservable
{
    public string Id { get; init; } = Guid.NewGuid().ToString("N");
    public User? Author { get; set; }
    public DateTime PublishedAt { get; set; } = DateTime.Now;
    public string GradientStart { get; set; } = "#7B61FF";
    public string GradientEnd { get; set; } = "#00D4FF";
    public string Caption { get; set; } = string.Empty;

    private bool _isViewed;
    public bool IsViewed
    {
        get => _isViewed;
        set => SetField(ref _isViewed, value);
    }

    private bool _isLiked;
    public bool IsLiked
    {
        get => _isLiked;
        set => SetField(ref _isLiked, value);
    }
}
