using OddsAndAdds.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
    /// Логика взаимодействия для BuyProductDialog.xaml
    /// </summary>
    public partial class BuyProductDialog : Window
    {
        private Products _currentItem;
        private int _currentCountOfItem = 1;
        public BuyProductDialog(Products item)
        {
            _currentItem = item;
            InitializeComponent();
            Loaded += PageLoaded;
        }

        private void PlusBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCountOfItem == _currentItem.Count) return;

            _currentCountOfItem++;
            CountOfProduct.Text = _currentCountOfItem.ToString();
        }

        private void MinusBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_currentCountOfItem == 1) return;

            _currentCountOfItem--;
            CountOfProduct.Text = _currentCountOfItem.ToString();
        }

        private void BuyBtn_Click(object sender, RoutedEventArgs e)
        {
            if (PvzAddressesCombo.SelectedItem is null) 
            {
                MessageBox.Show(Application.Current.MainWindow, "Выберите ПВЗ.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            if (DeliveryDatePicker.SelectedDate is null) 
            {
                MessageBox.Show(Application.Current.MainWindow, "Выберите дату доставки.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int SelectedPvzID = 0;
            if (PvzAddressesCombo.SelectedValue is Addresses selectedAddress)
            {
                SelectedPvzID = selectedAddress.ID;
            }
            else
            {
                MessageBox.Show(Application.Current.MainWindow, "Не удалось определить выбранный ПВЗ.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var NewOrder = new Orders
            {
                ID = Core.ContextKIP.Orders.Max(x => x.ID) + 1,
                OrderDate = DateTime.Now,
                DeliveryDate = (DateTime)DeliveryDatePicker.SelectedDate,
                PvzAddressID = SelectedPvzID,
                ClientID = Core.CurrentUser.ID,
                AccessCode = Core.ContextKIP.Orders.Max(x => x.AccessCode) + 1,
                StatusID = 2
            };
            Core.ContextKIP.Orders.Add(NewOrder);

            var NewOrderDetails = new OrderDetails 
            {
                ID = Core.ContextKIP.OrderDetails.Max(x => x.ID) + 1,
                OrderID = NewOrder.ID,
                ProductID = _currentItem.ID,
                Count = _currentCountOfItem
            };
            Core.ContextKIP.OrderDetails.Add(NewOrderDetails);

            _currentItem.Count -= _currentCountOfItem;

            Core.ContextKIP.SaveChanges();

            this.DialogResult = true;
        }


        private void PageLoaded(object sender, RoutedEventArgs e) 
        {
            MainStackPanel.DataContext = _currentItem;

            var LstOfAddresses = Core.ContextKIP.Addresses
                .ToList()
                .Select(x => new
                {
                    AddressObject = x,
                    FullAddress = $"{x.Town}, {x.Streets.Name}, {x.HouseNumber}, {x.PostalCode}"
                })
                .ToList();

            PvzAddressesCombo.ItemsSource = LstOfAddresses;
            PvzAddressesCombo.SelectedIndex = 0;
        }
    }
}
