using Mini_HelpDesk.Domain;

namespace Mini_HelpDesk.Infrastructure;

/*
klasa: ITicketRepository

opis:
Definiuje operacje odczytu i zapisu zgłoszeń w repozytorium.

pola / właściwości:
brak
*/
public interface ITicketRepository
{
    IReadOnlyList<Ticket> GetAll();
    Ticket? GetById(Guid id);
    void Add(Ticket ticket);
    bool Remove(Guid id);
}
