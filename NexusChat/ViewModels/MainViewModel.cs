using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using NexusChat.Commands;
using NexusChat.Models;
using NexusChat.Services;

namespace NexusChat.ViewModels;

public sealed class MainViewModel : BaseViewModel
{
    public MockDataService Data { get; }
    public NavigationService Navigation { get; }
    public ThemeService Theme { get; }
    public NotificationService Notifications { get; }

    public ChatViewModel ChatVm { get; }
    public ContactsViewModel ContactsVm { get; }
    public ProfileViewModel ProfileVm { get; }
    public SettingsViewModel SettingsVm { get; }

    public ObservableCollection<Story> Stories { get; }
    public ObservableCollection<Channel> Channels { get; }

    public MainViewModel(MockDataService data, ThemeService theme, NavigationService navigation, NotificationService notifications)
    {
        Data = data;
        Navigation = navigation;
        Theme = theme;
        Notifications = notifications;

        ChatVm = new ChatViewModel(data);
        ContactsVm = new ContactsViewModel(data);
        ProfileVm = new ProfileViewModel(data);
        SettingsVm = new SettingsViewModel(theme);

        Stories = data.Stories;
        Channels = data.Channels;

        foreach (var n in data.Notifications) notifications.Notifications.Add(n);

        NavigateChatsCommand = new RelayCommand(_ => SetSection(AppSection.Chats));
        NavigateContactsCommand = new RelayCommand(_ => SetSection(AppSection.Contacts));
        NavigateStoriesCommand = new RelayCommand(_ => SetSection(AppSection.Stories));
        NavigateChannelsCommand = new RelayCommand(_ => SetSection(AppSection.Channels));
        NavigateFavoritesCommand = new RelayCommand(_ => SetSection(AppSection.Favorites));
        NavigateNotificationsCommand = new RelayCommand(_ => SetSection(AppSection.Notifications));
        NavigateSettingsCommand = new RelayCommand(_ => SetSection(AppSection.Settings));
        SignOutCommand = new RelayCommand(_ => SignOutRequested?.Invoke());
        MarkAllReadCommand = new RelayCommand(_ =>
        {
            foreach (var n in Notifications.Notifications) n.IsRead = true;
            OnPropertyChanged(nameof(UnreadNotifications));
        });
        ToggleSubscribeCommand = new RelayCommand<Channel?>(c => { if (c != null) c.IsSubscribed = !c.IsSubscribed; });
        ViewStoryCommand = new RelayCommand<Story?>(s => { ViewingStory = s; if (s != null) s.IsViewed = true; });
        CloseStoryCommand = new RelayCommand(_ => ViewingStory = null);
        ToggleStoryLikeCommand = new RelayCommand<Story?>(s => { if (s != null) s.IsLiked = !s.IsLiked; });
        OpenSavedCommand = new RelayCommand(_ =>
        {
            var saved = Data.Chats.FirstOrDefault(c => c.Kind == ChatKind.Saved);
            if (saved != null)
            {
                ChatVm.SelectedChat = saved;
                SetSection(AppSection.Chats);
            }
        });

        SetSection(AppSection.Chats);
    }

    private AppSection _currentSection = AppSection.Chats;
    public AppSection CurrentSection
    {
        get => _currentSection;
        set
        {
            if (SetProperty(ref _currentSection, value))
            {
                Navigation.Navigate(value);
                OnPropertyChanged(nameof(IsChats));
                OnPropertyChanged(nameof(IsContacts));
                OnPropertyChanged(nameof(IsStories));
                OnPropertyChanged(nameof(IsChannels));
                OnPropertyChanged(nameof(IsFavorites));
                OnPropertyChanged(nameof(IsNotifications));
                OnPropertyChanged(nameof(IsSettings));
                OnPropertyChanged(nameof(SectionTitle));
            }
        }
    }

    public bool IsChats => CurrentSection == AppSection.Chats;
    public bool IsContacts => CurrentSection == AppSection.Contacts;
    public bool IsStories => CurrentSection == AppSection.Stories;
    public bool IsChannels => CurrentSection == AppSection.Channels;
    public bool IsFavorites => CurrentSection == AppSection.Favorites;
    public bool IsNotifications => CurrentSection == AppSection.Notifications;
    public bool IsSettings => CurrentSection == AppSection.Settings;

    public string SectionTitle => CurrentSection switch
    {
        AppSection.Chats => "Чаты",
        AppSection.Contacts => "Контакты",
        AppSection.Stories => "Истории",
        AppSection.Channels => "Каналы",
        AppSection.Favorites => "Избранное",
        AppSection.Notifications => "Уведомления",
        AppSection.Settings => "Настройки",
        _ => string.Empty
    };

    public int UnreadNotifications => Notifications.Notifications.Count(n => !n.IsRead);

    private Story? _viewingStory;
    public Story? ViewingStory
    {
        get => _viewingStory;
        set
        {
            if (SetProperty(ref _viewingStory, value))
                OnPropertyChanged(nameof(IsViewingStory));
        }
    }
    public bool IsViewingStory => ViewingStory != null;

    public ICommand NavigateChatsCommand { get; }
    public ICommand NavigateContactsCommand { get; }
    public ICommand NavigateStoriesCommand { get; }
    public ICommand NavigateChannelsCommand { get; }
    public ICommand NavigateFavoritesCommand { get; }
    public ICommand NavigateNotificationsCommand { get; }
    public ICommand NavigateSettingsCommand { get; }
    public ICommand SignOutCommand { get; }
    public ICommand MarkAllReadCommand { get; }
    public ICommand ToggleSubscribeCommand { get; }
    public ICommand ViewStoryCommand { get; }
    public ICommand CloseStoryCommand { get; }
    public ICommand ToggleStoryLikeCommand { get; }
    public ICommand OpenSavedCommand { get; }

    public event Action? SignOutRequested;

    private void SetSection(AppSection section)
    {
        CurrentSection = section;
        if (section == AppSection.Favorites)
        {
            var saved = Data.Chats.FirstOrDefault(c => c.Kind == ChatKind.Saved);
            if (saved != null) ChatVm.SelectedChat = saved;
        }
    }
}
