using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Arbresoft.Homebox.Client.Presentation.Models;

public class Setting : INotifyPropertyChanged
{
    public event PropertyChangedEventHandler PropertyChanged;

    private string _apiUrl;
    private string _userName;
    private string _password;

    public string ApiUrl
    {
        get => _apiUrl;
        set
        {
            if (_apiUrl != value)
            {
                _apiUrl = value;
                OnPropertyChanged();
            }
        }
    }

    public string UserName
    {
        get => _userName;
        set
        {
            if (_userName != value)
            {
                _userName = value;
                OnPropertyChanged();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
            };
        }
    }

    protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}