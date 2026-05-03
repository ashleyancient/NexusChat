using System.Windows.Input;
using NexusChat.Commands;
using NexusChat.Models;
using NexusChat.Services;

namespace NexusChat.ViewModels;

public sealed class ProfileViewModel : BaseViewModel
{
    private readonly MockDataService _data;

    public ProfileViewModel(MockDataService data)
    {
        _data = data;
        User = data.CurrentUser;
        FirstName = User.FirstName;
        LastName = User.LastName;
        Username = User.Username;
        Bio = User.Bio;
        PhoneNumber = User.PhoneNumber;
        SaveCommand = new RelayCommand(_ => Save());
    }

    public User User { get; }

    private string _firstName = string.Empty;
    public string FirstName { get => _firstName; set => SetProperty(ref _firstName, value); }

    private string _lastName = string.Empty;
    public string LastName { get => _lastName; set => SetProperty(ref _lastName, value); }

    private string _username = string.Empty;
    public string Username { get => _username; set => SetProperty(ref _username, value); }

    private string _bio = string.Empty;
    public string Bio
    {
        get => _bio;
        set
        {
            if (SetProperty(ref _bio, value))
                OnPropertyChanged(nameof(BioRemaining));
        }
    }

    public int BioRemaining => System.Math.Max(0, 150 - (Bio?.Length ?? 0));

    private string _phone = string.Empty;
    public string PhoneNumber { get => _phone; set => SetProperty(ref _phone, value); }

    private string _saveStatus = string.Empty;
    public string SaveStatus { get => _saveStatus; set => SetProperty(ref _saveStatus, value); }

    public ICommand SaveCommand { get; }

    private void Save()
    {
        User.FirstName = FirstName;
        User.LastName = LastName;
        User.Username = Username;
        User.Bio = Bio?.Length > 150 ? Bio[..150] : Bio ?? string.Empty;
        User.PhoneNumber = PhoneNumber;
        SaveStatus = "Сохранено";
    }
}
