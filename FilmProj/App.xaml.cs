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

            bool darkMode = Preferences.Get("DarkMode", false);
            UserAppTheme = darkMode ? AppTheme.Dark : AppTheme.Light;
            return new Window(new AppShell());
        }


    }
}