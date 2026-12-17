
using AmigosMauiV1.Helpers;
using AmigosMauiV1.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace AmigosMauiV1.ViewModels
{
    public partial class AppShellViewModel : ObservableObject
    {
        #region Properties
        public bool IsAdmin { get => (App.Current as App)?.CurrentUser?.IsAdmin ?? false; }

        [ObservableProperty] private string? _homeIcon;
        [ObservableProperty] private string? _adminIcon;
        [ObservableProperty] private string? _exitIcon;


        public ICommand LogoutCommand { get; }
        #endregion



        public AppShellViewModel()
        {
            _homeIcon = FontHelper.HOME_ICON;
            _adminIcon = FontHelper.ADMIN_ICON;
            _exitIcon = FontHelper.EXIT_ICON;

            LogoutCommand = new Command(Logout);
        }
        private async void Logout(object obj)
        {
            (App.Current as App)!.CurrentUser = null;
            OnPropertyChanged(nameof(IsAdmin));
            Application.Current.Windows[0].Page = new NavigationPage(new SignInPage());
        }
    }
}
