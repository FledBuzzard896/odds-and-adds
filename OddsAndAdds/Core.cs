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
        public static bool isToysMarket = false;
        public static Users CurrentUser = null;

        public static HomeUP02_BicyclesDBEntities HomeBicyclesContext = new HomeUP02_BicyclesDBEntities();
        public static HomeUP02_ToysDBEntities HomeToysContext = new HomeUP02_ToysDBEntities();
    }
}
