using Services;
using Models;
using System.Windows.Input;


namespace ViewModels
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IDatabaseService _databaseService;



        private string _username = string.Empty;
        private string _password = string.Empty;

        public string Username
        {
            get => _username;
            set
            {
                if (_username != value)
                {
                    _username = value;
                    OnPropertyChanged();
                    ((Command)LoginCommand).ChangeCanExecute();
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
                    ((Command)LoginCommand).ChangeCanExecute();
                }
            }
        }

        public ICommand LoginCommand { get; }
        public ICommand NavigateToRegisterCommand { get; }

        public LoginViewModel(IDatabaseService databaseService)
        {
            _databaseService = databaseService;

            // הגדרת מאפיין הכותרת הקיים ב-BaseViewModel
            Title = "התחברות למערכת";

            LoginCommand = new Command(async () => await LoginAsync(), CanLogin);
            NavigateToRegisterCommand = new Command(async () => await NavigateToRegisterAsync());
        }

        private bool CanLogin()
        {
            // הכפתור יהיה אפור/מנוטרל כל עוד אחד מהשדות ריק
            return !string.IsNullOrWhiteSpace(Username) && !string.IsNullOrWhiteSpace(Password);
        }

        // שיטה שגויה זו הייתה קיימת לפני השדרוג של האימות, היא נשארה כאן כעדות לשינוי

        //private async Task OnLoginAsync()
        //{
        //    if (IsLoading) return;

        //    IsLoading = true;
        //    ((Command)LoginCommand).ChangeCanExecute();

        //    var user = await _databaseService.GetUserAsync(Username.Trim());

        //    IsLoading   = false;
        //    ((Command)LoginCommand).ChangeCanExecute();

        //    if (user != null && user.Password == Password)
        //    {
        //        AppSession.CurrentUser = user;

        //        await ShowAlertAsync("ברוך הבא", $"שלום {user.Username}!", "כניסה");
        //        // ניווט ישיר ופשוט למסך הראשי
        //        await Shell.Current.GoToAsync("MainPage");
        //    }
        //    else
        //    {
        //        await ShowAlertAsync("שגיאה", "שם משתמש או סיסמה שגויים", "נסה שוב");
        //    }
        //}


        private async Task LoginAsync()
        {
            if (IsLoading) return;

            IsLoading = true;
            ((Command)LoginCommand).ChangeCanExecute();

            // קריאה למתודה המאובטחת החדשה
            var user = await _databaseService.ValidateUserAsync(Username.Trim(), Password);

            IsLoading = false;
            ((Command)LoginCommand).ChangeCanExecute();
            if (user != null)
            {
                // במקום AppSession.CurrentUser = user; (שחסום ב-private set ולא מעדכן את התפריט)
                AppSession.Login(user);

                await ShowAlertAsync("ברוך הבא", $"שלום {user.Username}!", "אישור");

                // ה- // קריטי כדי להחליף את מצב המסך הראשי ולפתוח את תפריט הצד
                await Shell.Current.GoToAsync("//MainPage");
            }
            else
            {
                await ShowAlertAsync("שגיאה", "שם משתמש או סיסמה שגויים", "אישור");
            }

        }


        private async Task NavigateToRegisterAsync()
        {
            await Shell.Current.GoToAsync("RegisterPage");
        }
    }
}

