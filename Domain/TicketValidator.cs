namespace Mini_HelpDesk.Domain;

/*
klasa: TicketValidator

opis:
Sprawdza wymagane dane zgłoszenia i zwraca błędy przypisane do pól.

pola / właściwości:
brak
*/
public static class TicketValidator
{
    /*
    funkcja: Validate

    opis:
    Waliduje nazwę, opis i priorytet zgłoszenia.

    parametry:
    name, string?, nazwa zgłoszenia
    description, string?, opis zgłoszenia
    priority, TicketPriority?, wybrany priorytet

    zwraca:
    IReadOnlyDictionary<string, string>, błędy walidacji przypisane do nazw pól
    */
    public static IReadOnlyDictionary<string, string> Validate(string? name, string? description, TicketPriority? priority)
    {
        var errors = new Dictionary<string, string>();
        var normalizedName = name?.Trim() ?? string.Empty;
        var normalizedDescription = description?.Trim() ?? string.Empty;

        if (normalizedName.Length < 3)
        {
            errors[nameof(Ticket.Name)] = "Nazwa musi mieć co najmniej 3 znaki.";
        }

        if (normalizedDescription.Length < 10)
        {
            errors[nameof(Ticket.Description)] = "Opis musi mieć co najmniej 10 znaków.";
        }

        if (priority is null || !Enum.IsDefined(priority.Value))
        {
            errors[nameof(Ticket.Priority)] = "Wybierz priorytet zgłoszenia.";
        }

        return errors;
    }
}
