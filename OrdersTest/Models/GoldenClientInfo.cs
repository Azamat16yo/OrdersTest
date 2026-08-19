using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersTest.Models
{
    internal class GoldenClientInfo
    {
        public int ClientId { get; init; }

        public string Name { get; init; } = string.Empty;

        public string ContactPerson { get; init; } = string.Empty;

        public int OrdersCount { get; init; }
    }
}
