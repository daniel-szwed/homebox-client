using Arbresoft.Homebox.Client.Presentation.ViewModels;

namespace Arbresoft.Homebox.Client.Presentation.Pages;

public partial class AddLocationPage : ContentPage, IQueryAttributable
{
    
    public AddLocationPage(AddLocationPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        ParentId.Text = query["parentId"]?.ToString() ?? string.Empty;
    }
}