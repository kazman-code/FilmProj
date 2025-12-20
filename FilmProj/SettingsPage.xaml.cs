namespace FilmProj;

public partial class SettingsPage : ContentPage
{
	public SettingsPage()
	{
		InitializeComponent();

        // This loads the users selected theme
        DarkModeSwitch.IsToggled = Preferences.Get("DarkMode", false);

        //Users username
        UsernameEntry.Text = Preferences.Get("username", "");
    }



    //darkmode toggle, saves the eyes!
    private void DarkModeSwitch_Toggled(object sender, ToggledEventArgs e)
    {
        Preferences.Set("DarkMode", e.Value);

        Application.Current!.UserAppTheme =
            e.Value ? AppTheme.Dark : AppTheme.Light;
    }

    //saves users chosen username
    private void Save_Clicked(object sender, EventArgs e)
    {
        Preferences.Set("username", UsernameEntry.Text);
        SavedLabel.IsVisible = true;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        UsernameLabel.Text = UserService.GetUsername();
    }

}