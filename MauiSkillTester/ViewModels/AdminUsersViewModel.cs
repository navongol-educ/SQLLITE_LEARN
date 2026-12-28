using System.Collections.ObjectModel;
using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

public class AdminUsersViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    public ObservableCollection<User> Users { get; } = new();

    public AdminUsersViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "ניהול משתמשים";

        LoadUsersCommand = new Command(async () => await LoadUsersAsync());
        EditUserCommand = new Command<User>(async (user) => await EditUserDetailsAsync(user));
        ToggleBlockCommand = new Command<User>(async (user) => await ToggleBlockUserAsync(user));
        ToggleAdminRoleCommand = new Command<User>(async (user) => await ToggleAdminRoleAsync(user));
        DeleteUserCommand = new Command<User>(async (user) => await DeleteUserAsync(user));
    }

    public ICommand LoadUsersCommand { get; }
    public ICommand EditUserCommand { get; }
    public ICommand ToggleBlockCommand { get; }
    public ICommand ToggleAdminRoleCommand { get; }
    public ICommand DeleteUserCommand { get; }

    public async Task LoadUsersAsync()
    {
        if (IsLoading || !AppSession.IsAdmin) return;

        try
        {
            IsLoading = true;
            Users.Clear();

            List<User> dbUsers = await _databaseService.GetAllUsersAsync();
            foreach (var user in dbUsers)
            {
                Users.Add(user);
            }
        }
        catch (UnauthorizedAccessException ex)
        {
            await ShowAlertAsync("גישה נדחתה", ex.Message, "אישור");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task EditUserDetailsAsync(User? user)
    {
        if (user == null || Shell.Current == null || !AppSession.IsAdmin) return;

        AppSession.SelectedUserForEdit = user;
        await Shell.Current.GoToAsync("EditUserPage");
    }



    private async Task ToggleBlockUserAsync(User? user)
    {
        if (user == null || await IsSelfActionAsync(user, "אין אפשרות לחסום את החשבון שלך.")) return;

        user.IsBlocked = !user.IsBlocked;
        bool updated = await _databaseService.UpdateUserAsync(user);

        if (updated)
        {
            RefreshItemInCollection(user);
            string msg = user.IsBlocked ? $"המשתמש {user.Username} נחסם." : $"החסימה של {user.Username} הוסרה.";
            await ShowAlertAsync("עדכון סטטוס", msg, "אישור");
        }
    }

    private async Task ToggleAdminRoleAsync(User? user)
    {
        if (user == null || await IsSelfActionAsync(user, "אין אפשרות לשנות את הרשאת המנהל של עצמך.")) return;

        user.Role = user.Role == "Admin" ? "User" : "Admin";
        bool updated = await _databaseService.UpdateUserAsync(user);

        if (updated)
        {
            RefreshItemInCollection(user);
            string roleName = user.Role == "Admin" ? "מנהל מערכת" : "משתמש רגיל";
            await ShowAlertAsync("עדכון הרשאות", $"הרשאתו של {user.Username} שונתה ל: {roleName}.", "אישור");
        }
    }

    private async Task DeleteUserAsync(User? user)
    {
        if (user == null || await IsSelfActionAsync(user, "אין אפשרות למחוק את החשבון שלך.")) return;

        bool confirm = await ShowConfirmAsync(
            "מחיקת משתמש",
            $"האם למחוק לצמיתות את המשתמש '{user.Username}'?",
            "מחק",
            "ביטול");

        if (!confirm) return;

        bool deleted = await _databaseService.DeleteUserAsync(user.Id);
        if (deleted)
        {
            Users.Remove(user);
        }
    }

    private async Task<bool> IsSelfActionAsync(User targetUser, string message)
    {
        if (AppSession.CurrentUser != null && targetUser.Id == AppSession.CurrentUser.Id)
        {
            await ShowAlertAsync("פעולה חסומה", message, "הבנתי");
            return true;
        }
        return false;
    }

    private void RefreshItemInCollection(User user)
    {
        int index = Users.IndexOf(user);
        if (index >= 0)
        {
            Users[index] = user;
        }
    }
}
