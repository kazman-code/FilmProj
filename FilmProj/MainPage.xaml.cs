namespace FilmProj
{
    public partial class MainPage : ContentPage
    {
        

        private MovieService movieService = new MovieService();


        public MainPage()
        {
            InitializeComponent();
            LoadFilms();
        }

        private async void LoadFilms ()
        {
            var list = await movieService.GetMoviesAysnc();

            // Just to confirm it's working, print count
            Console.WriteLine($"Loaded {list.Count} movies!");
        }

      
    }
}
