using Mini_HelpDesk.Domain;

namespace Mini_HelpDesk.Infrastructure;

/*
klasa: InMemoryTicketRepository

opis:
Przechowuje zgłoszenia w pamięci aplikacji i udostępnia je warstwie logiki.

pola / właściwości:
_tickets, List<Ticket>, lista zgłoszeń przechowywanych w pamięci
*/
public sealed class InMemoryTicketRepository : ITicketRepository
{
    private readonly List<Ticket> _tickets = [];

    /*
    funkcja: GetAll

    opis:
    Zwraca kopię kolekcji wszystkich zgłoszeń.

    parametry:
    brak

    zwraca:
    IReadOnlyList<Ticket>, lista zgłoszeń
    */
    public IReadOnlyList<Ticket> GetAll() => _tickets.ToArray();

    /*
    funkcja: GetById

    opis:
    Wyszukuje zgłoszenie po unikalnym identyfikatorze.

    parametry:
    id, Guid, identyfikator zgłoszenia

    zwraca:
    Ticket?, znalezione zgłoszenie lub null
    */
    public Ticket? GetById(Guid id) => _tickets.FirstOrDefault(ticket => ticket.Id == id);

    /*
    funkcja: Add

    opis:
    Dodaje zgłoszenie do repozytorium.

    parametry:
    ticket, Ticket, zgłoszenie do zapisania

    zwraca:
    void, nic nie zwraca
    */
    public void Add(Ticket ticket)
    {
        ArgumentNullException.ThrowIfNull(ticket);
        if (_tickets.Any(existing => existing.Id == ticket.Id))
        {
            throw new InvalidOperationException("Zgłoszenie o tym identyfikatorze już istnieje.");
        }

        _tickets.Add(ticket);
    }

    /*
    funkcja: Remove

    opis:
    Usuwa zgłoszenie o podanym identyfikatorze.

    parametry:
    id, Guid, identyfikator zgłoszenia do usunięcia

    zwraca:
    bool, informację czy zgłoszenie zostało znalezione i usunięte
    */
    public bool Remove(Guid id)
    {
        var ticket = GetById(id);
        return ticket is not null && _tickets.Remove(ticket);
    }
}
