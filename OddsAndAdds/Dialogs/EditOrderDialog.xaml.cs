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
    /// Логика взаимодействия для EditOrderDialog.xaml
    /// </summary>
    public partial class EditOrderDialog : Window
    {
        private Orders _currentOrder;
        public EditOrderDialog(Orders order)
        {
            InitializeComponent();
            _currentOrder = order;
            Loaded += PageLoaded;
        }


        private void PageLoaded(object sender, RoutedEventArgs e) 
        {
            List<int> IDs = new List<int>() 
            {
                _currentOrder.ID, Core.ContextKIP.Orders.Max(x => x.ID) + 1
            };
            OrderIdComboBox.ItemsSource = IDs;
            OrderIdComboBox.SelectedIndex = 0;

            StatusComboBox.ItemsSource = Core.ContextKIP.Statuses;
            StatusComboBox.SelectedIndex = 0;

            AddressTextBox.Text = $"{_currentOrder.Addresses.Town}, {_currentOrder.Addresses.Streets.Name}, {_currentOrder.Addresses.HouseNumber}, {_currentOrder.Addresses.PostalCode}";

            OrderDatePicker.SelectedDate = _currentOrder.OrderDate;

            DeliveryDatePicker.SelectedDate = _currentOrder.DeliveryDate;

        }

        private void ChangeOrCreateOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            //if ()
        }
    }
}
