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
    /// Логика взаимодействия для BicyclesOrToysChoiceDialog.xaml
    /// </summary>
    public partial class BicyclesOrToysChoiceDialog : Window
    {
        private bool _canClose = false;

        public BicyclesOrToysChoiceDialog()
        {
            InitializeComponent();
        }

        private void BicyclesBtn_Click(object sender, RoutedEventArgs e)
        {
            Core.isToysMarket = false;
            _canClose = true;
            DialogResult = true;
        }

        private void ToysBtn_Click(object sender, RoutedEventArgs e)
        {
            Core.isToysMarket = true;
            _canClose = true;
            DialogResult = true;
        }

        protected override void OnClosing(System.ComponentModel.CancelEventArgs e)
        {
            if (!_canClose)
            {
                e.Cancel = true;
            }
            base.OnClosing(e);
        }
    }
}
