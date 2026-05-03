using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Windows.Input;
using NexusChat.Commands;
using NexusChat.Models;
using NexusChat.Services;

namespace NexusChat.ViewModels;

public sealed class AuthViewModel : BaseViewModel
{
    private readonly MockDataService _data;

    public AuthViewModel(MockDataService data)
    {
        _data = data;
        LoginCommand = new RelayCommand(_ => Login(), _ => CanLogin);
        RegisterCommand = new RelayCommand(_ => Register(), _ => CanRegister);
        TogglePasswordCommand = new RelayCommand(_ => IsPasswordVisible = !IsPasswordVisible);
        SwitchToRegisterCommand = new RelayCommand(_ => SelectedTabIndex = 1);
        SwitchToLoginCommand = new RelayCommand(_ => SelectedTabIndex = 0);
    }

    private int _selectedTabIndex;
    public int SelectedTabIndex
    {
        get => _selectedTabIndex;
        set => SetProperty(ref _selectedTabIndex, value);
    }

    private string _loginIdentifier = string.Empty;
    public string LoginIdentifier
    {
        get => _loginIdentifier;
        set { if (SetProperty(ref _loginIdentifier, value)) ValidateLogin(); }
    }

    private string _loginPassword = string.Empty;
    public string LoginPassword
    {
        get => _loginPassword;
        set { if (SetProperty(ref _loginPassword, value)) ValidateLogin(); }
    }

    private bool _rememberMe = true;
    public bool RememberMe { get => _rememberMe; set => SetProperty(ref _rememberMe, value); }

    private string? _loginError;
    public string? LoginError
    {
        get => _loginError;
        set
        {
            if (SetProperty(ref _loginError, value)) OnPropertyChanged(nameof(HasLoginError));
        }
    }
    public bool HasLoginError => !string.IsNullOrEmpty(LoginError);

    private bool _isPasswordVisible;
    public bool IsPasswordVisible
    {
        get => _isPasswordVisible;
        set => SetProperty(ref _isPasswordVisible, value);
    }

    private string _regFirstName = string.Empty;
    public string RegFirstName { get => _regFirstName; set { if (SetProperty(ref _regFirstName, value)) ValidateRegister(); } }
    private string _regLastName = string.Empty;
    public string RegLastName { get => _regLastName; set { if (SetProperty(ref _regLastName, value)) ValidateRegister(); } }
    private string _regUsername = string.Empty;
    public string RegUsername { get => _regUsername; set { if (SetProperty(ref _regUsername, value)) ValidateRegister(); } }
    private string _regEmail = string.Empty;
    public string RegEmail { get => _regEmail; set { if (SetProperty(ref _regEmail, value)) ValidateRegister(); } }
    private string _regPassword = string.Empty;
    public string RegPassword { get => _regPassword; set { if (SetProperty(ref _regPassword, value)) ValidateRegister(); } }
    private string _regPasswordConfirm = string.Empty;
    public string RegPasswordConfirm { get => _regPasswordConfirm; set { if (SetProperty(ref _regPasswordConfirm, value)) ValidateRegister(); } }

    private bool _agreeTerms;
    public bool AgreeTerms { get => _agreeTerms; set { if (SetProperty(ref _agreeTerms, value)) ValidateRegister(); } }

    private string? _regError;
    public string? RegError
    {
        get => _regError;
        set
        {
            if (SetProperty(ref _regError, value)) OnPropertyChanged(nameof(HasRegError));
        }
    }
    public bool HasRegError => !string.IsNullOrEmpty(RegError);

    public bool CanLogin => !string.IsNullOrWhiteSpace(LoginIdentifier) && !string.IsNullOrWhiteSpace(LoginPassword);
    public bool CanRegister =>
        !string.IsNullOrWhiteSpace(RegFirstName) &&
        !string.IsNullOrWhiteSpace(RegLastName) &&
        !string.IsNullOrWhiteSpace(RegUsername) &&
        !string.IsNullOrWhiteSpace(RegEmail) &&
        RegPassword.Length >= 6 &&
        RegPassword == RegPasswordConfirm &&
        AgreeTerms;

    public ICommand LoginCommand { get; }
    public ICommand RegisterCommand { get; }
    public ICommand TogglePasswordCommand { get; }
    public ICommand SwitchToRegisterCommand { get; }
    public ICommand SwitchToLoginCommand { get; }

    public event Action<User>? Authenticated;

    private void ValidateLogin()
    {
        LoginError = null;
        OnPropertyChanged(nameof(CanLogin));
    }

    private void ValidateRegister()
    {
        RegError = null;
        if (!string.IsNullOrEmpty(RegEmail) && !Regex.IsMatch(RegEmail, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            RegError = "Некорректный email";
        else if (!string.IsNullOrEmpty(RegUsername) && !Regex.IsMatch(RegUsername, @"^[a-zA-Z0-9_]{3,}$"))
            RegError = "Username: только латиница и цифры, 3+ символов";
        else if (!string.IsNullOrEmpty(RegPassword) && RegPassword.Length < 6)
            RegError = "Пароль минимум 6 символов";
        else if (!string.IsNullOrEmpty(RegPasswordConfirm) && RegPassword != RegPasswordConfirm)
            RegError = "Пароли не совпадают";
        OnPropertyChanged(nameof(CanRegister));
    }

    private void Login()
    {
        var account = _data.KnownAccounts.FirstOrDefault(a =>
            string.Equals(a.Email, LoginIdentifier, StringComparison.OrdinalIgnoreCase) ||
            string.Equals(a.Email.Split('@')[0], LoginIdentifier, StringComparison.OrdinalIgnoreCase));

        if (account.Email == null)
        {
            LoginError = "Пользователь не найден";
            return;
        }

        if (account.Password != LoginPassword)
        {
            LoginError = "Неверный пароль";
            return;
        }

        Authenticated?.Invoke(_data.CurrentUser);
    }

    private void Register()
    {
        if (!CanRegister)
        {
            RegError = "Заполните все поля корректно";
            return;
        }

        var user = new User
        {
            FirstName = RegFirstName,
            LastName = RegLastName,
            Username = RegUsername,
            Email = RegEmail,
            Password = RegPassword,
            AvatarColorStart = "#7B61FF",
            AvatarColorEnd = "#00D4FF",
            IsOnline = true,
            LastSeen = DateTime.Now
        };
        Authenticated?.Invoke(user);
    }
}
