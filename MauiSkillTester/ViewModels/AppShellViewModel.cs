using System.Windows.Input;
using Models;

namespace ViewModels;

public class AppShellViewModel : BaseViewModel
{
    public AppShellViewModel()
    {
        LogoutCommand = new Command(async () => await LogoutAsync());
        AppSession.SessionChanged += RefreshPermissions;
    }

    public bool IsGuest => AppSession.IsGuest;
    public bool IsLoggedIn => AppSession.IsLoggedIn;
    public bool IsAdmin => AppSession.IsAdmin;

    public string GreetingText => AppSession.CurrentUser != null
        ? $"שלום, {AppSession.CurrentUser.Username} ({AppSession.CurrentUser.RoleDisplay})"
        : "שלום, אורח";

    public ICommand LogoutCommand { get; }

    public void RefreshPermissions()
    {
        OnPropertyChanged(nameof(IsGuest));
        OnPropertyChanged(nameof(IsLoggedIn));
        OnPropertyChanged(nameof(IsAdmin));
        OnPropertyChanged(nameof(GreetingText));
    }

    private async Task LogoutAsync()
    {
        AppSession.Logout();
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("//WelcomePage");
        }
    }
}
