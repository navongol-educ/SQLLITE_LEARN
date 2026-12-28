using Models;
using Services;
using ViewModels;

namespace Views;

public partial class EditUserPage : ContentPage
{
    public EditUserPage() : this(new EditUserViewModel(new SQLiteDatabaseService()))
    {
    }

    public EditUserPage(EditUserViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        if (!AppSession.IsAdmin || AppSession.SelectedUserForEdit == null)
        {
            if (Shell.Current != null)
            {
                await Shell.Current.GoToAsync("//MainPage");
            }
            return;
        }

        if (BindingContext is EditUserViewModel viewModel)
        {
            viewModel.LoadSelectedUser();
        }
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
        AppSession.SelectedUserForEdit = null;
    }
}
