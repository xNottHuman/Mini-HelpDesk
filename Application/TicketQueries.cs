using Mini_HelpDesk.Domain;
using Mini_HelpDesk.Infrastructure;

namespace Mini_HelpDesk.Application;

public sealed record GetTicketsQuery;

/*
klasa: GetTicketsQueryHandler

opis:
Obsługuje zapytanie o listę zgłoszeń bez zmieniania danych.

pola / właściwości:
_repository, ITicketRepository, repozytorium zgłoszeń
*/
public sealed class GetTicketsQueryHandler(ITicketRepository repository)
{
    private readonly ITicketRepository _repository = repository;

    /*
    funkcja: Handle

    opis:
    Odczytuje wszystkie zgłoszenia z repozytorium.

    parametry:
    query, GetTicketsQuery, zapytanie o listę zgłoszeń

    zwraca:
    IReadOnlyList<Ticket>, lista zgłoszeń
    */
    public IReadOnlyList<Ticket> Handle(GetTicketsQuery query) => _repository.GetAll();
}

/*
klasa: TicketApplication

opis:
Konfiguruje repozytorium, CommandBus, handlery komend i handler zapytania.

pola / właściwości:
CommandBus, CommandBus, bus komend używany przez ViewModel
Queries, GetTicketsQueryHandler, handler zapytań o zgłoszenia
*/
public sealed class TicketApplication
{
    /*
    funkcja: TicketApplication

    opis:
    Tworzy repozytorium oraz rejestruje handlery komend i zapytań.

    parametry:
    repository, ITicketRepository?, opcjonalne repozytorium do użycia przez aplikację

    zwraca:
    void, nic nie zwraca
    */
    public TicketApplication(ITicketRepository? repository = null)
    {
        Repository = repository ?? new InMemoryTicketRepository();
        CommandBus = new CommandBus();
        CommandBus.Register(new AddTicketHandler(Repository));
        CommandBus.Register(new EditTicketHandler(Repository));
        CommandBus.Register(new DeleteTicketHandler(Repository));
        CommandBus.Register(new ChangeTicketStatusHandler(Repository));
        Queries = new GetTicketsQueryHandler(Repository);
    }

    public ITicketRepository Repository { get; }
    public CommandBus CommandBus { get; }
    public GetTicketsQueryHandler Queries { get; }
}
