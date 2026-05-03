using System;
using NexusChat.ViewModels;

namespace NexusChat.Services;

public enum AppSection
{
    Chats,
    Contacts,
    Stories,
    Channels,
    Favorites,
    Notifications,
    Settings
}

public sealed class NavigationService
{
    public event EventHandler<AppSection>? SectionChanged;

    public AppSection CurrentSection { get; private set; } = AppSection.Chats;

    public void Navigate(AppSection section)
    {
        CurrentSection = section;
        SectionChanged?.Invoke(this, section);
    }
}
