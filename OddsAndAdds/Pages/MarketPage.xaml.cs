using OddsAndAdds.Dialogs;
using OddsAndAdds.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace OddsAndAdds.Pages
{
    public partial class MarketPage : Page
    {
        private List<Products> _allProducts = Core.ContextKIP.Products.ToList();

        public MarketPage()
        {
            InitializeComponent();
            Loaded += PageLoaded;
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            Core.CurrentUser = null;
            NavigationService.GoBack();
        }

        private void SearchTBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void FilterOrSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateProducts();
        }

        private void UpdateProducts()
        {
            if (!IsLoaded || _allProducts == null) return;

            IEnumerable<Products> currentList = _allProducts;

            if (DealerFilterBox.SelectedIndex > 0 && DealerFilterBox.SelectedItem is Dealers selectedDealer)
            {
                currentList = currentList.Where(p => p.DealerID == selectedDealer.ID);
            }

            if (ManufacturerFilterBox.SelectedIndex > 0 && ManufacturerFilterBox.SelectedItem is Manufacturers selectedManuf)
            {
                currentList = currentList.Where(p => p.ManufacturerID == selectedManuf.ID);
            }

            if (CategoryFilterBox.SelectedIndex > 0 && CategoryFilterBox.SelectedItem is ProductCategories selectedCat)
            {
                currentList = currentList.Where(p => p.CategoryID == selectedCat.ID);
            }

            string searchText = SearchTBox.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                currentList = currentList.Where(x =>
                    x.Name != null && x.Name.ToLower().Contains(searchText.ToLower()));
            }

            if (NameSortBox.SelectedIndex == 1)
                currentList = currentList.OrderBy(p => p.Name);
            else if (NameSortBox.SelectedIndex == 2)
                currentList = currentList.OrderByDescending(p => p.Name);

            if (PriceSortBox.SelectedIndex == 1)
                currentList = currentList.OrderBy(p => p.Price);
            else if (PriceSortBox.SelectedIndex == 2)
                currentList = currentList.OrderByDescending(p => p.Price);

            ProductsListBox.ItemsSource = currentList.ToList();
        }

        private void ProductsListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ProductsListBox.SelectedItem is Products selectedProduct)
            {
                if (Core.CurrentUser is null) 
                {
                    MessageBox.Show(Application.Current.MainWindow, "Войдите в аккаунт, чтобы совершать покупки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                if (selectedProduct.Count == 0) 
                {
                    MessageBox.Show(Application.Current.MainWindow, "Извините, товар закончился на складе", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                BuyProductDialog dialog = new BuyProductDialog(selectedProduct) 
                {
                    Owner = Application.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                }; 
                dialog.ShowDialog();

                if (dialog.DialogResult == true) 
                {
                    MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                UpdateProducts();
            }
        }

        private void CheckOrders_Click(object sender, RoutedEventArgs e)
        {
            ManagerAndAdminPage dialog = new ManagerAndAdminPage()
            {
                Owner = Application.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            dialog.ShowDialog();
        }

        private void PageLoaded(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser is null)
            {
                FullNameTBlock.Text = "Гость";
                SortingAndFilters.Visibility = Visibility.Collapsed;
            }
            else 
            {
                FullNameTBlock.Text = $"{Core.CurrentUser.Roles.Name}: {Core.CurrentUser.FullName}";

                if (Core.CurrentUser.RoleID == 3)
                {
                    SortingAndFilters.Visibility = Visibility.Collapsed;
                }

                if (Core.CurrentUser.RoleID <= 2)
                {
                    CheckOrders.Visibility = Visibility.Visible;
                }
            }

            // 1. Заполнение сортировки
            NameSortBox.ItemsSource = new List<string>
            {
                "По названию (без сортировки)",
                "От А до Я",
                "От Я до А"
            };
            NameSortBox.SelectedIndex = 0;

            PriceSortBox.ItemsSource = new List<string>
            {
                "По цене (без сортировки)",
                "Сначала дешевле",
                "Сначала дороже"
            };
            PriceSortBox.SelectedIndex = 0;

            // 2. Заполнение фильтров
            var dealers = Core.ContextKIP.Dealers.ToList();
            dealers.Insert(0, new Dealers { Name = "Все поставщики" });
            DealerFilterBox.ItemsSource = dealers;
            DealerFilterBox.SelectedIndex = 0;

            var manufacturers = Core.ContextKIP.Manufacturers.ToList();
            manufacturers.Insert(0, new Manufacturers { Name = "Все производители" });
            ManufacturerFilterBox.ItemsSource = manufacturers;
            ManufacturerFilterBox.SelectedIndex = 0;

            var categories = Core.ContextKIP.ProductCategories.ToList();
            categories.Insert(0, new ProductCategories { Name = "Все категории" });
            CategoryFilterBox.ItemsSource = categories;
            CategoryFilterBox.SelectedIndex = 0;

            // 3. Первичная отрисовка списка
            UpdateProducts();
        }
    }
}
