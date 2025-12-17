namespace FilmProj;

public partial class FilmDetailsPage : ContentPage
{

	private Film currentFilm;

	public FilmDetailsPage(Film film)
	{
		InitializeComponent();
		currentFilm = film;
		BindingContext = film;


	}

	


    private async void AddToFav_Clicked(object sender, EventArgs e)
    {
        await FavouriteService.AddToFavouritesAsync(currentFilm);
        await DisplayAlert("Saved", "Added to favourites", "OK");
    }


}