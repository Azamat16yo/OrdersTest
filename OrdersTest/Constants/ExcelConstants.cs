using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersTest.Constants
{
    internal static class ExcelConstants
    {
        public static class Sheets
        {
            public const string Products = "Товары";
            public const string Clients = "Клиенты";
            public const string Orders = "Заявки";
        }

        public const int HeaderRowsCount = 1;

        public static class Columns
        {
            public static class Products
            {
                public const int Id = 1;
                public const int Name = 2;
                public const int Unit = 3;
                public const int Price = 4;
            }

            public static class Clients
            {
                public const int Id = 1;
                public const int Name = 2;
                public const int Address = 3;
                public const int ContactPerson = 4;
            }

            public static class Orders
            {
                public const int Id = 1;
                public const int ProductId = 2;
                public const int ClientId = 3;
                public const int OrderNumber = 4;
                public const int Quantity = 5;
                public const int Date = 6;
            }
        }
    }
}
