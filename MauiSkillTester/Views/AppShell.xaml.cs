using ViewModels;

namespace Views;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        BindingContext = new AppShellViewModel();

        // רישום נתיבים (Routes) של מסכים שאליהם מנווטים מתוך WelcomePage
        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
        Routing.RegisterRoute("EditUserPage", typeof(EditUserPage));

    }
}
