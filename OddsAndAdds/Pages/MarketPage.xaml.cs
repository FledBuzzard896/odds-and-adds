using OddsAndAdds.Dialogs;
using OddsAndAdds.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using System.Diagnostics;

namespace OddsAndAdds.Pages
{
    public partial class MarketPage : Page
    {
        // Кэшируем список всех товаров, чтобы не делать запрос к БД при каждом изменении фильтра
        private List<Products> _allProducts = Core.Context.Products.ToList();

        public MarketPage()
        {
            InitializeComponent();
            Loaded += PageLoaded;
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            Debug.WriteLine($"[ОТЛАДКА] Пользователь {Core.CurrentUser?.Login} вышел из системы.");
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

            // Берем за основу полный список товаров
            IEnumerable<Products> currentList = _allProducts;

            // Применяем фильтрацию по выпадающим спискам (если выбран не первый пункт "Все...")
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

            // Поиск по названию (без учета регистра, с обрезкой пробелов)
            string searchText = SearchTBox.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                currentList = currentList.Where(x =>
                    x.Name != null && x.Name.ToLower().Contains(searchText.ToLower()));
            }

            // Сортировка по названию
            if (NameSortBox.SelectedIndex == 1)
                currentList = currentList.OrderBy(p => p.Name);
            else if (NameSortBox.SelectedIndex == 2)
                currentList = currentList.OrderByDescending(p => p.Name);

            // Сортировка по цене
            if (PriceSortBox.SelectedIndex == 1)
                currentList = currentList.OrderBy(p => p.Price);
            else if (PriceSortBox.SelectedIndex == 2)
                currentList = currentList.OrderByDescending(p => p.Price);

            // Привязываем отфильтрованный список к UI
            var resultList = currentList.ToList();
            ProductsListBox.ItemsSource = resultList;

            Debug.WriteLine($"[ОТЛАДКА] Обновление списка. Поиск: '{searchText}'. Найдено товаров: {resultList.Count}");
        }

        private void ProductsListBox_MouseDoubleClick(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (ProductsListBox.SelectedItem is Products selectedProduct)
            {
                Debug.WriteLine($"[ОТЛАДКА] Попытка оформления заказа. Товар: {selectedProduct.Name}, Остаток: {selectedProduct.Count}");

                // Проверка авторизации: гость не может оформлять заказы
                if (Core.CurrentUser is null)
                {
                    Debug.WriteLine("[ОШИБКА] Гость пытается оформить заказ.");
                    MessageBox.Show(Application.Current.MainWindow, "Войдите в аккаунт, чтобы совершать покупки", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                // Проверка наличия товара на складе
                if (selectedProduct.Count == 0)
                {
                    Debug.WriteLine("[ОШИБКА] Товара нет в наличии.");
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
                    Debug.WriteLine("[УСПЕХ] Заказ успешно оформлен.");
                    MessageBox.Show("Заказ успешно оформлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }

                // Обновляем список, так как количество товара на складе могло измениться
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
                Debug.WriteLine($"[ОТЛАДКА] Попытка удаления товара ID: {selectedProduct.ID}");

                // Проверка связей: нельзя удалить товар, если он фигурирует в заказах
                bool isUsedInOrders = Core.Context.OrderDetails.Any(od => od.ProductID == selectedProduct.ID);
                if (isUsedInOrders)
                {
                    Debug.WriteLine("[ПРЕДУПРЕЖДЕНИЕ] Удаление заблокировано: товар используется в заказах.");
                    MessageBox.Show(Application.Current.MainWindow,
                        $"Товар \"{selectedProduct.Name}\" нельзя удалить, так как он присутствует в оформленных заказах.",
                        "Удаление невозможно",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                var result = MessageBox.Show(Application.Current.MainWindow, $"Удалить товар \"{selectedProduct.Name}\"?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    // Удаляем из контекста БД и сохраняем изменения
                    Core.Context.Products.Remove(selectedProduct);
                    Core.Context.SaveChanges();

                    Debug.WriteLine($"[УСПЕХ] Товар ID: {selectedProduct.ID} успешно удален из БД.");

                    // Удаляем из локального кэша и обновляем интерфейс
                    _allProducts.Remove(selectedProduct);
                    UpdateProducts();
                }
            }
            else
            {
                MessageBox.Show(Application.Current.MainWindow, "Выбери товар в списке (кликни по нему один раз), чтобы удалить.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void CreateProductBtn_Click(object sender, RoutedEventArgs e)
        {
            EditProductDialog dialog = new EditProductDialog()
            {
                Owner = Application.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            dialog.ShowDialog();

            if (dialog.DialogResult == true)
            {
                Debug.WriteLine("[УСПЕХ] Добавлен новый товар.");
                MessageBox.Show(Application.Current.MainWindow, "Товар успешно добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                // Перезагружаем кэш товаров из БД, так как добавлен новый
                _allProducts = Core.Context.Products.ToList();
            }

            UpdateProducts();
        }

        private void EditProductBtn_Click(object sender, RoutedEventArgs e)
        {
            if (ProductsListBox.SelectedItem is Products selectedProduct)
            {
                EditProductDialog dialog = new EditProductDialog(selectedProduct)
                {
                    Owner = Application.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                dialog.ShowDialog();

                if (dialog.DialogResult == true)
                {
                    Debug.WriteLine($"[УСПЕХ] Товар ID: {selectedProduct.ID} успешно отредактирован.");
                    MessageBox.Show(Application.Current.MainWindow, "Товар успешно изменен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                    // Обновляем кэш, чтобы подтянуть измененные данные из БД
                    _allProducts = Core.Context.Products.ToList();
                }
            }

            UpdateProducts();
        }

        private void PageLoaded(object sender, RoutedEventArgs e)
        {
            // Настраиваем видимость элементов управления в зависимости от роли пользователя
            if (Core.CurrentUser is null)
            {
                Debug.WriteLine("[ОТЛАДКА] Загрузка страницы. Пользователь: Гость");
                FullNameTBlock.Text = "Гость";
                SortingAndFilters.Visibility = Visibility.Collapsed;
                AdminControls.Visibility = Visibility.Collapsed;
            }
            else
            {
                Debug.WriteLine($"[ОТЛАДКА] Загрузка страницы. Пользователь: {Core.CurrentUser.FullName}, Роль ID: {Core.CurrentUser.RoleID}");
                FullNameTBlock.Text = $"{Core.CurrentUser.Roles.Name}: {Core.CurrentUser.FullName}";

                // Роль 3 (Клиент) не видит фильтры и сортировку
                if (Core.CurrentUser.RoleID == 3)
                {
                    SortingAndFilters.Visibility = Visibility.Collapsed;
                }

                // Роли 1 и 2 (Админ и Менеджер) видят кнопку заказов
                if (Core.CurrentUser.RoleID <= 2)
                {
                    CheckOrders.Visibility = Visibility.Visible;
                }

                // Роль 1 (Админ) видит панель редактирования товаров
                if (Core.CurrentUser.RoleID == 1)
                {
                    AdminControls.Visibility = Visibility.Visible;
                }
                else
                {
                    AdminControls.Visibility = Visibility.Collapsed;
                }
            }

            // Инициализация выпадающих списков для сортировки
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

            // Заполнение фильтров данными из БД и добавление пункта "Все..." в начало списка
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

            UpdateProducts();
        }
    }
}