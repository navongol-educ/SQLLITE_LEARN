using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

public class EditUserViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;
    private User? _selectedUser;

    private string _username = string.Empty;
    private string _email = string.Empty;
    private bool _isAdminRole;
    private bool _isBlocked;
    private bool _canEditPermissions;

    public EditUserViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "עריכת פרטי משתמש";

        SaveCommand = new Command(
            execute: async () => await SaveUserAsync(),
            canExecute: () => CanSave());

        CancelCommand = new Command(async () => await GoBackAsync());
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
                ((Command)SaveCommand).ChangeCanExecute();
            }
        }
    }

    public bool IsAdminRole
    {
        get => _isAdminRole;
        set { _isAdminRole = value; OnPropertyChanged(); }
    }

    public bool IsBlocked
    {
        get => _isBlocked;
        set { _isBlocked = value; OnPropertyChanged(); }
    }

    // מונע ממנהל לחסום או להסיר הרשאת ניהול לעצמו
    public bool CanEditPermissions
    {
        get => _canEditPermissions;
        set { _canEditPermissions = value; OnPropertyChanged(); }
    }

    public string ValidationMessage
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || !Email.Contains('.'))
                return "נא להזין כתובת אימייל תקינה.";
            return string.Empty;
        }
    }

    public ICommand SaveCommand { get; }
    public ICommand CancelCommand { get; }

    public void LoadSelectedUser()
    {
        if (AppSession.SelectedUserForEdit == null || !AppSession.IsAdmin) return;

        _selectedUser = AppSession.SelectedUserForEdit;
        Title = $"עריכת משתמש: {_selectedUser.Username}";
        Username = _selectedUser.Username;
        Email = _selectedUser.Email;
        IsAdminRole = _selectedUser.Role == "Admin";
        IsBlocked = _selectedUser.IsBlocked;

        CanEditPermissions = AppSession.CurrentUser == null || _selectedUser.Id != AppSession.CurrentUser.Id;
        ((Command)SaveCommand).ChangeCanExecute();
    }

    private bool CanSave()
    {
        return !IsLoading && _selectedUser != null && AppSession.IsAdmin && string.IsNullOrEmpty(ValidationMessage);
    }

    private async Task SaveUserAsync()
    {
        if (!CanSave() || _selectedUser == null) return;

        try
        {
            IsLoading = true;
            ((Command)SaveCommand).ChangeCanExecute();

            _selectedUser.Email = Email.Trim();
            if (CanEditPermissions)
            {
                _selectedUser.Role = IsAdminRole ? "Admin" : "User";
                _selectedUser.IsBlocked = IsBlocked;
            }

            bool updated = await _databaseService.UpdateUserAsync(_selectedUser);
            if (updated)
            {
                await ShowAlertAsync("הצלחה", $"פרטי המשתמש {_selectedUser.Username} עודכנו בהצלחה!", "אישור");
                await GoBackAsync();
            }
            else
            {
                await ShowAlertAsync("שגיאה", "לא ניתן היה לעדכן את פרטי המשתמש.", "אישור");
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            await ShowAlertAsync("גישה נדחתה", ex.Message, "אישור");
        }
        finally
        {
            IsLoading = false;
            ((Command)SaveCommand).ChangeCanExecute();
        }
    }

    private async Task GoBackAsync()
    {
        AppSession.SelectedUserForEdit = null;
        if (Shell.Current != null)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
