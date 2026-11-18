using Microsoft.VisualStudio.TestTools.UnitTesting;
using Mini_HelpDesk.Application;
using Mini_HelpDesk.Domain;
using Mini_HelpDesk.Infrastructure;

namespace Mini_HelpDesk.Tests;

[TestClass]
public sealed class TicketLogicTests
{
    [TestMethod]
    public void ValidatorAcceptsValidTicket()
    {
        var errors = TicketValidator.Validate("Awaria sprzętu", "Komputer nie uruchamia się.", TicketPriority.Wysoki);
        Assert.AreEqual(0, errors.Count);
    }

    [TestMethod]
    public void ValidatorRejectsShortNameAfterTrimming()
    {
        var errors = TicketValidator.Validate(" a ", "Komputer nie uruchamia się.", TicketPriority.Niski);
        Assert.IsTrue(errors.ContainsKey(nameof(Ticket.Name)));
    }

    [TestMethod]
    public void ValidatorRejectsShortDescriptionAfterTrimming()
    {
        var errors = TicketValidator.Validate("Drukarka", "  za krótki  ", TicketPriority.Niski);
        Assert.IsTrue(errors.ContainsKey(nameof(Ticket.Description)));
    }

    [TestMethod]
    public void ValidatorRequiresPriority()
    {
        var errors = TicketValidator.Validate("Drukarka", "Problem z drukowaniem.", null);
        Assert.IsTrue(errors.ContainsKey(nameof(Ticket.Priority)));
    }

    [TestMethod]
    public void CommandBusAddsTicketWithNewStatus()
    {
        var application = new TicketApplication(new InMemoryTicketRepository());
        application.CommandBus.Send(new AddTicketCommand("Awaria sieci", "Brak połączenia z internetem.", TicketPriority.Średni));
        var ticket = application.Queries.Handle(new GetTicketsQuery()).Single();

        Assert.AreEqual(TicketStatus.Nowe, ticket.Status);
        Assert.AreEqual("Awaria sieci", ticket.Name);
    }

    [TestMethod]
    public void AddHandlerBlocksInvalidTicket()
    {
        var repository = new InMemoryTicketRepository();
        var bus = new CommandBus();
        bus.Register(new AddTicketHandler(repository));

        var validationExceptionThrown = false;
        try
        {
            bus.Send(new AddTicketCommand("x", "Opis za krótki", TicketPriority.Niski));
        }
        catch (TicketValidationException)
        {
            validationExceptionThrown = true;
        }

        Assert.IsTrue(validationExceptionThrown, "Handler powinien odrzucić niepoprawne zgłoszenie.");
        Assert.AreEqual(0, repository.GetAll().Count);
    }

    [TestMethod]
    public void EditHandlerUpdatesValuesAndNotifiesChanges()
    {
        var repository = new InMemoryTicketRepository();
        var ticket = new Ticket("Drukarka", "Nie drukuje dokumentów.", TicketPriority.Niski);
        repository.Add(ticket);
        var changedProperties = new List<string?>();
        ticket.PropertyChanged += (_, args) => changedProperties.Add(args.PropertyName);
        var bus = new CommandBus();
        bus.Register(new EditTicketHandler(repository));

        bus.Send(new EditTicketCommand(ticket.Id, "Nowa nazwa", "Drukarka nie reaguje.", TicketPriority.Wysoki));

        Assert.AreEqual("Nowa nazwa", ticket.Name);
        Assert.AreEqual(TicketPriority.Wysoki, ticket.Priority);
        Assert.IsTrue(changedProperties.Contains(nameof(Ticket.Name)));
        Assert.IsTrue(changedProperties.Contains(nameof(Ticket.Description)));
        Assert.IsTrue(changedProperties.Contains(nameof(Ticket.Priority)));
    }

    [TestMethod]
    public void StatusHandlerChangesStatusAndNotifiesObservers()
    {
        var repository = new InMemoryTicketRepository();
        var ticket = new Ticket("Drukarka", "Nie drukuje dokumentów.", TicketPriority.Niski);
        repository.Add(ticket);
        var changedProperties = new List<string?>();
        ticket.PropertyChanged += (_, args) => changedProperties.Add(args.PropertyName);
        var bus = new CommandBus();
        bus.Register(new ChangeTicketStatusHandler(repository));

        bus.Send(new ChangeTicketStatusCommand(ticket.Id, TicketStatus.WTrakcie));

        Assert.AreEqual(TicketStatus.WTrakcie, ticket.Status);
        Assert.AreEqual("W trakcie", ticket.StatusText);
        Assert.IsTrue(changedProperties.Contains(nameof(Ticket.Status)));
        Assert.IsTrue(changedProperties.Contains(nameof(Ticket.StatusText)));
    }

    [TestMethod]
    public void DeleteHandlerRemovesTicket()
    {
        var repository = new InMemoryTicketRepository();
        var ticket = new Ticket("Drukarka", "Nie drukuje dokumentów.", TicketPriority.Niski);
        repository.Add(ticket);
        var bus = new CommandBus();
        bus.Register(new DeleteTicketHandler(repository));

        bus.Send(new DeleteTicketCommand(ticket.Id));

        Assert.AreEqual(0, repository.GetAll().Count);
    }
}
