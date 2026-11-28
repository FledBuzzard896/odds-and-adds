using OddsAndAdds.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OddsAndAdds
{
    internal class Core
    {
        private static bool _isToysMarket = false;
        public static bool isToysMarket
        {
            get => _isToysMarket;
            set
            {
                if (_isToysMarket != value)
                {
                    _isToysMarket = value;
                    SwitchContext();
                }
            }
        }
        public static Users CurrentUser = null;

        public static HomeUP02_BicyclesDBEntities Context { get; private set; }
            = new HomeUP02_BicyclesDBEntities("name=HomeUP02_BicyclesDBEntities");

        private static void SwitchContext()
        {
            Context?.Dispose(); // Закрываем предыдущее подключение

            string connectionName = isToysMarket
                ? "name=HomeUP02_ToysDBEntities"
                : "name=HomeUP02_BicyclesDBEntities";

            Context = new HomeUP02_BicyclesDBEntities(connectionName);
        }
    }
}
