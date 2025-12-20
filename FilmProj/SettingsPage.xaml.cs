namespace FilmProj;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();

        // This loads the users selected theme
        DarkModeSwitch.IsToggled = Preferences.Get("DarkMode", false);

    }



    //darkmode toggle, saves the eyes!
    private void DarkModeSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("DarkMode", e.Value);

        Application.Current!.UserAppTheme =
            e.Value ? AppTheme.Dark : AppTheme.Light;
    }

   

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UsernameLabel.Text = UserService.GetUsername();
    }
    //swaps users
    private void SwitchUser_Clicked(object sender, EventArgs e)
    {
        Preferences.Remove("username");

        Application.Current!.Windows[0].Page = new UsernamePage();
    }


}