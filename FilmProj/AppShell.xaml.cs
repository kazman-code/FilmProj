namespace FilmProj
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            //for opening pages
            Routing.RegisterRoute(nameof(FilmDetailsPage), typeof(FilmDetailsPage));
            Routing.RegisterRoute(nameof(FavouritesPage), typeof(FavouritesPage));
            Routing.RegisterRoute(nameof(HistoryPage), typeof(HistoryPage));
        }
    }
}
