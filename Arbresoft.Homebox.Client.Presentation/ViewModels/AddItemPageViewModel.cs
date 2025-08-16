using Arbresoft.Homebox.Client.Application.Commands;
using Arbresoft.Homebox.Client.Presentation.Toolkit;
using MediatR;

namespace Arbresoft.Homebox.Client.Presentation.ViewModels;

public class AddItemPageViewModel : ViewModelBase
{
    private readonly IMediator _mediator;
    private string _parentId;
    private string _itemName;
    private string _itemDescription;
    private bool _isLoading;
    public Command SubmitCommand { get; set; }

    public AddItemPageViewModel(IMediator mediator)
    {
        _mediator = mediator;
        SubmitCommand = new Command(() => Submit());
    }

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (value == _isLoading) return;
            _isLoading = value;
            OnPropertyChanged();
        } 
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

    public string ItemName
    {
        get => _itemName;
        set
        {
            if (_itemName == value) return;
            _itemName = value;
            OnPropertyChanged();
        }
    }

    public string ItemDescription
    {
        get => _itemDescription;
        set
        {
            if (_itemDescription == value) return;
            _itemDescription = value;
            OnPropertyChanged();
        }
    }

    private async Task Submit()
    {
        IsLoading = true;
        var command = new AddItemCommand(
            ParentId,
            ItemName,
            ItemDescription,
            await PhotoHelper.TakePhotoAsync());
        var result = await _mediator.Send(command);
        _ = result.Match(success => success,
            error =>
            {
                SnackbarHelper.AlertAsync(error.Message);

                return false;
            });
        IsLoading = false;
        await Shell.Current.GoToAsync("//locations", true);
    }
}