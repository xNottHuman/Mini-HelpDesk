using System.Collections.ObjectModel;
using Mini_HelpDesk.Application;
using Mini_HelpDesk.Domain;
using Mini_HelpDesk.Tests;

namespace Mini_HelpDesk.ViewModels;

/*
klasa: TicketListViewModel

opis:
Udostępnia widokowi listę zgłoszeń, formularz, walidację, liczniki i komendy użytkownika.

pola / właściwości:
Tickets, ObservableCollection<Ticket>, zgłoszenia wyświetlane przez CollectionView
Name, string, edytowana nazwa zgłoszenia
Description, string, edytowany opis zgłoszenia
SelectedPriority, TicketPriority?, wybrany priorytet
NameError, string, komunikat walidacyjny nazwy
DescriptionError, string, komunikat walidacyjny opisu
PriorityError, string, komunikat walidacyjny priorytetu
TotalCount, int, liczba wszystkich zgłoszeń
OpenCount, int, liczba zgłoszeń innych niż zamknięte
TestRunnerResult, string, podsumowanie ostatniego uruchomienia testów MSTest
*/
public sealed class TicketListViewModel : ObservableObject
{
    private readonly TicketApplication _application;
    private string _name = string.Empty;
    private string _description = string.Empty;
    private TicketPriority? _selectedPriority;
    private Ticket? _editingTicket;
    private string _nameError = string.Empty;
    private string _descriptionError = string.Empty;
    private string _priorityError = string.Empty;
    private int _totalCount;
    private int _openCount;
    private string _testRunnerResult = string.Empty;

    /*
    funkcja: TicketListViewModel

    opis:
    Inicjalizuje bindingi i odczytuje początkową listę zgłoszeń.

    parametry:
    application, TicketApplication, usługi CQRS aplikacji

    zwraca:
    void, nic nie zwraca
    */
    public TicketListViewModel(TicketApplication application)
    {
        _application = application;
        Tickets = new ObservableCollection<Ticket>(_application.Queries.Handle(new GetTicketsQuery()));
        foreach (var ticket in Tickets)
        {
            ticket.PropertyChanged += OnTicketPropertyChanged;
        }

        Priorities = Enum.GetValues<TicketPriority>();
        SaveCommand = new RelayCommand(_ => Save());
        EditTicketCommand = new RelayCommand(parameter => BeginEdit(parameter as Ticket));
        DeleteTicketCommand = new RelayCommand(parameter => Delete(parameter as Ticket));
        ChangeStatusCommand = new RelayCommand(parameter => AdvanceStatus(parameter as Ticket));
        CancelEditCommand = new RelayCommand(_ => CancelEdit(), _ => IsEditing);
        RunTestsCommand = new RelayCommand(_ => TestRunnerResult = MauiTestRunner.RunAll());
        Tickets.CollectionChanged += (_, _) => UpdateCounts();
        UpdateCounts();
    }

    public ObservableCollection<Ticket> Tickets { get; }
    public IReadOnlyList<TicketPriority> Priorities { get; }
    public System.Windows.Input.ICommand SaveCommand { get; }
    public System.Windows.Input.ICommand EditTicketCommand { get; }
    public System.Windows.Input.ICommand DeleteTicketCommand { get; }
    public System.Windows.Input.ICommand ChangeStatusCommand { get; }
    public System.Windows.Input.ICommand CancelEditCommand { get; }
    public System.Windows.Input.ICommand RunTestsCommand { get; }

    public string TestRunnerResult
    {
        get => _testRunnerResult;
        private set => SetProperty(ref _testRunnerResult, value);
    }

    public string Name
    {
        get => _name;
        set
        {
            if (SetProperty(ref _name, value ?? string.Empty)) Validate();
        }
    }

    public string Description
    {
        get => _description;
        set
        {
            if (SetProperty(ref _description, value ?? string.Empty)) Validate();
        }
    }

    public TicketPriority? SelectedPriority
    {
        get => _selectedPriority;
        set
        {
            if (SetProperty(ref _selectedPriority, value)) Validate();
        }
    }

    public string NameError
    {
        get => _nameError;
        private set => SetProperty(ref _nameError, value);
    }

    public string DescriptionError
    {
        get => _descriptionError;
        private set => SetProperty(ref _descriptionError, value);
    }

    public string PriorityError
    {
        get => _priorityError;
        private set => SetProperty(ref _priorityError, value);
    }

    public int TotalCount
    {
        get => _totalCount;
        private set => SetProperty(ref _totalCount, value);
    }

    public int OpenCount
    {
        get => _openCount;
        private set => SetProperty(ref _openCount, value);
    }

    public bool IsEditing => _editingTicket is not null;
    public string SaveButtonText => IsEditing ? "Zapisz zmiany" : "Dodaj zgłoszenie";
    public bool CanSave => TicketValidator.Validate(Name, Description, SelectedPriority).Count == 0;

    private void Save()
    {
        Validate();
        if (!CanSave)
        {
            return;
        }

        if (_editingTicket is null)
        {
            _application.CommandBus.Send(new AddTicketCommand(Name, Description, SelectedPriority));
            var addedTicket = _application.Queries.Handle(new GetTicketsQuery()).Last();
            AttachTicket(addedTicket);
            Tickets.Add(addedTicket);
        }
        else
        {
            _application.CommandBus.Send(new EditTicketCommand(_editingTicket.Id, Name, Description, SelectedPriority));
        }

        CancelEdit();
    }

    private void BeginEdit(Ticket? ticket)
    {
        if (ticket is null) return;

        _editingTicket = ticket;
        OnPropertyChanged(nameof(IsEditing));
        OnPropertyChanged(nameof(SaveButtonText));
        ((RelayCommand)CancelEditCommand).NotifyCanExecuteChanged();
        Name = ticket.Name;
        Description = ticket.Description;
        SelectedPriority = ticket.Priority;
    }

    private void Delete(Ticket? ticket)
    {
        if (ticket is null) return;

        _application.CommandBus.Send(new DeleteTicketCommand(ticket.Id));
        ticket.PropertyChanged -= OnTicketPropertyChanged;
        Tickets.Remove(ticket);
        if (ReferenceEquals(_editingTicket, ticket)) CancelEdit();
    }

    private void AdvanceStatus(Ticket? ticket)
    {
        if (ticket is null) return;

        var nextStatus = ticket.Status switch
        {
            TicketStatus.Nowe => TicketStatus.WTrakcie,
            TicketStatus.WTrakcie => TicketStatus.Zamknięte,
            _ => TicketStatus.Nowe
        };
        _application.CommandBus.Send(new ChangeTicketStatusCommand(ticket.Id, nextStatus));
    }

    private void CancelEdit()
    {
        _editingTicket = null;
        OnPropertyChanged(nameof(IsEditing));
        OnPropertyChanged(nameof(SaveButtonText));
        ((RelayCommand)CancelEditCommand).NotifyCanExecuteChanged();
        Name = string.Empty;
        Description = string.Empty;
        SelectedPriority = null;
    }

    private void Validate()
    {
        var errors = TicketValidator.Validate(Name, Description, SelectedPriority);
        NameError = errors.GetValueOrDefault(nameof(Ticket.Name), string.Empty);
        DescriptionError = errors.GetValueOrDefault(nameof(Ticket.Description), string.Empty);
        PriorityError = errors.GetValueOrDefault(nameof(Ticket.Priority), string.Empty);
        ((RelayCommand)SaveCommand).NotifyCanExecuteChanged();
        OnPropertyChanged(nameof(CanSave));
    }

    private void AttachTicket(Ticket ticket) => ticket.PropertyChanged += OnTicketPropertyChanged;

    private void OnTicketPropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(Ticket.Status)) UpdateCounts();
    }

    private void UpdateCounts()
    {
        TotalCount = Tickets.Count;
        OpenCount = Tickets.Count(ticket => ticket.Status != TicketStatus.Zamknięte);
    }
}
