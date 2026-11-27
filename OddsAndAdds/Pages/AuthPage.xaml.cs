using OddsAndAdds.Models;
using System;
using System.Collections.Generic;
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
            Users User = null;

            if (Core.isToysMarket) User = Core.HomeToysContext.Users.FirstOrDefault(x => x.Login.ToLower() == LoginTBox.Text.ToLower().Trim());
            else User = Core.HomeBicyclesContext.Users.FirstOrDefault(x => x.Login.ToLower() == LoginTBox.Text.ToLower().Trim());

            if (User == null || User.Password != PasswordBox.Password.Trim())
            {
                MessageBox.Show("Неверный логин или пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Core.CurrentUser = User;

            //NavigationService.Navigate();
        }

        private void RegBtn_Click(object sender, RoutedEventArgs e)
        {
            //NavigationService.Navigate();
        }
    }
}   
