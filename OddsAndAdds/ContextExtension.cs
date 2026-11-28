using System.Data.Entity;

namespace OddsAndAdds.Models
{
    public partial class HomeUP02_BicyclesDBEntities : DbContext
    {
        public HomeUP02_BicyclesDBEntities(string nameOrConnectionString) : base(nameOrConnectionString) { }
    }
}
