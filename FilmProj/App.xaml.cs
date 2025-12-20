namespace FilmProj
{
    public partial class App : Application
    {


        public App()
        {
            InitializeComponent();

        }


        //keeps record of what theme is being used
        protected override Window CreateWindow(IActivationState? activationState)
        {
            // Apply saved theme
            bool darkMode = Preferences.Get("DarkMode", false);
            UserAppTheme = darkMode ? AppTheme.Dark : AppTheme.Light;

            Page startPage;

            if (UserService.HasUser())
            {
                startPage = new AppShell();
            }
            else
            {
                startPage = new UsernamePage();
            }

            return new Window(startPage);
        }
    }
}