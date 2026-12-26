using ArapAtasozleri.Services;
using ArapAtasozleri.ViewModels;

namespace ArapAtasozleri.Views;

public partial class FavoritesPage : ContentPage
{
    private readonly ProverbsViewModel _viewModel = new();
    private readonly ProverbService _service = new();

    private string _languageCode = "tr";

    public FavoritesPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        _languageCode = Preferences.Get("LanguageCode", "tr");
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        await _viewModel.LoadAsync(_languageCode, "favorites");
        FavoritesCollection.ItemsSource = _viewModel.Proverbs;
    }

    // إزالة مثل من المفضلة عند الضغط على القلب المكسور
    private async void OnRemoveFavoriteClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.BindingContext is not ProverbDisplay item)
            return;

        _service.ToggleFavorite(item.Id);
        await ReloadAsync();
    }

    // زر الرجوع إلى صفحة الأمثال
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}