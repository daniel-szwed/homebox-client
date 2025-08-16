using System.Collections.ObjectModel;
using System.Windows.Input;
using Arbresoft.Homebox.Client.Domain;
using Arbresoft.Homebox.Client.Presentation.Toolkit;

namespace Arbresoft.Homebox.Client.Presentation.ViewModels;

public class TreeListViewModel : ViewModelBase
{
    private readonly Node _value;
    private bool _isExpanded;
    public TreeListViewModel Parent { get; }
    public ICommand ShowPopupCommand { get; }
    public ObservableCollection<TreeListViewModel> Children { get; set; }

    public TreeListViewModel(Node value, TreeListViewModel parent = null)
    {
        Parent = parent;
        _value = value;
        Name = value.Name;
        var children = value.Children
            .Select(node => new TreeListViewModel(node, this));
        Children = new ObservableCollection<TreeListViewModel>(children);
        ShowPopupCommand = new Command(() => ShowPopup());
    }

    public string Name { get; set; }
    public string Id => _value.Id;

    public string ExpandIcon
    {
        get
        {
            if (_isExpanded)
                return "expanded.png";
            if (Children.Any())
                return "expandable.png";
            
            return string.Empty;
        }
    }
    
    public string Icon
    {
        get
        {
            return _value.Type switch
            {
                NodeTypeNames.Location => "location.png",
                NodeTypeNames.Item => "item.png",
                _ => string.Empty
            };
        }
    }
    
    public bool IsExpanded
    {
        get => _isExpanded;
        set
        {
            if (_isExpanded == value) return;
            _isExpanded = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(ExpandIcon));
        }
    }

    public void UpdateExpandIcon()
    {
        OnPropertyChanged(nameof(ExpandIcon));
    }
    
    private void ShowPopup()
    {
        PopupServiceProvider.Instance.GetPopupService().ShowPopup<LocationPopupViewModel>(
            onPresenting: viewModel => viewModel.SetNode(_value));
    }
}