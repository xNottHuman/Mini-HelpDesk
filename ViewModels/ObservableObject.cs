using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Mini_HelpDesk.ViewModels;

/*
klasa: ObservableObject

opis:
Zapewnia bazową implementację INotifyPropertyChanged dla obiektów ViewModel.

pola / właściwości:
PropertyChanged, PropertyChangedEventHandler?, zdarzenie informujące bindingi o zmianie właściwości
*/
public abstract class ObservableObject : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler? PropertyChanged;

    protected bool SetProperty<T>(ref T field, T value, [CallerMemberName] string? propertyName = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
        {
            return false;
        }

        field = value;
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
