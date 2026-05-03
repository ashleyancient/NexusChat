using System.Windows.Controls;
using System.Windows.Input;
using NexusChat.ViewModels;

namespace NexusChat.Views.Pages;

public partial class ChatsPage : UserControl
{
    public ChatsPage()
    {
        InitializeComponent();
    }

    private void OnInputKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Enter && (Keyboard.Modifiers & ModifierKeys.Shift) == 0)
        {
            if (DataContext is MainViewModel main)
            {
                if (main.ChatVm.SendMessageCommand.CanExecute(null))
                    main.ChatVm.SendMessageCommand.Execute(null);
                e.Handled = true;
            }
        }
    }
}
