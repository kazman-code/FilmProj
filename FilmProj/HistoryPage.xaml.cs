namespace FilmProj;

public partial class HistoryPage : ContentPage
{
    public HistoryPage()
    {
        InitializeComponent();
    }

    //reloads the history when opened
    protected override async void OnAppearing()
    {
        base.OnAppearing();
        HistoryCollection.ItemsSource = await HistoryService.GetHistoryAsync();
    }
}