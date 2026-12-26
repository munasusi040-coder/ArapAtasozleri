using System.Text.Json;
using ArapAtasozleri.Models;

namespace ArapAtasozleri.Services;

public class ProverbService
{
    private const string UserProverbsFileName = "user_proverbs.json";
    private const string FavoritesKey = "FavoriteProverbIds";

    private static readonly JsonSerializerOptions JsonOpts = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    // مسار ملف الأمثال المضافة من المستخدم داخل مجلد بيانات التطبيق
    private static string UserProverbsPath =>
        Path.Combine(FileSystem.AppDataDirectory, UserProverbsFileName);

    // ---------- تحميل الأمثال (الأصلية + المضافة) ----------
    public async Task<List<Proverb>> GetAllProverbsAsync()
    {
        var result = new List<Proverb>();

        // 1) الأمثال الأصلية من Resources/Raw/proverbs.json
        try
        {
            using var stream = await FileSystem.OpenAppPackageFileAsync("proverbs.json");
            using var reader = new StreamReader(stream);
            string json = await reader.ReadToEndAsync();
            var builtIn = JsonSerializer.Deserialize<List<Proverb>>(json, JsonOpts) ?? new();
            foreach (var p in builtIn)
            {
                p.IsUserAdded = false;
                result.Add(p);
            }
        }
        catch
        {
            // إذا فشل تحميل الأصلية، نكمل بالمضافة فقط
        }

        // 2) الأمثال المضافة من المستخدم
        var userList = await LoadUserProverbsAsync();
        result.AddRange(userList);

        return result;
    }

    // ---------- تحميل أمثال المستخدم فقط ----------
    public async Task<List<Proverb>> LoadUserProverbsAsync()
    {
        try
        {
            if (!File.Exists(UserProverbsPath))
                return new List<Proverb>();

            string json = await File.ReadAllTextAsync(UserProverbsPath);
            var list = JsonSerializer.Deserialize<List<Proverb>>(json, JsonOpts) ?? new();
            foreach (var p in list)
                p.IsUserAdded = true;
            return list;
        }
        catch
        {
            return new List<Proverb>();
        }
    }

    // ---------- إضافة مثل جديد ----------
    public async Task AddProverbAsync(Proverb proverb)
    {
        var list = await LoadUserProverbsAsync();

        // توليد ID فريد محلياً (بدون قاعدة بيانات)
        proverb.Id = Guid.NewGuid().ToString("N");
        proverb.IsUserAdded = true;

        list.Add(proverb);

        string json = JsonSerializer.Serialize(list, JsonOpts);
        await File.WriteAllTextAsync(UserProverbsPath, json);
    }

    // ---------- حذف مثل مضاف من المستخدم ----------
    public async Task DeleteUserProverbAsync(string id)
    {
        var list = await LoadUserProverbsAsync();
        list.RemoveAll(p => p.Id == id);
        string json = JsonSerializer.Serialize(list, JsonOpts);
        await File.WriteAllTextAsync(UserProverbsPath, json);
    }

    // ---------- المفضلة (محفوظة في Preferences كنص JSON) ----------
    public HashSet<string> GetFavoriteIds()
    {
        string? raw = Preferences.Get(FavoritesKey, null);
        if (string.IsNullOrWhiteSpace(raw))
            return new HashSet<string>();

        try
        {
            var ids = JsonSerializer.Deserialize<List<string>>(raw);
            return ids is null ? new HashSet<string>() : new HashSet<string>(ids);
        }
        catch
        {
            return new HashSet<string>();
        }
    }

    public bool IsFavorite(string id) => GetFavoriteIds().Contains(id);

    public void ToggleFavorite(string id)
    {
        var ids = GetFavoriteIds();
        if (ids.Contains(id))
            ids.Remove(id);
        else
            ids.Add(id);

        Preferences.Set(FavoritesKey, JsonSerializer.Serialize(ids.ToList()));
    }
}