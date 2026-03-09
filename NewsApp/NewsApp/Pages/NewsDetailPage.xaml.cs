namespace NewsApp.Pages;
using NewsApp.Models;

public partial class NewsDetailPage : ContentPage
{
	public NewsDetailPage(Article item)
	{
		InitializeComponent();
        ImgArticle.Source = item.Image;
        LblTitle.Text = item.Title;
        LblContent.Text = item.Content;
    }
}