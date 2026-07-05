namespace NewsApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void CategoryCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is string category)
        {
            await Navigation.PushAsync(new NewsListPage(category));
            ((CollectionView)sender).SelectedItem = null;
        }
    }
}