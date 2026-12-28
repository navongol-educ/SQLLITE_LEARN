using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

public class ProfileViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _username = string.Empty;
    private string _email = string.Empty;
    private string _newPassword = string.Empty;
    private string _roleDisplay = string.Empty;

    public ProfileViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "הפרופיל שלי";

        SaveProfileCommand = new Command(
            execute: async () => await SaveProfileAsync(),
            canExecute: () => CanSave());
    }

    public string Username
    {
        get => _username;
        set { _username = value; OnPropertyChanged(); }
    }

    public string Email
    {
        get => _email;
        set
        {
            if (_email != value)
            {
                _email = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ValidationMessage));
                ((Command)SaveProfileCommand).ChangeCanExecute();
            }
        }
    }

    public string NewPassword
    {
        get => _newPassword;
        set
        {
            if (_newPassword != value)
            {
                _newPassword = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ValidationMessage));
                ((Command)SaveProfileCommand).ChangeCanExecute();
            }
        }
    }

    public string RoleDisplay
    {
        get => _roleDisplay;
        set { _roleDisplay = value; OnPropertyChanged(); }
    }

    public string ValidationMessage
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || !Email.Contains('.'))
                return "נא להזין כתובת אימייל תקינה.";
            if (!string.IsNullOrEmpty(NewPassword) && NewPassword.Length < 4)
                return "סיסמה חדשה חייבת להכיל לפחות 4 תווים.";
            return string.Empty;
        }
    }

    public ICommand SaveProfileCommand { get; }

    public void LoadCurrentUser()
    {
        var current = AppSession.CurrentUser;
        if (current == null) return;

        Username = current.Username;
        Email = current.Email;
        RoleDisplay = current.RoleDisplay;
        NewPassword = string.Empty;
        ((Command)SaveProfileCommand).ChangeCanExecute();
    }

    private bool CanSave()
    {
        return !IsLoading && AppSession.IsLoggedIn && string.IsNullOrEmpty(ValidationMessage);
    }

    private async Task SaveProfileAsync()
    {
        if (!CanSave() || AppSession.CurrentUser == null) return;

        try
        {
            IsLoading = true;
            ((Command)SaveProfileCommand).ChangeCanExecute();

            var userToUpdate = AppSession.CurrentUser;
            userToUpdate.Email = Email.Trim();

            if (!string.IsNullOrWhiteSpace(NewPassword))
            {
                userToUpdate.Password = NewPassword;
            }

            bool isSaved = await _databaseService.UpdateUserAsync(userToUpdate);

            if (isSaved)
            {
                NewPassword = string.Empty;
                await ShowAlertAsync("הצלחה", "פרטי הפרופיל עודכנו בהצלחה!", "אישור");
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            await ShowAlertAsync("אין הרשאה", ex.Message, "אישור");
        }
        finally
        {
            IsLoading = false;
            ((Command)SaveProfileCommand).ChangeCanExecute();
        }
    }
}
