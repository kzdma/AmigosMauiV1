using AmigosMauiV1.ViewModels;
using AmigosMauiV1.Views;

namespace AmigosMauiV1
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            BindingContext = new AppShellViewModel();
            Routing.RegisterRoute(nameof(AdminPage), typeof(AdminPage));
            Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        }
    }
}
