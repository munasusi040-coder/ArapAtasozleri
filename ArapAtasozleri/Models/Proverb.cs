namespace ArapAtasozleri.Models;

public class Proverb
{
    public string Id { get; set; } = string.Empty;
    public string ArabicText { get; set; } = string.Empty;
    public string Turkish { get; set; } = string.Empty;
    public string English { get; set; } = string.Empty;
    public string French { get; set; } = string.Empty;

    // true إذا أضافه المستخدم (يُحفظ في AppDataDirectory وليس في Resources/Raw)
    public bool IsUserAdded { get; set; } = false;
}