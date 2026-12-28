using Models;
using Services;
using ViewModels;

namespace Views;

public partial class ProfilePage : ContentPage
{
    public ProfilePage() : this(new ProfileViewModel(new SQLiteDatabaseService()))
    {
    }

    public ProfilePage(ProfileViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!AppSession.IsLoggedIn)
        {
            await Shell.Current.GoToAsync("//WelcomePage");
            return;
        }

        if (BindingContext is ProfileViewModel viewModel)
        {
            viewModel.LoadCurrentUser();
        }
    }
}
