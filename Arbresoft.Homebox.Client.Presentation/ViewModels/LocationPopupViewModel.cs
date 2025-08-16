using System.Windows.Input;
using Arbresoft.Homebox.Client.Application.Queries;
using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Presentation.Toolkit;
using MediatR;

namespace Arbresoft.Homebox.Client.Presentation.ViewModels;

public class LocationPopupViewModel : ViewModelBase
{
    private readonly IMediator _mediator;
    private Node _node;
    public ICommand AddLocationCommand { get; }
    public ICommand AddItemCommand { get; }

    public LocationPopupViewModel(IMediator mediator)
    {
        _mediator = mediator;
        AddLocationCommand = new Command(() => AddLocation());
        AddItemCommand = new Command(() => AddItem());
    }

    private ImageSource _itemPhotoSource;
    public ImageSource ItemPhotoSource
    {
        get => _itemPhotoSource;
        set
        {
            if (_itemPhotoSource == value) return;
            _itemPhotoSource = value;
            OnPropertyChanged();
        }
    }

    public bool IsItem => (Node?.Type ?? string.Empty) == NodeTypeNames.Item;
    public bool IsLocation => (Node?.Type ?? string.Empty) == NodeTypeNames.Location;
    
    public Node Node 
    { 
        get => _node;
        private set
        {
            _node = value; 
            OnPropertyChanged();
            OnPropertyChanged(nameof(IsItem));
            OnPropertyChanged(nameof(IsLocation));
        } 
    }
    
    public void SetNode(Node value)
    {
        Node = value;
        if (IsItem)
        {
            DownloadImage();
        }
    }

    private Task AddItem()
    {
        return Shell.Current.GoToAsync($"//addItem?parentId={Node.Id}", true);
    }

    private Task AddLocation()
    {
        return Shell.Current.GoToAsync($"//addLocation?parentId={Node.Id}", true);
    }
    
    private async Task DownloadImage()
    {
        var query = new GetItemPhotoQuery(Node.Id!);
        var result = await _mediator.Send(query);
        _ = result.Match(success => ItemPhotoSource = ImageSource.FromStream(() => success),
            error =>
            {
                SnackbarHelper.AlertAsync(error.Message);

                return null;
            });
    }
}