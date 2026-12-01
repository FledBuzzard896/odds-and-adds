using OddsAndAdds.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace OddsAndAdds
{
    internal class Core
    {
        private const string Alphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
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
                    SwitchContextKip();
                }
            }
        }
        public static Users CurrentUser = null;

        public static HomeUP02_BicyclesDBEntities Context { get; private set; }
            = new HomeUP02_BicyclesDBEntities("name=HomeUP02_BicyclesDBEntities");

        public static KipUP02_BicyclesDBEntities ContextKIP { get; private set; }
            = new KipUP02_BicyclesDBEntities("name=KipUP02_BicyclesDBEntities");

        private static void SwitchContext()
        {
            Context?.Dispose(); // Закрываем предыдущее подключение

            string connectionName = isToysMarket
                ? "name=HomeUP02_ToysDBEntities"
                : "name=HomeUP02_BicyclesDBEntities";

            Context = new HomeUP02_BicyclesDBEntities(connectionName);
        }

        private static void SwitchContextKip()
        {
            ContextKIP?.Dispose(); 

            string connectionName = isToysMarket
                ? "name=KipUP02_ToysDBEntities"
                : "name=KipUP02_BicyclesDBEntities";

            ContextKIP = new KipUP02_BicyclesDBEntities(connectionName);
        }

        public static string Generate(int length = 6)
        {
            var result = new char[length];
            var randomBytes = new byte[length];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }

            for (int i = 0; i < length; i++)
            {
                result[i] = Alphabet[randomBytes[i] % Alphabet.Length];
            }

            return new string(result);
        }
    }
}
