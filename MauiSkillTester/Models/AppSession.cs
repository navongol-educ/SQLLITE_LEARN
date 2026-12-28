namespace Models;

public static class AppSession
{
    public static User? CurrentUser { get; private set; }

    // מאפיין עזר להעברת משתמש לעריכה ע"י מנהל מערכת
    public static User? SelectedUserForEdit { get; set; }

    public static bool IsLoggedIn => CurrentUser != null;
    public static bool IsGuest => CurrentUser == null;
    public static bool IsAdmin => CurrentUser != null && CurrentUser.Role == "Admin";

    public static event Action? SessionChanged;

    public static void Login(User user)
    {
        CurrentUser = user;
        SelectedUserForEdit = null;
        SessionChanged?.Invoke();
    }

    public static void Logout()
    {
        CurrentUser = null;
        SelectedUserForEdit = null;
        SessionChanged?.Invoke();
    }
}
