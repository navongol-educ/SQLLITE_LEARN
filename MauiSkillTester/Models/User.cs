using SQLite;

namespace Models;

[Table("Users")]
public class User
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [Unique, NotNull]
    public string Username { get; set; } = string.Empty;

    [NotNull]
    public string Password { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = "User"; // "User" או "Admin"

    public bool IsBlocked { get; set; } = false; // האם המשתמש חסום מכניסה למערכת

    [Ignore]
    public string RoleDisplay => Role == "Admin" ? "מנהל מערכת 👑" : "משתמש רשום 👤";

    [Ignore]
    public string StatusDisplay => IsBlocked ? "חסום 🚫" : "פעיל ✅";

    // מאפיין מחושב (לא נשמר ב-SQLite) שמחזיר true רק עבור משתמשים אחרים
    [Ignore]
    public bool IsNotCurrentUser => AppSession.CurrentUser == null || AppSession.CurrentUser.Id != Id;

    // אופציונלי: תגית זיהוי למשתמש המחובר כעת
    [Ignore]
    public string CurrentUserBadge => (AppSession.CurrentUser != null && AppSession.CurrentUser.Id == Id) ? "(אתה)" : string.Empty;

}
