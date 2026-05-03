using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Input;
using NexusChat.Commands;
using NexusChat.Models;
using NexusChat.Services;

namespace NexusChat.ViewModels;

public sealed class ContactsViewModel : BaseViewModel
{
    private readonly MockDataService _data;

    public ContactsViewModel(MockDataService data)
    {
        _data = data;
        AllContacts = data.Contacts;
        ApplyFilter();
        SelectContactCommand = new RelayCommand<User?>(u => SelectedContact = u);
        ClosePopupCommand = new RelayCommand(_ => SelectedContact = null);
    }

    public ObservableCollection<User> AllContacts { get; }

    private ObservableCollection<User> _online = new();
    public ObservableCollection<User> OnlineContacts
    {
        get => _online;
        private set => SetProperty(ref _online, value);
    }

    private ObservableCollection<User> _all = new();
    public ObservableCollection<User> SortedContacts
    {
        get => _all;
        private set => SetProperty(ref _all, value);
    }

    private string _search = string.Empty;
    public string SearchText
    {
        get => _search;
        set { if (SetProperty(ref _search, value)) ApplyFilter(); }
    }

    private User? _selected;
    public User? SelectedContact
    {
        get => _selected;
        set
        {
            if (SetProperty(ref _selected, value))
                OnPropertyChanged(nameof(HasSelectedContact));
        }
    }
    public bool HasSelectedContact => SelectedContact != null;

    public ICommand SelectContactCommand { get; }
    public ICommand ClosePopupCommand { get; }

    private void ApplyFilter()
    {
        IEnumerable<User> source = AllContacts;
        if (!string.IsNullOrWhiteSpace(SearchText))
            source = source.Where(u =>
                (u.FullName ?? string.Empty).Contains(SearchText, StringComparison.OrdinalIgnoreCase) ||
                (u.Username ?? string.Empty).Contains(SearchText, StringComparison.OrdinalIgnoreCase));

        OnlineContacts = new ObservableCollection<User>(source.Where(u => u.IsOnline).OrderBy(u => u.FullName));
        SortedContacts = new ObservableCollection<User>(source.OrderBy(u => u.FullName));
    }
}
