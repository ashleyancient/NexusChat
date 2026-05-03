using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace NexusChat.Views.Controls;

public partial class EmojiPicker : UserControl
{
    public static readonly RoutedEvent EmojiSelectedEvent =
        EventManager.RegisterRoutedEvent(nameof(EmojiSelected), RoutingStrategy.Bubble,
            typeof(RoutedEventHandler), typeof(EmojiPicker));

    public event RoutedEventHandler EmojiSelected
    {
        add => AddHandler(EmojiSelectedEvent, value);
        remove => RemoveHandler(EmojiSelectedEvent, value);
    }

    public string? SelectedEmoji { get; private set; }

    public EmojiPicker()
    {
        InitializeComponent();
        var emojis = new List<string>
        {
            "😀","😁","😂","🤣","😃","😄","😅","😆",
            "😉","😊","😋","😎","😍","😘","🥰","😗",
            "🤔","🤨","😐","😑","😶","🙄","😏","😣",
            "😥","😮","🤐","😯","😪","😫","🥱","😴",
            "🥳","😻","💔","❤","🔥","✨","🎉","👍",
            "👎","👏","🙏","💪","🤝","👋","🌟","☕",
            "🍕","🍔","🍟","🍩","🍰","🍎","🍇","🍉",
            "⚽","🏀","🎮","🎵","🎶","📷","💻","📱"
        };
        EmojiGrid.ItemsSource = emojis;
    }

    private void OnEmojiClick(object sender, RoutedEventArgs e)
    {
        if (sender is Button b && b.Tag is string s)
        {
            SelectedEmoji = s;
            RaiseEvent(new RoutedEventArgs(EmojiSelectedEvent, this));
        }
    }
}
