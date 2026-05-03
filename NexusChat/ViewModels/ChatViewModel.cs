using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using System.Windows.Threading;
using NexusChat.Commands;
using NexusChat.Models;
using NexusChat.Services;

namespace NexusChat.ViewModels;

public sealed class ChatViewModel : BaseViewModel
{
    private readonly MockDataService _data;
    private readonly DispatcherTimer _typingTimer;

    public ChatViewModel(MockDataService data)
    {
        _data = data;
        AllChats = data.Chats;
        FilteredChats = new ObservableCollection<Chat>(data.Chats.OrderByDescending(c => c.IsPinned).ThenByDescending(c => c.LastActivity));

        _typingTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(2) };
        _typingTimer.Tick += (_, _) => { IsTyping = false; _typingTimer.Stop(); };

        SelectChatCommand = new RelayCommand<Chat?>(c => SelectedChat = c);
        SendMessageCommand = new RelayCommand(_ => SendMessage(), _ => CanSend);
        ApplyFilterCommand = new RelayCommand<string?>(f => Filter = f ?? "Все");
        SearchCommand = new RelayCommand(_ => ApplyFilter());
        StartReplyCommand = new RelayCommand<Message?>(m => ReplyTo = m);
        CancelReplyCommand = new RelayCommand(_ => ReplyTo = null);
        TogglePinCommand = new RelayCommand<Chat?>(c => { if (c != null) { c.IsPinned = !c.IsPinned; ApplyFilter(); } });
        ToggleMuteCommand = new RelayCommand<Chat?>(c => { if (c != null) c.IsMuted = !c.IsMuted; });
        DeleteChatCommand = new RelayCommand<Chat?>(c =>
        {
            if (c != null)
            {
                AllChats.Remove(c);
                ApplyFilter();
            }
        });
        AddReactionCommand = new RelayCommand<object?>(o =>
        {
            if (o is object[] arr && arr.Length == 2 && arr[0] is Message m && arr[1] is string emoji)
            {
                var existing = m.Reactions.FirstOrDefault(r => r.Emoji == emoji);
                if (existing != null) existing.Count++;
                else m.Reactions.Add(new MessageReaction { Emoji = emoji, Count = 1 });
            }
        });
        DeleteMessageCommand = new RelayCommand<Message?>(m =>
        {
            if (m != null && SelectedChat != null) SelectedChat.Messages.Remove(m);
        });

        if (FilteredChats.Count > 0) SelectedChat = FilteredChats[0];
    }

    public ObservableCollection<Chat> AllChats { get; }

    private ObservableCollection<Chat> _filteredChats = new();
    public ObservableCollection<Chat> FilteredChats
    {
        get => _filteredChats;
        private set => SetProperty(ref _filteredChats, value);
    }

    private Chat? _selectedChat;
    public Chat? SelectedChat
    {
        get => _selectedChat;
        set
        {
            if (SetProperty(ref _selectedChat, value))
            {
                if (value != null) value.UnreadCount = 0;
                OnPropertyChanged(nameof(HasSelectedChat));
                ReplyTo = null;
            }
        }
    }

    public bool HasSelectedChat => SelectedChat != null;

    private string _searchText = string.Empty;
    public string SearchText
    {
        get => _searchText;
        set { if (SetProperty(ref _searchText, value)) ApplyFilter(); }
    }

    private string _filter = "Все";
    public string Filter
    {
        get => _filter;
        set { if (SetProperty(ref _filter, value)) ApplyFilter(); }
    }

    private string _draftText = string.Empty;
    public string DraftText
    {
        get => _draftText;
        set
        {
            if (SetProperty(ref _draftText, value))
            {
                OnPropertyChanged(nameof(CanSend));
                OnPropertyChanged(nameof(HasDraft));
            }
        }
    }

    public bool HasDraft => !string.IsNullOrWhiteSpace(DraftText);
    public bool CanSend => HasDraft && SelectedChat != null;

    private Message? _replyTo;
    public Message? ReplyTo
    {
        get => _replyTo;
        set
        {
            if (SetProperty(ref _replyTo, value))
                OnPropertyChanged(nameof(HasReply));
        }
    }
    public bool HasReply => ReplyTo != null;

    private bool _isTyping;
    public bool IsTyping
    {
        get => _isTyping;
        set => SetProperty(ref _isTyping, value);
    }

    public ICommand SelectChatCommand { get; }
    public ICommand SendMessageCommand { get; }
    public ICommand ApplyFilterCommand { get; }
    public ICommand SearchCommand { get; }
    public ICommand StartReplyCommand { get; }
    public ICommand CancelReplyCommand { get; }
    public ICommand TogglePinCommand { get; }
    public ICommand ToggleMuteCommand { get; }
    public ICommand DeleteChatCommand { get; }
    public ICommand AddReactionCommand { get; }
    public ICommand DeleteMessageCommand { get; }

    private void ApplyFilter()
    {
        IEnumerable<Chat> q = AllChats;
        if (!string.IsNullOrWhiteSpace(SearchText))
            q = q.Where(c => (c.Title ?? string.Empty).Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                              (c.LastPreview ?? string.Empty).Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        q = Filter switch
        {
            "Непрочитанные" => q.Where(c => c.HasUnread),
            "Группы" => q.Where(c => c.Kind == ChatKind.Group),
            "Каналы" => q.Where(c => c.Kind == ChatKind.Channel),
            _ => q
        };

        var ordered = q.OrderByDescending(c => c.IsPinned).ThenByDescending(c => c.LastActivity).ToList();
        FilteredChats = new ObservableCollection<Chat>(ordered);
    }

    private void SendMessage()
    {
        if (SelectedChat == null || string.IsNullOrWhiteSpace(DraftText)) return;
        var msg = new Message
        {
            Sender = _data.CurrentUser,
            IsOutgoing = true,
            Text = DraftText.Trim(),
            Timestamp = DateTime.Now,
            Status = MessageStatus.Sending,
            ReplyTo = ReplyTo
        };
        SelectedChat.Messages.Add(msg);
        DraftText = string.Empty;
        ReplyTo = null;

        var chat = SelectedChat;
        var dispatcher = Dispatcher.CurrentDispatcher;
        dispatcher.BeginInvoke(new Action(async () =>
        {
            await System.Threading.Tasks.Task.Delay(400);
            msg.Status = MessageStatus.Sent;
            await System.Threading.Tasks.Task.Delay(700);
            msg.Status = MessageStatus.Delivered;
            await System.Threading.Tasks.Task.Delay(900);
            msg.Status = MessageStatus.Read;

            if (chat.Kind == ChatKind.Direct && chat.Counterpart != null)
            {
                IsTyping = true;
                _typingTimer.Stop();
                _typingTimer.Start();
                await System.Threading.Tasks.Task.Delay(1500);
                IsTyping = false;
                _typingTimer.Stop();
                chat.Messages.Add(new Message
                {
                    Sender = chat.Counterpart,
                    Text = "Понятно, спасибо!",
                    Timestamp = DateTime.Now,
                    Status = MessageStatus.Read
                });
            }
        }));
    }
}
