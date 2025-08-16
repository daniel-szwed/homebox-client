using Arbresoft.Homebox.Client.Presentation.Models;
using Arbresoft.Homebox.Client.Presentation.ViewModels;
using CommunityToolkit.Maui.Core;
using CommunityToolkit.Maui.Views;

namespace Arbresoft.Homebox.Client.Presentation.Views;

public partial class TreeList : ContentView
{
    public TreeList()
    {
        InitializeComponent();
    }
    
    public void OnExpandedChanged(object sender, ExpandedChangedEventArgs e)
    {
        var node = (TreeListViewModel)((Expander)sender).BindingContext;
        if (node.Children.Any())
        {
            node.IsExpanded = e.IsExpanded;
        }
    }
}