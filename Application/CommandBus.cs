namespace Mini_HelpDesk.Application;

/*
klasa: ICommandHandler

opis:
Definiuje handler wykonujący operację zapisu dla konkretnego typu komendy.

pola / właściwości:
brak
*/
public interface ICommandHandler<in TCommand> where TCommand : ICommand
{
    /*
    funkcja: Handle

    opis:
    Wykonuje operację opisaną przez komendę.

    parametry:
    command, TCommand, komenda przekazana do handlera

    zwraca:
    void, nic nie zwraca
    */
    void Handle(TCommand command);
}

/*
klasa: CommandBus

opis:
Kieruje komendy do zarejestrowanych handlerów, oddzielając wywołanie od wykonania operacji.

pola / właściwości:
_handlers, Dictionary<Type, Action<ICommand>>, zarejestrowane handlery komend
*/
public sealed class CommandBus
{
    private readonly Dictionary<Type, Action<ICommand>> _handlers = [];

    /*
    funkcja: Register

    opis:
    Rejestruje handler dla typu komendy.

    parametry:
    handler, ICommandHandler<TCommand>, handler obsługujący dany typ komendy

    zwraca:
    void, nic nie zwraca
    */
    public void Register<TCommand>(ICommandHandler<TCommand> handler) where TCommand : ICommand
    {
        _handlers[typeof(TCommand)] = command => handler.Handle((TCommand)command);
    }

    /*
    funkcja: Send

    opis:
    Przekazuje komendę do zarejestrowanego handlera.

    parametry:
    command, TCommand, komenda do wykonania

    zwraca:
    void, nic nie zwraca
    */
    public void Send<TCommand>(TCommand command) where TCommand : ICommand
    {
        if (!_handlers.TryGetValue(typeof(TCommand), out var handler))
        {
            throw new InvalidOperationException($"Brak handlera dla komendy {typeof(TCommand).Name}.");
        }

        handler(command);
    }
}
