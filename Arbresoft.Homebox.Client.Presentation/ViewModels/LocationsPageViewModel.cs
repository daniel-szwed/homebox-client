using System.Collections.ObjectModel;
using Arbresoft.Homebox.Client.Application.Queries;
using Arbresoft.Homebox.Client.Presentation.Toolkit;
using MediatR;

namespace Arbresoft.Homebox.Client.Presentation.ViewModels;

public class LocationsPageViewModel(IMediator mediator) : ViewModelBase
{
    private bool _isLoading;
    public ObservableCollection<TreeListViewModel> Nodes { get; set; } = new();

    public bool IsLoading
    {
        get => _isLoading;
        set
        {
            if (value != _isLoading)
            {
                _isLoading = value;
                OnPropertyChanged();
            }
        } 
    }

    public async Task GetLocationsTreeWithItems()
    {
        IsLoading = true;
        var query = new GetLocationsTreeWithItemsQuery();
        var result = await mediator.Send(query);
        _ = result.Match(nodes =>
        {
            var treeNodes = nodes?.Select(node => new TreeListViewModel(node));
            MergeTree(Nodes, treeNodes);
            UpdateExpandIcon(Nodes);
            
            return nodes;
        },  exception =>
        { 
            SnackbarHelper.AlertAsync(exception.Message);

            return [];
        });
        
        IsLoading = false;

    }

    private void UpdateExpandIcon(ObservableCollection<TreeListViewModel> nodes)
    {
        foreach (var treeNode in nodes)
        {
            treeNode.UpdateExpandIcon();
            UpdateExpandIcon(treeNode.Children);
        }
    }

    void MergeTree(ObservableCollection<TreeListViewModel> target, IEnumerable<TreeListViewModel> source)
    {
        foreach (var srcNode in source)
        {
            var existing = target.FirstOrDefault(n => n.Id == srcNode.Id);
            if (existing == null)
            {
                target.Add(srcNode);
            }
            else
            {
                existing.Name = srcNode.Name;
                MergeTree(existing.Children, srcNode.Children);
            }
        }
    }
}