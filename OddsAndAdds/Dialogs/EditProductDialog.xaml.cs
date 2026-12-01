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
    /// Логика взаимодействия для EditProductDialog.xaml
    /// </summary>
    public partial class EditProductDialog : Window
    {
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
            DealerComboBox.ItemsSource = Core.Context.Dealers.ToList();
            ManufacturerComboBox.ItemsSource = Core.Context.Manufacturers.ToList();
            CategoryComboBox.ItemsSource = Core.Context.ProductCategories.ToList();

            if (_currentItem is null)
            {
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
            if (string.IsNullOrWhiteSpace(NameTBox.Text) ||
                DealerComboBox.SelectedValue == null ||
                ManufacturerComboBox.SelectedValue == null ||
                CategoryComboBox.SelectedValue == null)
            {
                MessageBox.Show(Application.Current.MainWindow, "Заполните название и выберите все значения из выпадающих списков.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(PriceTBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show(Application.Current.MainWindow, "Введите корректную цену.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(DiscountTBox.Text, out int discount) || discount < 0 || discount > 100)
            {
                MessageBox.Show(Application.Current.MainWindow, "Скидка должна быть целым числом от 0 до 100.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(CountTBox.Text, out int count) || count < 0)
            {
                MessageBox.Show(Application.Current.MainWindow, "Введите корректное количество товара.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            bool isNew = _currentItem == null;
            if (isNew)
            {
                _currentItem = new Products
                {
                    Article = ArticleTBox.Text,
                    Image = null,
                    Unit = "шт"
                };
            }

            _currentItem.Name = NameTBox.Text.Trim();
            _currentItem.Price = price;
            _currentItem.DealerID = (int)DealerComboBox.SelectedValue;
            _currentItem.ManufacturerID = (int)ManufacturerComboBox.SelectedValue;
            _currentItem.CategoryID = (int)CategoryComboBox.SelectedValue;
            _currentItem.Discount = discount;
            _currentItem.Count = count;
            _currentItem.Description = DescriptionTBox.Text.Trim();

            if (isNew)
            {
                Core.Context.Products.Add(_currentItem);
            }

            Core.Context.SaveChanges();
            DialogResult = true;
        }
    }
}
