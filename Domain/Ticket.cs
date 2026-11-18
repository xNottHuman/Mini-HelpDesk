using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mini_HelpDesk.Domain;

public enum TicketPriority
{
    Niski,
    Średni,
    Wysoki
}

public enum TicketStatus
{
    Nowe,
    WTrakcie,
    Zamknięte
}

/*
klasa: Ticket

opis:
Przechowuje dane pojedynczego zgłoszenia technicznego i powiadamia o zmianach właściwości.

pola / właściwości:
Id, Guid, unikalny identyfikator zgłoszenia
Name, string, nazwa zgłoszenia
Description, string, opis problemu
Priority, TicketPriority, priorytet zgłoszenia
Status, TicketStatus, aktualny status zgłoszenia
PropertyChanged, PropertyChangedEventHandler?, zdarzenie powiadamiające o zmianie właściwości
*/
public sealed class Ticket : INotifyPropertyChanged
{
    private string _name;
    private string _description;
    private TicketPriority _priority;
    private TicketStatus _status;

    public Ticket(string name, string description, TicketPriority priority)
    {
        Id = Guid.NewGuid();
        _name = name.Trim();
        _description = description.Trim();
        _priority = priority;
        _status = TicketStatus.Nowe;
    }

    public Guid Id { get; }

    public string Name
    {
        get => _name;
        set => SetProperty(ref _name, value.Trim());
    }

    public string Description
    {
        get => _description;
        set => SetProperty(ref _description, value.Trim());
    }

    public TicketPriority Priority
    {
        get => _priority;
        set => SetProperty(ref _priority, value);
    }

    public TicketStatus Status
    {
        get => _status;
        set
        {
            if (SetProperty(ref _status, value))
            {
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(StatusText)));
            }
        }
    }

    public string StatusText => Status switch
    {
        TicketStatus.WTrakcie => "W trakcie",
        TicketStatus.Zamknięte => "Zamknięte",
        _ => "Nowe"
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    /*
    funkcja: SetProperty

    opis:
    Aktualizuje pole i zgłasza powiadomienie o zmianie właściwości.

    parametry:
    field, T, pole przechowujące aktualną wartość
    value, T, nowa wartość właściwości
    propertyName, string?, nazwa właściwości przekazywana przez kompilator

    zwraca:
    bool, informację czy wartość uległa zmianie
    */
    private bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }
}
