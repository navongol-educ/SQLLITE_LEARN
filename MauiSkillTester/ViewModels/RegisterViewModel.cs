using System.Windows.Input;
using Models;
using Services;

namespace ViewModels;

public class RegisterViewModel : BaseViewModel
{
    private readonly IDatabaseService _databaseService;

    private string _username = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;

    public RegisterViewModel(IDatabaseService databaseService)
    {
        _databaseService = databaseService;
        Title = "הרשמה";

        // חיבור הפקודה גם לפעולת הביצוע וגם לתנאי הזמינות (CanExecute)
        RegisterCommand = new Command(
            execute: async () => await RegisterAsync(),
            canExecute: () => CanRegister());
    }

    public string Username
    {
        get => _username;
        set
        {
            if (_username != value)
            {
                _username = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ValidationMessage));
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }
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
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (_password != value)
            {
                _password = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPasswordMatch));
                OnPropertyChanged(nameof(ValidationMessage));
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (_confirmPassword != value)
            {
                _confirmPassword = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsPasswordMatch));
                OnPropertyChanged(nameof(ValidationMessage));
                ((Command)RegisterCommand).ChangeCanExecute();
            }
        }
    }

    // מאפיין מחושב לחיווי בזמן אמת האם הסיסמאות תואמות
    public bool IsPasswordMatch => !string.IsNullOrEmpty(Password) && Password == ConfirmPassword;

    // מאפיין מחושב המנחה את המשתמש בזמן אמת מה חסר כדי להפעיל את הכפתור
    public string ValidationMessage
    {
        get
        {
            if (string.IsNullOrWhiteSpace(Username) || Username.Trim().Length < 3)
                return "שם משתמש חייב להכיל לפחות 3 תווים.";
            if (string.IsNullOrWhiteSpace(Email) || !Email.Contains('@') || !Email.Contains('.'))
                return "נא להזין כתובת אימייל תקינה.";
            if (string.IsNullOrWhiteSpace(Password) || Password.Length < 4)
                return "הסיסמה חייבת להכיל לפחות 4 תווים.";
            if (Password != ConfirmPassword)
                return "הסיסמאות אינן תואמות.";
            return string.Empty; // הכול תקין!
        }
    }

    public ICommand RegisterCommand { get; }

    private bool CanRegister()
    {
        // הכפתור פעיל רק כשלא מתבצעת טעינה וכל כללי הוולידציה תקינים
        return !IsLoading && string.IsNullOrEmpty(ValidationMessage);
    }

    private async Task RegisterAsync()
    {
        if (!CanRegister()) return;

        try
        {
            IsLoading = true;
            ((Command)RegisterCommand).ChangeCanExecute();

            var newUser = new User
            {
                Username = Username.Trim(),
                Email = Email.Trim(),
                Password = Password,
                Role = "User"
            };

            bool isSuccess = await _databaseService.RegisterUserAsync(newUser);

            if (isSuccess)
            {
                await ShowAlertAsync("הצלחה", "החשבון נוצר בהצלחה! כעת ניתן להתחבר", "אישור");
                await Shell.Current.GoToAsync(".."); // חזרה למסך הכניסה
            }
            else
            {
                await ShowAlertAsync("שגיאה", "שם המשתמש כבר קיים במערכת", "אישור");
            }
        }
        finally
        {
            IsLoading = false;
            ((Command)RegisterCommand).ChangeCanExecute();
        }
    }
}
