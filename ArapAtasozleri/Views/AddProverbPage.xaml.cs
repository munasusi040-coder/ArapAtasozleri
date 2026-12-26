using ArapAtasozleri.Models;
using ArapAtasozleri.Services;

namespace ArapAtasozleri.Views;

public partial class AddProverbPage : ContentPage
{
    private readonly ProverbService _service = new();

    public AddProverbPage()
    {
        InitializeComponent();
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        string arabic = ArabicEditor.Text?.Trim() ?? "";
        string turkish = TurkishEditor.Text?.Trim() ?? "";
        string english = EnglishEditor.Text?.Trim() ?? "";
        string french = FrenchEditor.Text?.Trim() ?? "";

        // التحقق من الحقول المطلوبة برسائل تركية
        if (string.IsNullOrEmpty(arabic))
        {
            await DisplayAlert("Uyarı", "Lütfen Arapça metni girin.", "Tamam");
            return;
        }

        if (string.IsNullOrEmpty(turkish))
        {
            await DisplayAlert("Uyarı", "Lütfen en azından Türkçe açıklamayı girin.", "Tamam");
            return;
        }

        var proverb = new Proverb
        {
            ArabicText = arabic,
            Turkish = turkish,
            English = english,
            French = french,
            IsUserAdded = true
        };

        await _service.AddProverbAsync(proverb);

        // رسالة النجاح بالتركية
        await DisplayAlert("Başarılı", "Atasözü başarıyla kaydedildi.", "Tamam");

        // العودة إلى صفحة الأمثال (سيتم تحديث القائمة تلقائياً في OnAppearing)
        await Shell.Current.GoToAsync("..");
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}