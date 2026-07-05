using NewsApp.Models;

namespace NewsApp;

public partial class NewsDetailPage : ContentPage
{
    public NewsDetailPage(Article article)
    {
        InitializeComponent();

        ArticleImage.Source = article.Image;
        TitleLabel.Text = article.Title;
        ContentLabel.Text = article.Content ?? article.Description;
    }
}