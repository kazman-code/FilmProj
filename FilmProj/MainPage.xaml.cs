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

        private async void FilmsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0)
                return;

            var selectedFilm = e.CurrentSelection[0] as Film;
            if (selectedFilm == null)
                return;

            var page = new FilmDetailsPage();
            page.BindingContext = selectedFilm;

            await Shell.Current.Navigation.PushAsync(page);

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
           
        }


        protected override async void OnAppearing()
        {
            base.OnAppearing();

            string username = UserService.GetUsername();

            if (string.IsNullOrWhiteSpace(username))
            {
                username = await DisplayPromptAsync(
                    "Welcome",
                    "Enter your name:",
                    "Save",
                    "Cancel"
                );

                if (!string.IsNullOrWhiteSpace(username))
                {
                    UserService.SaveUsername(username);
                }
            }
        }

        private void SortByYear_Clicked(object sender, EventArgs e)
        {
            var sorted = allFilms
                .OrderByDescending(f => f.year)
                .ToList();

            FilmsCollectionView.ItemsSource = sorted;
        }

        private void SortByRating_Clicked(object sender, EventArgs e)
        {
            var sorted = allFilms
                .OrderByDescending(f => f.rating)
                .ToList();

            FilmsCollectionView.ItemsSource = sorted;
        }




    }
}
