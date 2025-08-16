using System.Windows.Input;
using Arbresoft.Homebox.Client.Application.Commands;
using Arbresoft.Homebox.Client.Presentation.Toolkit;
using MediatR;

namespace Arbresoft.Homebox.Client.Presentation.ViewModels;

public class AddLocationPageViewModel : ViewModelBase
{
    private readonly IMediator _mediator;
    private string _locationName;
    private string _locationDescription;
    private string _parentId;
    public ICommand SubmitCommand { get; }

    public AddLocationPageViewModel(IMediator mediator)
    {
        _mediator = mediator;
        SubmitCommand = new Command(() => Submit());
    }
    
    public string ParentId
    {
        get => _parentId;
        set
        {
            if (_parentId == value) return;
            _parentId = value;
            OnPropertyChanged();
        }
    }
    
    public string LocationName
    {
        get => _locationName;
        set
        {
            if (_locationName == value) return;
            _locationName = value;
            OnPropertyChanged();
        }
    }

    public string LocationDescription
    {
        get => _locationDescription;
        set
        {
            if (_locationDescription == value) return;
            _locationDescription = value;
            OnPropertyChanged();
        }
    }

    private async Task Submit()
    {
        var command = new AddLocationCommand(ParentId, LocationName, LocationDescription);
        var result = await _mediator.Send(command);
        _ = result.Match(success => success,
            error =>
            {
                SnackbarHelper.AlertAsync(error.Message);

                return false;
            });
        
        await Shell.Current.GoToAsync("//locations", true);
    }
}