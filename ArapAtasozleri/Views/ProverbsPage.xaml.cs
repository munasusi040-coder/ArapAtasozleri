using ArapAtasozleri.Services;
using ArapAtasozleri.ViewModels;

namespace ArapAtasozleri.Views;

public partial class ProverbsPage : ContentPage
{
    private readonly ProverbsViewModel _viewModel = new();
    private readonly ProverbService _service = new();

    private string _languageCode = "tr";
    private string _languageName = "Türkçe";

    public ProverbsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        string userName = Preferences.Get("UserName", "Misafir");
        _languageCode = Preferences.Get("LanguageCode", "tr");
        _languageName = Preferences.Get("LanguageName", "Türkçe");

        // نصوص الترحيب بالتركية
        GreetingLabel.Text = $"Merhaba {userName}, hoş geldin!";
        LanguageInfoLabel.Text = $"Seçtiğin dil: {_languageName}";

        await ReloadListAsync("all");
    }

    private async Task ReloadListAsync(string mode)
    {
        await _viewModel.LoadAsync(_languageCode, mode);
        ProverbsCollection.ItemsSource = _viewModel.Proverbs;
    }

    // زر الرجوع: يعود إلى صفحة الاسم
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }

    // زر الخروج: إغلاق التطبيق
    private void OnExitClicked(object sender, EventArgs e)
    {
        Application.Current?.Quit();
    }

    // زر إضافة مثل
    private async void OnAddProverbClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(AddProverbPage));
    }

    // زر المفضلة
    private async void OnFavoritesClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(FavoritesPage));
    }

    // القلب على البطاقة
    private async void OnFavoriteToggled(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.BindingContext is not ProverbDisplay item)
            return;

        _service.ToggleFavorite(item.Id);

        // تحديث القائمة الحالية
        await ReloadListAsync("all");
    }

    // حذف مثل مضاف من المستخدم
    private async void OnDeleteProverbClicked(object sender, EventArgs e)
    {
        if (sender is not Button btn || btn.BindingContext is not ProverbDisplay item)
            return;

        // رسالة تأكيد الحذف بالتركية
        bool confirm = await DisplayAlert(
            "Silme Onayı",
            "Bu atasözünü silmek istiyor musunuz?",
            "Evet", "Hayır");

        if (!confirm)
            return;

        await _service.DeleteUserProverbAsync(item.Id);
        await ReloadListAsync("all");
    }
}