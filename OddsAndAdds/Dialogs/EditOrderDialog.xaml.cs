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
                _currentOrder.ID, Core.Context.Orders.Max(x => x.ID) + 1
            };
            OrderIdComboBox.ItemsSource = IDs;
            OrderIdComboBox.SelectedIndex = 0;

            StatusComboBox.ItemsSource = Core.Context.Statuses.ToList();
            StatusComboBox.SelectedIndex = 0;

            AddressTextBox.Text = $"{_currentOrder.Addresses.Town}, {_currentOrder.Addresses.Streets.Name}, {_currentOrder.Addresses.HouseNumber}, {_currentOrder.Addresses.PostalCode}";

            OrderDatePicker.SelectedDate = _currentOrder.OrderDate;

            DeliveryDatePicker.SelectedDate = _currentOrder.DeliveryDate;

        }

        private void ChangeOrCreateOrderBtn_Click(object sender, RoutedEventArgs e)
        {
            if (OrderIdComboBox.SelectedItem == null ||
                StatusComboBox.SelectedItem == null ||
                string.IsNullOrWhiteSpace(AddressTextBox.Text) ||
                OrderDatePicker.SelectedDate == null ||
                DeliveryDatePicker.SelectedDate == null)
            {
                MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DateTime orderDate = OrderDatePicker.SelectedDate.Value;
            DateTime deliveryDate = DeliveryDatePicker.SelectedDate.Value;

            if (deliveryDate < orderDate)
            {
                MessageBox.Show("Дата выдачи не может быть раньше даты заказа.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string[] addressParts = AddressTextBox.Text.Split(',');
            if (addressParts.Length != 4 || addressParts.Any(p => string.IsNullOrWhiteSpace(p)))
            {
                MessageBox.Show("Адрес должен быть в формате: Город, Улица, Дом, Индекс", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string town = addressParts[0].Trim();
            string streetName = addressParts[1].Trim();
            string houseNumber = addressParts[2].Trim();
            string postalCode = addressParts[3].Trim();

            try
            {
                var street = Core.Context.Streets.FirstOrDefault(s => s.Name.ToLower() == streetName.ToLower());
                if (street == null)
                {
                    street = new Streets { Name = streetName };
                    Core.Context.Streets.Add(street);
                }

                var address = Core.Context.Addresses.FirstOrDefault(a =>
                    a.Town.ToLower() == town.ToLower() &&
                    a.Streets.Name.ToLower() == streetName.ToLower() &&
                    a.HouseNumber.ToLower() == houseNumber.ToLower() &&
                    a.PostalCode == postalCode);

                if (address == null)
                {
                    address = new Addresses
                    {
                        Town = town,
                        Streets = street,
                        HouseNumber = houseNumber,
                        PostalCode = postalCode
                    };
                    Core.Context.Addresses.Add(address);
                    Core.Context.SaveChanges();
                }

                int selectedId = (int)OrderIdComboBox.SelectedItem;
                var selectedStatus = (Statuses)StatusComboBox.SelectedItem;

                if (selectedId == _currentOrder.ID)
                {
                    _currentOrder.StatusID = selectedStatus.ID;
                    _currentOrder.PvzAddressID = address.ID;
                    _currentOrder.OrderDate = orderDate;
                    _currentOrder.DeliveryDate = deliveryDate;
                }
                else
                {
                    int nextAccessCode = (Core.Context.Orders.Max(o => (int?)o.AccessCode) ?? 900) + 1;

                    var newOrder = new Orders
                    {
                        OrderDate = orderDate,
                        DeliveryDate = deliveryDate,
                        PvzAddressID = address.ID,
                        ClientID = _currentOrder.ClientID,
                        AccessCode = nextAccessCode,
                        StatusID = selectedStatus.ID
                    };

                    Core.Context.Orders.Add(newOrder);
                }

                Core.Context.SaveChanges();
                MessageBox.Show("Заказ успешно сохранён!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                PageLoaded(null, null);

                DialogResult = true; 
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.InnerException?.Message ?? ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
