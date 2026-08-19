using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersTest.Models
{
    internal class ProductOrderInfo
    {
        public string ClientName { get; init; } = string.Empty;

        public string ContactPerson { get; init; } = string.Empty;

        public int Quantity { get; init; }

        public decimal Price { get; init; }

        public DateTime Date { get; init; }
    }
}
