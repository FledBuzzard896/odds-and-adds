using System;
using System.IO;

namespace OddsAndAdds.Models
{
    public partial class Products
    {
        public string FullImagePath
        {
            get
            {
                string stubPath = "pack://application:,,,/Images/ToysImages/picture.png";

                // 1. Если в БД пусто или null — возвращаем заглушку
                if (string.IsNullOrWhiteSpace(Image))
                {
                    return stubPath;
                }

                // 2. Собираем путь к папке с картинками
                string fullPath = null;
                if (Core.isToysMarket)
                {
                    fullPath = $"pack://application:,,,/Images/ToysImages/{Image.Trim()}";
                }
                else 
                {
                    fullPath = $"pack://application:,,,/Images/BicyclesImages/{Image.Trim()}";
                }

                return fullPath;
            }
        }
    }
}

