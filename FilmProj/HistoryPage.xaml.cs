namespace FilmProj;

public partial class HistoryPage : ContentPage
{
    public HistoryPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        HistoryCollection.ItemsSource = await HistoryService.GetHistoryAsync();
    }
}