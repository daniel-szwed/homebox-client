using CommunityToolkit.Maui.Core;

namespace Arbresoft.Homebox.Client.Presentation.Toolkit;

public class PopupServiceProvider
{
    private static PopupServiceProvider instance = null;
    private static readonly object padlock = new object();
    private IPopupService popupService = null;

    private PopupServiceProvider()
    {
    }

    public static PopupServiceProvider Instance
    {
        get
        {
            lock (padlock)
            {
                if (instance == null)
                {
                    instance = new PopupServiceProvider();
                }
                return instance;
            }
        }
    }
    
    public IPopupService GetPopupService() => popupService;
    public void SetPopupService(IPopupService value)
    {
        popupService = value;
    }
}