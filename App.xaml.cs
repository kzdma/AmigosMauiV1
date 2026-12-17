using AmigosMauiV1.Models;
using AmigosMauiV1.Views;

namespace AmigosMauiV1
{
    public partial class App : Application
    {
        public AppUser CurrentUser { get; set; }


        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            //return new Window(new AppShell());
            
            var navPage = new NavigationPage(new SignInPage());
            return new Window(navPage);

            //return new Window(new SignUpView());
        }
    }
}