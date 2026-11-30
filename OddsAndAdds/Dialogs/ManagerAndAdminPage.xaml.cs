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
    /// Логика взаимодействия для ManagerAndAdminPage.xaml
    /// </summary>
    public partial class ManagerAndAdminPage : Window
    {
        public ManagerAndAdminPage()
        {
            InitializeComponent();
            Loaded += PageLoaded;
        }

        private void EditOrder_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e) 
        {
            if (Core.CurrentUser.RoleID == 2) 
            {
                MessageBox.Show(Application.Current.MainWindow, "Ты не админ!", "Оплошность", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (OrdersGrid.SelectedItem != null)
            {
                dynamic selectedItem = OrdersGrid.SelectedItem;
                Orders selectedOrder = selectedItem.OrderObject;

                EditOrderDialog dialog = new EditOrderDialog(selectedOrder)
                {
                    Owner = Application.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                dialog.ShowDialog();
            }
        }

        private void PageLoaded(object sender, RoutedEventArgs e) 
        {
            OrdersGrid.ItemsSource = Core.ContextKIP.Orders
                .ToList()
                .Select(x => new
                {
                    OrderObject = x,
                    FullAddress = $"{x.Addresses.Town}, {x.Addresses.Streets.Name}, {x.Addresses.HouseNumber}, {x.Addresses.PostalCode}"
                })
                .ToList();

        }
    }
}
