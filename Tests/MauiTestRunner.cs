using System.Reflection;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Mini_HelpDesk.Tests;

/*
klasa: MauiTestRunner

opis:
Uruchamia oznaczone testy MSTest wewnątrz aplikacji MAUI.

pola / właściwości:
brak
*/
public static class MauiTestRunner
{
    /*
    funkcja: RunAll

    opis:
    Odszukuje i wykonuje metody testowe, a następnie zwraca podsumowanie wyników.

    parametry:
    brak

    zwraca:
    string, liczba zaliczonych testów i ewentualne nazwy testów z błędami
    */
    public static string RunAll()
    {
        var testMethods = typeof(TicketLogicTests)
            .GetMethods(BindingFlags.Instance | BindingFlags.Public)
            .Where(method => method.GetCustomAttribute<TestMethodAttribute>() is not null)
            .ToArray();
        var failures = new List<string>();

        foreach (var method in testMethods)
        {
            try
            {
                method.Invoke(new TicketLogicTests(), null);
            }
            catch (Exception exception)
            {
                var cause = exception is TargetInvocationException { InnerException: not null } invocation
                    ? invocation.InnerException
                    : exception;
                failures.Add($"{method.Name}: {cause.Message}");
            }
        }

        var passed = testMethods.Length - failures.Count;
        return failures.Count == 0
            ? $"MSTest: {passed}/{testMethods.Length} testów zaliczonych."
            : $"MSTest: {passed}/{testMethods.Length} zaliczonych. {string.Join("; ", failures)}";
    }
}
