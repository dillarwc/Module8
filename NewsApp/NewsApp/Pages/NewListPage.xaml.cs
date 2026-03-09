using NewsApp.Models;
using NewsApp.Services;

namespace NewsApp.Pages;

public partial class NewListPage : ContentPage
{
	public List<Article> ArticleList;
    public NewListPage(string categoryName)
    {
        Title = categoryName;
        InitializeComponent();
        ArticleList = new List<Article>();
        GetNews(categoryName);
    


    }
	

	private async Task GetNews(string categoryName)
	{
		var apiSrvice = new ApiService();
		var newsResult = await apiSrvice.GetNews(categoryName);
		foreach (var item in newsResult.Articles)
		{ 
		ArticleList.Add(item);
		}
		CvNews.ItemsSource = ArticleList;
	}

    private async void CollectionView_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        var selectedItem = e.CurrentSelection.FirstOrDefault() as Article;
        if (selectedItem == null) return;

        await Navigation.PushAsync(new NewsDetailPage(selectedItem));
        ((CollectionView)sender).SelectedItem = null;
    }

}