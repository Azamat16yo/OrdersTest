using OrdersTest.Models;

namespace OrdersTest.Services
{
    /// <summary>
    /// Представляет консольное приложение для работы с данными заказов.
    /// </summary>
    internal class ConsoleApplication
    {
        /// <summary>
        /// Запускает приложение и отображает главное меню.
        /// </summary>
        public void Run()
        {
            var filePath = RequestFilePath();

            try
            {
                var applicationService =
                    new ApplicationService(new ExcelService(filePath));

                RunMenu(applicationService);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Файл не найден.");
            }
        }

        private static string RequestFilePath()
        {
            while (true)
            {
                Console.Write("Введите путь к Excel-файлу: ");

                var filePath = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(filePath))
                {
                    return filePath;
                }

                Console.WriteLine("Путь не может быть пустым.");
            }
        }

        private static void RunMenu(ApplicationService applicationService)
        {
            while (true)
            {
                ClearConsole();
                Console.WriteLine();
                Console.WriteLine("Выберите операцию:");
                Console.WriteLine("1. Найти клиентов по товару");
                Console.WriteLine("2. Изменить контактное лицо");
                Console.WriteLine("3. Найти золотого клиента");
                Console.WriteLine("0. Выход");
                Console.WriteLine();
                Console.Write("Команда: ");

                var command = Console.ReadLine();
                ClearConsole();

                switch (command)
                {
                    case "1":
                        FindProductOrders(applicationService);
                        WaitForContinue();
                        break;

                    case "2":
                        UpdateClientContact(applicationService);
                        WaitForContinue();
                        break;

                    case "3":
                        FindGoldenClients(applicationService);
                        WaitForContinue();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Неизвестная команда.");
                        WaitForContinue();
                        break;
                }
            }
        }

        private static void FindProductOrders(ApplicationService applicationService)
        {
            var productName = RequestProductName();

            var result = applicationService.FindProductOrders(productName);

            PrintProductOrders(result);
        }

        private static string RequestProductName()
        {
            while (true)
            {
                Console.Write("Введите название товара: ");

                var productName = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(productName))
                {
                    return productName;
                }

                Console.WriteLine(
                    "Название товара не может быть пустым.");
            }
        }

        private static void PrintProductOrders(List<ProductOrderInfo> orders)
        {
            if (orders.Count == 0)
            {
                Console.WriteLine("Заказов по указанному товару не найдено.");

                return;
            }

            foreach (var item in orders)
            {
                Console.WriteLine();
                Console.WriteLine($"Организация: {item.ClientName}");
                Console.WriteLine($"Контактное лицо: {item.ContactPerson}");
                Console.WriteLine($"Количество: {item.Quantity}");
                Console.WriteLine($"Цена: {item.Price:N2} ₽");
                Console.WriteLine($"Дата заказа: {item.Date:dd.MM.yyyy}");
            }
        }

        private static void UpdateClientContact(ApplicationService applicationService)
        {
            var organizationName = RequestOrganizationName();
            var newContactPerson = RequestContactPerson();
            var updated = applicationService.UpdateClientContact(organizationName,newContactPerson);

            PrintUpdateResult(updated);
        }

        private static string RequestOrganizationName()
        {
            while (true)
            {
                Console.Write("Введите название организации: ");

                var organizationName = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(organizationName))
                    return organizationName;

                Console.WriteLine("Название организации не может быть пустым.");
            }
        }

        private static string RequestContactPerson()
        {
            while (true)
            {
                Console.Write("Введите новое контактное лицо: ");

                var contactPerson = Console.ReadLine()?.Trim();

                if (!string.IsNullOrWhiteSpace(contactPerson))
                    return contactPerson;

                Console.WriteLine("Контактное лицо не может быть пустым.");
            }
        }

        private static void PrintUpdateResult(bool updated)
        {
            if (updated)
                Console.WriteLine("Контактное лицо успешно изменено.");
            else
                Console.WriteLine("Организация с указанным названием не найдена.");
        }

        private static void FindGoldenClients(ApplicationService applicationService)
        {
            var year = RequestYear();
            var month = RequestMonth();
            var result = applicationService.FindGoldenClients(year, month);

            PrintGoldenClients(result);
        }

        private static int RequestYear()
        {
            while (true)
            {
                Console.Write("Введите год: ");
                var input = Console.ReadLine();

                if (int.TryParse(input, out var year) && year >= 1)
                    return year;

                Console.WriteLine("Введите корректный год.");
            }
        }

        private static int RequestMonth()
        {
            while (true)
            {
                Console.Write("Введите месяц: ");
                var input = Console.ReadLine();

                if (int.TryParse(input, out var month) && month is >= 1 and <= 12)
                    return month;

                Console.WriteLine("Месяц должен быть от 1 до 12.");
            }
        }

        private static void PrintGoldenClients(List<GoldenClientInfo> clients)
        {
            if (clients.Count == 0)
            {
                Console.WriteLine("За указанный период заказов не найдено.");

                return;
            }

            Console.WriteLine();
            Console.WriteLine(clients.Count > 1 ? "Золотые клиенты:" : "Золотой клиент:");

            foreach (var client in clients)
            {
                Console.WriteLine($"Организация: {client.Name}");
                Console.WriteLine($"Контактное лицо: {client.ContactPerson}");
                Console.WriteLine($"Количество заказов: {client.OrdersCount}");
                Console.WriteLine();
            }
        }
        private static void ClearConsole()
        {
            Console.Clear();
        }

        private static void WaitForContinue()
        {
            Console.WriteLine();
            Console.WriteLine("Нажмите Enter, чтобы продолжить...");
            Console.ReadLine();
        }
    }
}
