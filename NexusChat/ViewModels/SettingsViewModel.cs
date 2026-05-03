using System.Windows.Input;
using System.Windows.Media;
using NexusChat.Commands;
using NexusChat.Services;

namespace NexusChat.ViewModels;

public sealed class SettingsViewModel : BaseViewModel
{
    private readonly ThemeService _theme;

    public SettingsViewModel(ThemeService theme)
    {
        _theme = theme;
        ToggleThemeCommand = new RelayCommand(_ => _theme.Toggle());
        SetAccentCommand = new RelayCommand<string?>(SetAccent);
        ClearCacheCommand = new RelayCommand(_ => StorageUsedGb = 0);
    }

    private bool _soundEnabled = true;
    public bool SoundEnabled { get => _soundEnabled; set => SetProperty(ref _soundEnabled, value); }

    private bool _vibrationEnabled = true;
    public bool VibrationEnabled { get => _vibrationEnabled; set => SetProperty(ref _vibrationEnabled, value); }

    private bool _previewEnabled = true;
    public bool PreviewEnabled { get => _previewEnabled; set => SetProperty(ref _previewEnabled, value); }

    private bool _twoFactorEnabled;
    public bool TwoFactorEnabled { get => _twoFactorEnabled; set => SetProperty(ref _twoFactorEnabled, value); }

    private bool _compactMode;
    public bool CompactMode { get => _compactMode; set => SetProperty(ref _compactMode, value); }

    private double _fontSize = 13;
    public double FontSize { get => _fontSize; set => SetProperty(ref _fontSize, value); }

    private string _phoneVisibility = "Все";
    public string PhoneVisibility { get => _phoneVisibility; set => SetProperty(ref _phoneVisibility, value); }

    private string _onlineVisibility = "Контакты";
    public string OnlineVisibility { get => _onlineVisibility; set => SetProperty(ref _onlineVisibility, value); }

    private string _avatarVisibility = "Все";
    public string AvatarVisibility { get => _avatarVisibility; set => SetProperty(ref _avatarVisibility, value); }

    private double _storageUsedGb = 2.3;
    public double StorageUsedGb
    {
        get => _storageUsedGb;
        set
        {
            if (SetProperty(ref _storageUsedGb, value))
                OnPropertyChanged(nameof(StorageDisplay));
        }
    }

    public double StorageTotalGb { get; } = 15.0;
    public string StorageDisplay => $"{StorageUsedGb:0.#} GB из {StorageTotalGb:0} GB";

    public string Version => "NEXUS CHAT версии 1.0.0";

    public ICommand ToggleThemeCommand { get; }
    public ICommand SetAccentCommand { get; }
    public ICommand ClearCacheCommand { get; }

    public bool IsDark
    {
        get => _theme.CurrentTheme == AppTheme.Dark;
        set
        {
            _theme.Apply(value ? AppTheme.Dark : AppTheme.Light);
            OnPropertyChanged();
        }
    }

    private void SetAccent(string? hex)
    {
        if (string.IsNullOrEmpty(hex)) return;
        var pairs = new System.Collections.Generic.Dictionary<string, (string, string)>
        {
            ["Purple"] = ("#7B61FF", "#00D4FF"),
            ["Blue"] = ("#54A0FF", "#5F27CD"),
            ["Green"] = ("#2ED573", "#1ABC9C"),
            ["Red"] = ("#FF4757", "#E84393"),
            ["Orange"] = ("#FFA502", "#FF7F50"),
            ["Pink"] = ("#FD79A8", "#E84393")
        };
        if (pairs.TryGetValue(hex, out var p))
        {
            var start = (Color)ColorConverter.ConvertFromString(p.Item1)!;
            var end = (Color)ColorConverter.ConvertFromString(p.Item2)!;
            _theme.ApplyAccent(start, end);
        }
    }
}
