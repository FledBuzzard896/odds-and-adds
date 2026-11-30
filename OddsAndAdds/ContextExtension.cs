using System.Data.Entity;

namespace OddsAndAdds.Models
{
    public partial class HomeUP02_BicyclesDBEntities : DbContext
    {
        public HomeUP02_BicyclesDBEntities(string nameOrConnectionString) : base(nameOrConnectionString) { }
    }

    public partial class KipUP02_BicyclesDBEntities : DbContext 
    {
        public KipUP02_BicyclesDBEntities(string nameOrConnectionString) : base(nameOrConnectionString) { }
    }
}
