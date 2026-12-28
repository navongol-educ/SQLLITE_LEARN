using Models;
using Services;
using ViewModels;

namespace Views;

public partial class AdminUsersPage : ContentPage
{
    public AdminUsersPage() : this(new AdminUsersViewModel(new SQLiteDatabaseService()))
    {
    }

    public AdminUsersPage(AdminUsersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!AppSession.IsAdmin)
        {
            await Shell.Current.GoToAsync("//MainPage");
            return;
        }

        if (BindingContext is AdminUsersViewModel viewModel)
        {
            await viewModel.LoadUsersAsync();
        }
    }
}
