using Arbresoft.Homebox.Client.Presentation.ViewModels;

namespace Arbresoft.Homebox.Client.Presentation.Pages;

public partial class LocationsPage : ContentPage
{
    public LocationsPage(LocationsPageViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is LocationsPageViewModel viewModel)
            await viewModel.GetLocationsTreeWithItems();
    }
}