namespace FilmProj;

public partial class FilmDetailsPage : ContentPage
{
    private Film currentFilm;

    public FilmDetailsPage()
    {
        InitializeComponent();
    }

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();

        currentFilm = BindingContext as Film;
    }

    private async void AddToFav_Clicked(object sender, EventArgs e)
    {
        if (currentFilm == null)
            return;

        await FavouriteService.AddToFavouritesAsync(currentFilm);
        await DisplayAlert("Saved", "Added to favourites", "OK");
    }
}