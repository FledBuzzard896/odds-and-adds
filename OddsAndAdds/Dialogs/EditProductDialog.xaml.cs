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
using System.Diagnostics;

namespace OddsAndAdds.Dialogs
{
    /// <summary>
    /// Логика взаимодействия для EditProductDialog.xaml
    /// </summary>
    public partial class EditProductDialog : Window
    {
        // Хранит ссылку на редактируемый товар. Если null — значит, создается новый.
        private Products _currentItem = null;

        public EditProductDialog()
        {
            InitializeComponent();
            Loaded += PageLoaded;
        }

        public EditProductDialog(Products product)
        {
            InitializeComponent();
            _currentItem = product;
            Loaded += PageLoaded;
        }

        private void PageLoaded(object sender, RoutedEventArgs e)
        {
            // Заполняем выпадающие списки справочными данными из БД
            DealerComboBox.ItemsSource = Core.Context.Dealers.ToList();
            ManufacturerComboBox.ItemsSource = Core.Context.Manufacturers.ToList();
            CategoryComboBox.ItemsSource = Core.Context.ProductCategories.ToList();

            if (_currentItem is null)
            {
                Debug.WriteLine("[ОТЛАДКА] Открытие диалога: Создание нового товара.");

                // Генерируем уникальный артикул для нового товара
                string newArticle = Core.Generate();
                while (Core.Context.Products.Any(x => x.Article == newArticle))
                {
                    newArticle = Core.Generate();
                }
                ArticleTBox.Text = newArticle;
                MainBtn.Content = "Создать";
            }
            else
            {
                Debug.WriteLine($"[ОТЛАДКА] Открытие диалога: Редактирование товара ID {_currentItem.ID}.");

                // Заполняем поля формы текущими данными товара
                ArticleTBox.Text = _currentItem.Article;
                NameTBox.Text = _currentItem.Name;
                PriceTBox.Text = _currentItem.Price.ToString();

                DealerComboBox.SelectedValue = _currentItem.DealerID;
                ManufacturerComboBox.SelectedValue = _currentItem.ManufacturerID;
                CategoryComboBox.SelectedValue = _currentItem.CategoryID;

                DiscountTBox.Text = _currentItem.Discount.ToString();
                CountTBox.Text = _currentItem.Count.ToString();
                DescriptionTBox.Text = _currentItem.Description;
                MainBtn.Content = "Редактировать";
            }
        }

        private void MainBtn_Click(object sender, RoutedEventArgs e)
        {
            // Валидация полей на заполненность и корректность ввода
            if (string.IsNullOrWhiteSpace(NameTBox.Text) ||
                DealerComboBox.SelectedValue == null ||
                ManufacturerComboBox.SelectedValue == null ||
                CategoryComboBox.SelectedValue == null)
            {
                Debug.WriteLine("[ПРЕДУПРЕЖДЕНИЕ] Валидация не пройдена: пустое название или не выбраны значения из списков.");
                MessageBox.Show(Application.Current.MainWindow, "Заполните название и выберите все значения из выпадающих списков.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка, что цена является числом и не отрицательна
            if (!decimal.TryParse(PriceTBox.Text, out decimal price) || price < 0)
            {
                Debug.WriteLine("[ПРЕДУПРЕЖДЕНИЕ] Валидация не пройдена: некорректный формат цены.");
                MessageBox.Show(Application.Current.MainWindow, "Введите корректную цену.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка скидки (должна быть целым числом в диапазоне от 0 до 100)
            if (!int.TryParse(DiscountTBox.Text, out int discount) || discount < 0 || discount > 100)
            {
                Debug.WriteLine("[ПРЕДУПРЕЖДЕНИЕ] Валидация не пройдена: скидка вне диапазона 0-100.");
                MessageBox.Show(Application.Current.MainWindow, "Скидка должна быть целым числом от 0 до 100.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Проверка количества товара
            if (!int.TryParse(CountTBox.Text, out int count) || count < 0)
            {
                Debug.WriteLine("[ПРЕДУПРЕЖДЕНИЕ] Валидация не пройдена: некорректное количество.");
                MessageBox.Show(Application.Current.MainWindow, "Введите корректное количество товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isNew = _currentItem == null;
            if (isNew)
            {
                // Создаем объект нового товара с базовыми значениями
                _currentItem = new Products
                {
                    Article = ArticleTBox.Text,
                    Image = null,
                    Unit = "шт"
                };
            }

            // Переносим данные из полей формы в объект модели
            _currentItem.Name = NameTBox.Text.Trim();
            _currentItem.Price = price;
            _currentItem.DealerID = (int)DealerComboBox.SelectedValue;
            _currentItem.ManufacturerID = (int)ManufacturerComboBox.SelectedValue;
            _currentItem.CategoryID = (int)CategoryComboBox.SelectedValue;
            _currentItem.Discount = discount;
            _currentItem.Count = count;
            _currentItem.Description = DescriptionTBox.Text.Trim();

            // Если товар новый — добавляем его в контекст, иначе Entity Framework сам отследит изменения
            if (isNew)
            {
                Debug.WriteLine($"[ОТЛАДКА] Добавление в БД нового товара: {_currentItem.Name}");
                Core.Context.Products.Add(_currentItem);
            }
            else
            {
                Debug.WriteLine($"[ОТЛАДКА] Обновление в БД товара ID {_currentItem.ID}");
            }

            // Сохраняем изменения в БД
            Core.Context.SaveChanges();
            Debug.WriteLine("[УСПЕХ] Изменения успешно сохранены в БД.");

            DialogResult = true;
        }
    }
}