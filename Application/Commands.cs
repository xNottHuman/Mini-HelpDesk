using Mini_HelpDesk.Domain;

namespace Mini_HelpDesk.Application;

/*
klasa: ICommand

opis:
Oznacza typy reprezentujące operacje zmieniające dane.

pola / właściwości:
brak
*/
public interface ICommand
{
}

/*
klasa: AddTicketCommand

opis:
Przenosi dane potrzebne do utworzenia zgłoszenia.

pola / właściwości:
Name, string, nazwa zgłoszenia
Description, string, opis zgłoszenia
Priority, TicketPriority?, wybrany priorytet
*/
public sealed record AddTicketCommand(string Name, string Description, TicketPriority? Priority) : ICommand;

/*
klasa: EditTicketCommand

opis:
Przenosi identyfikator oraz zmienione dane istniejącego zgłoszenia.

pola / właściwości:
Id, Guid, identyfikator edytowanego zgłoszenia
Name, string, nowa nazwa zgłoszenia
Description, string, nowy opis zgłoszenia
Priority, TicketPriority?, nowy priorytet
*/
public sealed record EditTicketCommand(Guid Id, string Name, string Description, TicketPriority? Priority) : ICommand;

/*
klasa: DeleteTicketCommand

opis:
Wskazuje zgłoszenie przeznaczone do usunięcia.

pola / właściwości:
Id, Guid, identyfikator zgłoszenia
*/
public sealed record DeleteTicketCommand(Guid Id) : ICommand;

/*
klasa: ChangeTicketStatusCommand

opis:
Przenosi identyfikator zgłoszenia oraz nowy status.

pola / właściwości:
Id, Guid, identyfikator zgłoszenia
Status, TicketStatus, nowy status zgłoszenia
*/
public sealed record ChangeTicketStatusCommand(Guid Id, TicketStatus Status) : ICommand;
