namespace ArapAtasozleri.Views;

public partial class NamePage : ContentPage
{
    public NamePage()
    {
        InitializeComponent();
    }

    private async void OnContinueClicked(object sender, EventArgs e)
    {
        string name = NameEntry.Text?.Trim() ?? "";
        if (string.IsNullOrEmpty(name))
        {
            await DisplayAlert("Uyarı", "Lütfen adınızı girin.", "Tamam");
            return;
        }

        string selected = LanguagePicker.SelectedItem?.ToString() ?? "Türkçe";

        string code = selected switch
        {
            "Türkçe" => "tr",
            "English" => "en",
            "Français" => "fr",
            "العربية" => "ar",
            _ => "tr"
        };

        Preferences.Set("UserName", name);
        Preferences.Set("LanguageCode", code);
        Preferences.Set("LanguageName", selected);

        await Shell.Current.GoToAsync(nameof(ProverbsPage));
    }
}