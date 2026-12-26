using System.Collections.ObjectModel;
using ArapAtasozleri.Models;
using ArapAtasozleri.Services;

namespace ArapAtasozleri.ViewModels;

public class ProverbsViewModel
{
    private readonly ProverbService _service = new();

    public ObservableCollection<ProverbDisplay> Proverbs { get; set; } = new();

    // mode: "all" = كل الأمثال، "favorites" = المفضلة فقط
    public async Task LoadAsync(string languageCode, string mode = "all")
    {
        Proverbs.Clear();

        try
        {
            var all = await _service.GetAllProverbsAsync();
            var favIds = _service.GetFavoriteIds();

            IEnumerable<Proverb> source = mode == "favorites"
                ? all.Where(p => favIds.Contains(p.Id))
                : all;

            foreach (var p in source)
            {
                string meaning = languageCode switch
                {
                    "tr" => p.Turkish,
                    "en" => p.English,
                    "fr" => p.French,
                    "ar" => p.ArabicText,
                    _ => p.Turkish
                };

                Proverbs.Add(new ProverbDisplay
                {
                    Id = p.Id,
                    ArabicText = p.ArabicText,
                    Meaning = meaning,
                    IsUserAdded = p.IsUserAdded,
                    IsFavorite = favIds.Contains(p.Id)
                });
            }
        }
        catch (Exception ex)
        {
            // رسالة الخطأ بالتركية
            await Application.Current?.MainPage?.DisplayAlert("Hata", $"Veriler yüklenemedi: {ex.Message}", "Tamam");
        }
    }
}

// فئة مساعدة للعرض
public class ProverbDisplay
{
    public string Id { get; set; } = string.Empty;
    public string ArabicText { get; set; } = string.Empty;
    public string Meaning { get; set; } = string.Empty;
    public bool IsUserAdded { get; set; } = false;

    // لعرض القلب الممتلئ أو الفارغ
    public bool IsFavorite { get; set; } = false;

    // خاصية نصية جاهزة للربط مع زر القلب
    public string FavoriteIcon => IsFavorite ? "❤️" : "🤍";

    // نص زر الحذف يظهر فقط للمضاف من المستخدم
    public bool ShowDelete => IsUserAdded;

    public string DeleteIcon => "🗑️";
}