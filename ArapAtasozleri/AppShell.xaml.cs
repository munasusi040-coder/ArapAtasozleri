namespace ArapAtasozleri
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(Views.NamePage), typeof(Views.NamePage));
            Routing.RegisterRoute(nameof(Views.ProverbsPage), typeof(Views.ProverbsPage));
            Routing.RegisterRoute(nameof(Views.AddProverbPage), typeof(Views.AddProverbPage));
            Routing.RegisterRoute(nameof(Views.FavoritesPage), typeof(Views.FavoritesPage));

        }
    }
}
