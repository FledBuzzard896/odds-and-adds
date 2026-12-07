using OddsAndAdds.Dialogs;
using OddsAndAdds.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OddsAndAdds.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthPage.xaml
    /// </summary>
    public partial class AuthPage : Page
    {
        public AuthPage()
        {
            InitializeComponent();
        }

        private void EntryBtn_Click(object sender, RoutedEventArgs e)
        {
            Users User = Core.Context.Users.FirstOrDefault(x => x.Login == LoginTBox.Text.Trim());

            Debug.WriteLine($"[ОТЛАДКА] Попытка входа. Логин: {LoginTBox.Text}");
            if (User == null || User.Password != PasswordBox.Password.Trim())
            {
                Debug.WriteLine("[ОТЛАДКА] Ошибка авторизации: неверный логин или пароль.");
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Core.CurrentUser = User;
            Debug.WriteLine($"[ОТЛАДКА] Успешный вход. Роль: {User.RoleID}");
            NavigationService.Navigate(new MarketPage());
        }

        private void EntryGuestBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new MarketPage());
        }

        private void RegBtn_Click(object sender, RoutedEventArgs e)
        {
            RegistrationDialog dialog = new RegistrationDialog() 
            {
                Owner = Application.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            dialog.ShowDialog();

            if (dialog.DialogResult == true) 
            {
                NavigationService.Navigate(new MarketPage());
            }
        }
    }
}   
