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
        private List<Products> _allProducts = Core.Context.Products.ToList();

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


        private void DeleteProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListBox.SelectedItem is Products selectedProduct)
            {
                // Спрашиваем подтверждение
                var result = MessageBox.Show($"Удалить товар \"{selectedProduct.Name}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        Core.Context.Products.Remove(selectedProduct);
                        Core.Context.SaveChanges();

                        // Обновляем список на экране
                        _allProducts.Remove(selectedProduct);
                        UpdateProducts();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Ошибка при удалении: " + ex.Message, "Да-даа", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выбери товар в списке (кликни по нему один раз), чтобы удалить.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
        private void CreateProductBtn_Click(object sender, RoutedEventArgs e)
        {
            // Тут должен открываться диалог создания (например, new ProductEditWindow(null).ShowDialog();)
            // Пример простого добавления прямо из кода (без окна):

            try
            {
                var newProduct = new Products
                {
                    Name = "Новый товар",
                    Price = 1000,
                    Discount = 0,
                    Count = 10,
                    CategoryID = 1, // Укажи существующие ID из БД
                    ManufacturerID = 1,
                    DealerID = 1,
                    Description = "Описание",
                    Unit = "шт."
                };

                Core.Context.Products.Add(newProduct);
                Core.Context.SaveChanges();

                _allProducts.Add(newProduct);
                UpdateProducts();
                MessageBox.Show("Товар добавлен (тестовый)");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }
        private void EditProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListBox.SelectedItem is Products selectedProduct)
            {
                // Тут должен открываться диалог редактирования с передачей товара
                // new ProductEditWindow(selectedProduct).ShowDialog();

                // Пример изменения прямо в коде:
                selectedProduct.Price += 100; // Просто меняем цену для теста

                try
                {
                    Core.Context.SaveChanges(); // Сохраняем изменения в БД
                    UpdateProducts();
                    MessageBox.Show("Цена изменена на +100 (тестовое изменение)");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Выбери товар для редактирования.", "Внимание");
            }
        }

        private void PageLoaded(object sender, RoutedEventArgs e)
        {
            if (Core.CurrentUser is null)
            {
                FullNameTBlock.Text = "Гость";
                SortingAndFilters.Visibility = Visibility.Collapsed;
                AdminControls.Visibility = Visibility.Collapsed;    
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

                if (Core.CurrentUser.RoleID == 1)
                {
                    AdminControls.Visibility = Visibility.Visible;
                }
                else
                {
                    AdminControls.Visibility = Visibility.Collapsed;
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
            var dealers = Core.Context.Dealers.ToList();
            dealers.Insert(0, new Dealers { Name = "Все поставщики" });
            DealerFilterBox.ItemsSource = dealers;
            DealerFilterBox.SelectedIndex = 0;

            var manufacturers = Core.Context.Manufacturers.ToList();
            manufacturers.Insert(0, new Manufacturers { Name = "Все производители" });
            ManufacturerFilterBox.ItemsSource = manufacturers;
            ManufacturerFilterBox.SelectedIndex = 0;

            var categories = Core.Context.ProductCategories.ToList();
            categories.Insert(0, new ProductCategories { Name = "Все категории" });
            CategoryFilterBox.ItemsSource = categories;
            CategoryFilterBox.SelectedIndex = 0;

            // 3. Первичная отрисовка списка
            UpdateProducts();
        }
    }
}
