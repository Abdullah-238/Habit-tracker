namespace Habit_tracker
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();


            _LoadAppTheme();

            MainPage = new AppShell();

        }


       

        void _LoadAppTheme()
        {
            string Mode = Preferences.Default.Get("Mode", "");


            switch (Mode)
            {
                case "Default":
                    Application.Current.UserAppTheme = AppTheme.Unspecified;
                    break;
                case "Dark":
                    Application.Current.UserAppTheme = AppTheme.Dark;
                    break;
                case "Light":
                    Application.Current.UserAppTheme = AppTheme.Light;
                    break;
                default:
                    Application.Current.UserAppTheme = AppTheme.Unspecified;
                    break;
            }
        }
    }
}
