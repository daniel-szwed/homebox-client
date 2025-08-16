using Arbresoft.Homebox.Client.Presentation.ViewModels;
using CommunityToolkit.Maui.Views;

namespace Arbresoft.Homebox.Client.Presentation.Popups;

public partial class LocationPopup : Popup
{
    public LocationPopup(LocationPopupViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}