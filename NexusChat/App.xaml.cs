using System;
using System.Globalization;
using System.Threading;
using System.Windows;
using System.Windows.Markup;
using NexusChat.Services;
using NexusChat.ViewModels;
using NexusChat.Views;

namespace NexusChat;

public partial class App : Application
{
    public MockDataService DataService { get; private set; } = null!;
    public ThemeService ThemeService { get; private set; } = null!;
    public NavigationService NavigationService { get; private set; } = null!;
    public NotificationService NotificationService { get; private set; } = null!;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var ru = new CultureInfo("ru-RU");
        Thread.CurrentThread.CurrentCulture = ru;
        Thread.CurrentThread.CurrentUICulture = ru;
        FrameworkElement.LanguageProperty.OverrideMetadata(
            typeof(FrameworkElement),
            new FrameworkPropertyMetadata(XmlLanguage.GetLanguage(ru.IetfLanguageTag)));

        ThemeService = ThemeService.Instance;
        ThemeService.Apply(AppTheme.Dark);

        DataService = new MockDataService();
        NavigationService = new NavigationService();
        NotificationService = new NotificationService();

        var auth = new AuthViewModel(DataService);
        var authWindow = new AuthWindow { DataContext = auth };
        auth.Authenticated += _ =>
        {
            var main = new MainViewModel(DataService, ThemeService, NavigationService, NotificationService);
            var mainWindow = new MainWindow { DataContext = main };
            main.SignOutRequested += () =>
            {
                mainWindow.Close();
                var loginAgain = new AuthViewModel(DataService);
                loginAgain.Authenticated += _ => { };
                var newAuthWindow = new AuthWindow { DataContext = loginAgain };
                MainWindow = newAuthWindow;
                newAuthWindow.Show();
            };
            MainWindow = mainWindow;
            mainWindow.Show();
            authWindow.Close();
        };

        MainWindow = authWindow;
        authWindow.Show();
    }
}
