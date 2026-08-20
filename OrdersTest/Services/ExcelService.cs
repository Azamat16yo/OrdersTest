using ClosedXML.Excel;
using OrdersTest.Constants;
using OrdersTest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OrdersTest.Services
{
    /// <summary>
    /// Предоставляет операции по чтению и изменению данных Excel-документа.
    /// </summary>
    internal class ExcelService
    {
        private readonly string _filePath;

        public ExcelService(string filePath)
        {
            _filePath = filePath;
        }

        /// <summary>
        /// Загружает товары, клиентов и заказы из Excel-документа.
        /// </summary>
        /// <returns>
        /// Данные Excel-документа, представленные в виде моделей приложения.
        /// </returns>
        public ExcelData Load()
        {
            using var workbook = new XLWorkbook(_filePath);

            var products = LoadProducts(workbook);
            var clients = LoadClients(workbook);
            var orders = LoadOrders(workbook);

            return new ExcelData
            {
                Products = products,
                Clients = clients,
                Orders = orders
            };
        }

        private List<Product> LoadProducts(XLWorkbook workbook)
        {
            var worksheet = workbook.Worksheet(ExcelConstants.Sheets.Products);

            return worksheet.RowsUsed()
                .Skip(ExcelConstants.HeaderRowsCount)
                .Select(ReadProduct)
                .ToList();
        }
        private Product ReadProduct(IXLRow row)
        {
            return new Product
            {
                Id = row.Cell(ExcelConstants.Columns.Products.Id).GetValue<int>(),
                Name = row.Cell(ExcelConstants.Columns.Products.Name).GetString().Trim(),
                Unit = row.Cell(ExcelConstants.Columns.Products.Unit).GetString().Trim(),
                Price = row.Cell(ExcelConstants.Columns.Products.Price).GetValue<decimal>()
            };
        }

        private List<Client> LoadClients(XLWorkbook workbook)
        {
            var worksheet = workbook.Worksheet(ExcelConstants.Sheets.Clients);

            return worksheet.RowsUsed()
                .Skip(ExcelConstants.HeaderRowsCount)
                .Select(ReadClient)
                .ToList();
        }

        private Client ReadClient(IXLRow row)
        {
            return new Client
            {
                Id = row.Cell(ExcelConstants.Columns.Clients.Id).GetValue<int>(),
                Name = row.Cell(ExcelConstants.Columns.Clients.Name).GetString().Trim(),
                Address = row.Cell(ExcelConstants.Columns.Clients.Address).GetString().Trim(),
                ContactPerson = row.Cell(ExcelConstants.Columns.Clients.ContactPerson).GetString().Trim()
            };
        }

        private List<Order> LoadOrders(XLWorkbook workbook)
        {
            var worksheet = workbook.Worksheet(ExcelConstants.Sheets.Orders);

            return worksheet.RowsUsed()
                .Skip(ExcelConstants.HeaderRowsCount)
                .Select(ReadOrder)
                .ToList();
        }

        private Order ReadOrder(IXLRow row)
        {
            return new Order
            {
                Id = row.Cell(ExcelConstants.Columns.Orders.Id).GetValue<int>(),
                ProductId = row.Cell(ExcelConstants.Columns.Orders.ProductId).GetValue<int>(),
                ClientId = row.Cell(ExcelConstants.Columns.Orders.ClientId).GetValue<int>(),
                OrderNumber = row.Cell(ExcelConstants.Columns.Orders.OrderNumber).GetValue<int>(),
                Quantity = row.Cell(ExcelConstants.Columns.Orders.Quantity).GetValue<int>(),
                Date = row.Cell(ExcelConstants.Columns.Orders.Date).GetValue<DateTime>()
            };
        }

        /// <summary>
        /// Изменяет контактное лицо клиента непосредственно в Excel-документе.
        /// </summary>
        /// <param name="clientId">Идентификатор клиента.</param>
        /// <param name="newContactPerson">Новое контактное лицо.</param>
        /// <returns>
        /// True, если клиент найден и данные успешно изменены;
        /// иначе False.
        /// </returns>
        public bool UpdateClientContact(int clientId, string newContactPerson)
        {
            using var workbook = new XLWorkbook(_filePath);

            var worksheet = workbook.Worksheet(ExcelConstants.Sheets.Clients);

            foreach (var row in worksheet.RowsUsed().Skip(ExcelConstants.HeaderRowsCount))
            {
                var currentClientId = row.Cell(ExcelConstants.Columns.Clients.Id).GetValue<int>();

                if (currentClientId != clientId)
                {
                    continue;
                }

                row.Cell(ExcelConstants.Columns.Clients.ContactPerson).Value = newContactPerson;
                workbook.Save();

                return true;
            }

            return false;
        }
    }
}
