using Mini_HelpDesk.Domain;
using Mini_HelpDesk.Infrastructure;

namespace Mini_HelpDesk.Application;

/*
klasa: TicketValidationException

opis:
Przenosi błędy walidacji wykryte podczas obsługi komendy.

pola / właściwości:
Errors, IReadOnlyDictionary<string, string>, błędy przypisane do nazw pól
*/
public sealed class TicketValidationException(IReadOnlyDictionary<string, string> errors)
    : Exception("Dane zgłoszenia są niepoprawne.")
{
    public IReadOnlyDictionary<string, string> Errors { get; } = errors;
}

/*
klasa: AddTicketHandler

opis:
Waliduje i dodaje nowe zgłoszenie do repozytorium.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public sealed class AddTicketHandler(ITicketRepository repository) : ICommandHandler<AddTicketCommand>
{
    private readonly ITicketRepository _repository = repository;

    /*
    funkcja: Handle

    opis:
    Sprawdza dane komendy i zapisuje zgłoszenie ze statusem Nowe.

    parametry:
    command, AddTicketCommand, dane nowego zgłoszenia

    zwraca:
    void, nic nie zwraca
    */
    public void Handle(AddTicketCommand command)
    {
        var errors = TicketValidator.Validate(command.Name, command.Description, command.Priority);
        if (errors.Count > 0)
        {
            throw new TicketValidationException(errors);
        }

        _repository.Add(new Ticket(command.Name, command.Description, command.Priority!.Value));
    }
}

/*
klasa: EditTicketHandler

opis:
Waliduje i aktualizuje nazwę, opis oraz priorytet istniejącego zgłoszenia.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public sealed class EditTicketHandler(ITicketRepository repository) : ICommandHandler<EditTicketCommand>
{
    private readonly ITicketRepository _repository = repository;

    /*
    funkcja: Handle

    opis:
    Aktualizuje wskazane zgłoszenie po poprawnym sprawdzeniu danych.

    parametry:
    command, EditTicketCommand, identyfikator i zmienione dane zgłoszenia

    zwraca:
    void, nic nie zwraca
    */
    public void Handle(EditTicketCommand command)
    {
        var errors = TicketValidator.Validate(command.Name, command.Description, command.Priority);
        if (errors.Count > 0)
        {
            throw new TicketValidationException(errors);
        }

        var ticket = _repository.GetById(command.Id)
            ?? throw new InvalidOperationException("Nie znaleziono zgłoszenia.");

        ticket.Name = command.Name;
        ticket.Description = command.Description;
        ticket.Priority = command.Priority!.Value;
    }
}

/*
klasa: DeleteTicketHandler

opis:
Usuwa wskazane zgłoszenie z repozytorium.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public sealed class DeleteTicketHandler(ITicketRepository repository) : ICommandHandler<DeleteTicketCommand>
{
    private readonly ITicketRepository _repository = repository;

    /*
    funkcja: Handle

    opis:
    Usuwa zgłoszenie identyfikowane przez komendę.

    parametry:
    command, DeleteTicketCommand, identyfikator zgłoszenia do usunięcia

    zwraca:
    void, nic nie zwraca
    */
    public void Handle(DeleteTicketCommand command)
    {
        if (!_repository.Remove(command.Id))
        {
            throw new InvalidOperationException("Nie znaleziono zgłoszenia.");
        }
    }
}

/*
klasa: ChangeTicketStatusHandler

opis:
Zmienia status istniejącego zgłoszenia.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public sealed class ChangeTicketStatusHandler(ITicketRepository repository) : ICommandHandler<ChangeTicketStatusCommand>
{
    private readonly ITicketRepository _repository = repository;

    /*
    funkcja: Handle

    opis:
    Zmienia status wskazanego zgłoszenia na poprawną wartość enum.

    parametry:
    command, ChangeTicketStatusCommand, identyfikator zgłoszenia i nowy status

    zwraca:
    void, nic nie zwraca
    */
    public void Handle(ChangeTicketStatusCommand command)
    {
        if (!Enum.IsDefined(command.Status))
        {
            throw new ArgumentOutOfRangeException(nameof(command), "Niepoprawny status zgłoszenia.");
        }

        var ticket = _repository.GetById(command.Id)
            ?? throw new InvalidOperationException("Nie znaleziono zgłoszenia.");
        ticket.Status = command.Status;
    }
}
