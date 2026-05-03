using System.Windows;
using System.Windows.Input;
using NexusChat.ViewModels;

namespace NexusChat.Views;

public partial class AuthWindow : Window
{
    public AuthWindow()
    {
        InitializeComponent();
    }

    private void OnDragHeader(object sender, MouseButtonEventArgs e)
    {
        if (e.ChangedButton == MouseButton.Left && e.ClickCount == 1) DragMove();
    }

    private void OnMinimize(object sender, RoutedEventArgs e) => WindowState = WindowState.Minimized;

    private void OnClose(object sender, RoutedEventArgs e) => Application.Current.Shutdown();

    private void OnPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is AuthViewModel vm && sender is System.Windows.Controls.PasswordBox pb)
        {
            vm.LoginPassword = pb.Password;
        }
    }

    private void OnRegPasswordChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is AuthViewModel vm && sender is System.Windows.Controls.PasswordBox pb)
        {
            vm.RegPassword = pb.Password;
        }
    }

    private void OnRegPasswordConfirmChanged(object sender, RoutedEventArgs e)
    {
        if (DataContext is AuthViewModel vm && sender is System.Windows.Controls.PasswordBox pb)
        {
            vm.RegPasswordConfirm = pb.Password;
        }
    }
}
