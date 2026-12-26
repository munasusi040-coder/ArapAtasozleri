namespace ArapAtasozleri.Models;

public class LanguageOption
{
    public string Code { get; set; } = string.Empty;      // مثل "tr", "en"
    public string DisplayName { get; set; } = string.Empty; // مثل "Türkçe"
    public bool IsDefault { get; set; } = false;
}