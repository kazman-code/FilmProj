

namespace FilmProj;

public partial class FavouritesPage : ContentPage
{
	public FavouritesPage()
	{
		InitializeComponent();
	}

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        FavCollection.ItemsSource = await FavouriteService.GetFavouritesAsync();
    }
}