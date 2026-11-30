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
using System.Windows.Shapes;

namespace OddsAndAdds.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для RegistrationDialog.xaml
    /// </summary>
    public partial class RegistrationDialog : Window
    {
        public RegistrationDialog()
        {
            InitializeComponent();
        }

        private void RegBtn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(LoginTBox.Text) ||
                string.IsNullOrWhiteSpace(FirstPasswordBox.Password) ||
                string.IsNullOrWhiteSpace(SecondPasswordBox.Password) ||
                string.IsNullOrWhiteSpace(FullNameTBox.Text)) 
            {
                MessageBox.Show(Application.Current.MainWindow, "Заполоните все поля", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (!(Core.ContextKIP.Users.FirstOrDefault(x => x.Login == LoginTBox.Text.Trim()) is null)) 
            {
                MessageBox.Show(Application.Current.MainWindow, "Пользователь с таким Login уже существует", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (FirstPasswordBox.Password.Trim() != SecondPasswordBox.Password.Trim()) 
            {
                MessageBox.Show(Application.Current.MainWindow, "Пароли не совпадают", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            Users NewUser = new Users 
            {
                ID = Core.ContextKIP.Users.Select(x => x.ID).Max(),
                RoleID = 3,
                FullName = FullNameTBox.Text.Trim(),
                Login = LoginTBox.Text.Trim(),
                Password = FirstPasswordBox.Password.Trim(),
            };

            Core.ContextKIP.Users.Add(NewUser);
            Core.ContextKIP.SaveChanges();

            Core.CurrentUser = NewUser;

            this.DialogResult = true;
        }
    }
}
