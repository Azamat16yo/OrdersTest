using OrdersTest.Models;

namespace OrdersTest.Services
{
    /// <summary>
    /// Предоставляет бизнес-операции для работы с товарами, клиентами и заказами.
    /// </summary>
    internal class ApplicationService
    {
        private readonly ExcelData _data;
        private readonly ExcelService _excelService;

        public ApplicationService(ExcelService excelService)
        {
            _data = excelService.Load();
            _excelService = excelService;
        }

        /// <summary>
        /// Возвращает информацию о клиентах, заказавших указанный товар.
        /// </summary>
        /// <param name="productName">Наименование товара.</param>
        /// <returns>
        /// Список клиентов и информация о соответствующих заказах.
        /// Если товар или его заказы не найдены, возвращается пустой список.
        /// </returns>
        public List<ProductOrderInfo> FindProductOrders(string productName)
        {
            var product = _data.Products.FirstOrDefault(product => string.Equals(product.Name, productName, StringComparison.OrdinalIgnoreCase));

            if (product is null)
            {
                return [];
            }

            var result =
                from order in _data.Orders
                join client in _data.Clients
                    on order.ClientId equals client.Id
                where order.ProductId == product.Id
                select new ProductOrderInfo
                {
                    ClientName = client.Name,
                    ContactPerson = client.ContactPerson,
                    Quantity = order.Quantity,
                    Price = product.Price,
                    Date = order.Date
                };

            return result.ToList();
        }

        /// <summary>
        /// Изменяет контактное лицо клиента и сохраняет изменение в Excel-файле.
        /// </summary>
        /// <param name="organizationName">Наименование организации клиента.</param>
        /// <param name="newContactPerson">Новое контактное лицо.</param>
        /// <returns>
        /// True, если клиент найден и контактное лицо успешно изменено;
        /// иначе False.
        /// </returns>
        public bool UpdateClientContact(string organizationName, string newContactPerson)
        {
            var client = _data.Clients.FirstOrDefault(client =>
                string.Equals(
                    client.Name,
                    organizationName,
                    StringComparison.OrdinalIgnoreCase));

            if (client is null)
            {
                return false;
            }

            var updated = _excelService.UpdateClientContact(client.Id, newContactPerson);

            if (!updated)
                return false;

            client.ContactPerson = newContactPerson;

            return true;
        }

        /// <summary>
        /// Определяет клиентов с наибольшим количеством заказов
        /// за указанные год и месяц.
        /// </summary>
        /// <param name="year">Год, за который выполняется поиск.</param>
        /// <param name="month">Месяц, за который выполняется поиск.</param>
        /// <returns>
        /// Список клиентов с максимальным количеством заказов за указанный период.
        /// Если за указанный период заказов нет, возвращается пустой список.
        /// </returns>
        public List<GoldenClientInfo> FindGoldenClients(int year, int month)
        {
            var clientOrderCounts = _data.Orders
                .Where(order =>
                    order.Date.Year == year &&
                    order.Date.Month == month)
                .GroupBy(order => order.ClientId)
                .Select(group => new
                {
                    ClientId = group.Key,
                    OrdersCount = group.Count()
                })
                .ToList();

            if (clientOrderCounts.Count == 0)
                return [];

            var maxOrdersCount = clientOrderCounts.Max(item => item.OrdersCount);

            var goldenClientIds = clientOrderCounts
                .Where(item => item.OrdersCount == maxOrdersCount)
                .Select(item => item.ClientId)
                .ToHashSet();

            return _data.Clients
                .Where(client => goldenClientIds.Contains(client.Id))
                .Select(client => new GoldenClientInfo
                {
                    ClientId = client.Id,
                    Name = client.Name,
                    ContactPerson = client.ContactPerson,
                    OrdersCount = maxOrdersCount
                })
                .ToList();
        }
    }
}
