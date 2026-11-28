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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace OddsAndAdds.Pages
{
    /// <summary>
    /// Логика взаимодействия для MarketPage.xaml
    /// </summary>
    public partial class MarketPage : Page
    {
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

        private void PageLoaded(object sender, RoutedEventArgs e) 
        {
            if (Core.CurrentUser is null)
            {
                FullNameTBlock.Text = "Гость";
            }
            else 
            {
                FullNameTBlock.Text = Core.CurrentUser.FullName;
            }
            
        }
    }
}
