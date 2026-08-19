using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersTest.Models
{
    internal class ExcelData
    {
        public List<Product> Products { get; init; } = [];
        public List<Client> Clients { get; init; } = [];
        public List<Order> Orders { get; init; } = [];
    }
}
