using System.Xml.Serialization;

namespace FilmProj
{
    public partial class MainPage : ContentPage
    {
        

        private MovieService movieService = new MovieService();
        private List<Film> allFilms = new List<Film>();


        public MainPage()
        {
            InitializeComponent();
            LoadFilms();
        }

        private async void LoadFilms ()
        {
            var list = await movieService.GetMoviesAsync();
            allFilms = list;
            FilmsCollectionView.ItemsSource = allFilms;
        }



        //V IMPORTANT this code is for the search bar, it checks for capitalisation or lackthereof and makes it easier for user to search without crashes
        private void SearchBarFilms_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = e.NewTextValue?.ToLower() ?? "";

            var filtered = allFilms.Where(m =>
                (!string.IsNullOrEmpty(m.title) && m.title.ToLower().Contains(search)) ||
                (!string.IsNullOrEmpty(m.GenreString) && m.GenreString.ToLower().Contains(search))
            ).ToList();

            FilmsCollectionView.ItemsSource = filtered;
        }

        private void FilmsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0)
                return;

            var selectedFilm = e.CurrentSelection[0] as Film;//check this

            if (selectedFilm == null) 
                return;

            DisplayAlert(
        selectedFilm.title,
        $"Year: {selectedFilm.year}\nDirector: {selectedFilm.director}\nRating: {selectedFilm.rating}",
        "OK"
    );

            // allows the user to tap again
            FilmsCollectionView.SelectedItem = null;



        }


        //button which allows users to see films that have been favourited
        private async void ViewFavourites_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new FavouritesPage());
        }


        //code for when user clicks fav button
        private async void Favourite_Clicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            var film = button?.CommandParameter as Film;

            if (film == null)
                return;

            await FavouriteService.AddToFavouritesAsync(film);
            await DisplayAlert("Saved", $"{film.title} added to favourites", "OK");
        }


    }
}
