namespace FilmProj
{
    public partial class UsernamePage : ContentPage
    {
        public UsernamePage()
        {
            InitializeComponent();
        }

        private void Continue_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UsernameEntry.Text))
                return;

            UserService.SaveUsername(UsernameEntry.Text.Trim());

            Application.Current!.Windows[0].Page = new AppShell();
        }
    }
}