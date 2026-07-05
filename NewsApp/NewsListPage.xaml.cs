using System.Text.Json;
using NewsApp.Models;

namespace NewsApp;

public partial class NewsListPage : ContentPage
{
    private string categoryName;
    private const string ApiKey = "899d58413e8920c1afed24784ce3382c";

    public NewsListPage(string category)
    {
        InitializeComponent();

        categoryName = category;
        Title = categoryName;

        LoadNews();
    }

    private async void LoadNews()
    {
        try
        {
            string url = $"https://gnews.io/api/v4/top-headlines?category={categoryName}&lang=en&country=us&max=10&apikey={ApiKey}";
            await DisplayAlert("URL", url, "OK");
            HttpClient client = new HttpClient();
            string json = await client.GetStringAsync(url);

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            NewsResponse response = JsonSerializer.Deserialize<NewsResponse>(json, options);

            NewsCollectionView.ItemsSource = response.Articles;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
    

    private async void NewsCollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Article selectedArticle)
        {
            await Navigation.PushAsync(new NewsDetailPage(selectedArticle));

            ((CollectionView)sender).SelectedItem = null;
        }
    }
}