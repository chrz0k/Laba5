using System.Text;

namespace Laba5;

internal class Program
{
    private const string DefaultFilePath = "LR5-var9.xls";

    public static void Pause()
    {
        Console.WriteLine("============================");
        Console.Write("Нажмите любую кнопку для продолжения...");
        Console.ReadKey();
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;

        Validator validator = new Validator();
        HotelDatabaseHelper db = new HotelDatabaseHelper();

        int choice = 1;
        while (choice != 0)
        {
            Console.Clear();
            Console.WriteLine("=== Лабораторная работа №5 (Гостиница) ===");
            Console.WriteLine(" 0) Выход из программы");
            Console.WriteLine(" 1) Загрузить базу данных из Excel");
            Console.WriteLine(" 2) Просмотреть таблицы базы данных");
            Console.WriteLine(" 3) Удалить запись по ключу");
            Console.WriteLine(" 4) Добавить новую запись");
            Console.WriteLine(" 5) Выполнить LINQ-запросы");
            Console.WriteLine(" 6) Сохранить изменения в Excel");
            Console.WriteLine("==========================================");
            choice = validator.ReadInt("Выберите пункт (0-6): ", 0, 6);
            Console.WriteLine("==========================================");

            try
            {
                switch (choice)
                {
                    case 1:
                        {
                            Console.Write($"Путь к файлу (Enter для '{DefaultFilePath}'): ");
                            string? input = Console.ReadLine()?.Trim();
                            string path = string.IsNullOrEmpty(input) ? DefaultFilePath : input;

                            db.LoadFromExcel(path);
                            Console.WriteLine($"База успешно загружена из '{path}'.");
                            Console.WriteLine($"Клиентов: {db.Clients.Count}, Номеров: {db.Rooms.Count}, Бронирований: {db.Bookings.Count}");
                            Pause();
                            break;
                        }

                    case 2:
                        {
                            Console.WriteLine("1) Клиенты");
                            Console.WriteLine("2) Номера");
                            Console.WriteLine("3) Бронирование");
                            Console.WriteLine("4) Все таблицы");
                            int tableChoice = validator.ReadInt("Выберите таблицу (1-4): ", 1, 4);
                            Console.WriteLine();

                            if (tableChoice == 1 || tableChoice == 4)
                            {
                                PrintClients(db.Clients);
                            }
                            if (tableChoice == 2 || tableChoice == 4)
                            {
                                PrintRooms(db.Rooms);
                            }
                            if (tableChoice == 3 || tableChoice == 4)
                            {
                                PrintBookings(db.Bookings);
                            }

                            Pause();
                            break;
                        }

                    case 3:
                        {
                            Console.WriteLine("1) Клиенты");
                            Console.WriteLine("2) Номера");
                            Console.WriteLine("3) Бронирование");
                            int tableChoice = validator.ReadInt("Из какой таблицы удалить (1-3): ", 1, 3);
                            int id = validator.ReadInt("Введите код (ID) записи: ");

                            bool deleted = false;
                            switch (tableChoice)
                            {
                                case 1:
                                    deleted = db.DeleteClient(id);
                                    break;
                                case 2:
                                    deleted = db.DeleteRoom(id);
                                    break;
                                case 3:
                                    deleted = db.DeleteBooking(id);
                                    break;
                            }

                            Console.WriteLine(deleted ? $"Запись с кодом {id} удалена." : $"Запись с кодом {id} не найдена.");
                            Pause();
                            break;
                        }

                    case 4:
                        {
                            Console.WriteLine("1) Клиенты");
                            Console.WriteLine("2) Номера");
                            Console.WriteLine("3) Бронирование");
                            int tableChoice = validator.ReadInt("В какую таблицу добавить (1-3): ", 1, 3);

                            if (tableChoice == 1)
                            {
                                int id;
                                while (true)
                                {
                                    id = validator.ReadInt("Код клиента: ");
                                    if (!db.Clients.Any(c => c.Id == id))
                                    {
                                        break;
                                    }
                                    Console.WriteLine($"Ошибка! Клиент с кодом {id} уже существует. Введите другой код.");
                                }

                                string lastName = validator.ReadString("Фамилия: ");
                                string firstName = validator.ReadString("Имя: ");
                                Console.Write("Отчество (можно оставить пустым): ");
                                string middleName = Console.ReadLine()?.Trim() ?? string.Empty;
                                string city = validator.ReadString("Место жительства: ");

                                db.AddClient(new Client(id, lastName, firstName, middleName, city));
                                Console.WriteLine("Клиент добавлен.");
                            }
                            else if (tableChoice == 2)
                            {
                                int id;
                                while (true)
                                {
                                    id = validator.ReadInt("Код номера: ");
                                    if (!db.Rooms.Any(r => r.Id == id))
                                    {
                                        break;
                                    }
                                    Console.WriteLine($"Ошибка! Номер с кодом {id} уже существует. Введите другой код.");
                                }

                                int floor = validator.ReadInt("Этаж: ");
                                int capacity = validator.ReadInt("Число мест: ");
                                decimal price = validator.ReadDecimal("Стоимость проживания: ");
                                int category = validator.ReadInt("Категория (1-5): ", 1, 5);

                                db.AddRoom(new Room(id, floor, capacity, price, category));
                                Console.WriteLine("Номер добавлен.");
                            }
                            else if (tableChoice == 3)
                            {
                                if (db.Clients.Count == 0 || db.Rooms.Count == 0)
                                {
                                    Console.WriteLine("Ошибка! Невозможно создать бронь: список клиентов или номеров пуст.");
                                    Pause();
                                    break;
                                }

                                int id;
                                while (true)
                                {
                                    id = validator.ReadInt("Код бронирования: ");
                                    if (!db.Bookings.Any(b => b.Id == id))
                                    {
                                        break;
                                    }
                                    Console.WriteLine($"Ошибка! Бронирование с кодом {id} уже существует. Введите другой код.");
                                }

                                int clientId;
                                while (true)
                                {
                                    clientId = validator.ReadInt("Код клиента: ");
                                    if (db.Clients.Any(c => c.Id == clientId))
                                    {
                                        break;
                                    }
                                    Console.WriteLine($"Ошибка! Клиент с кодом {clientId} не найден. Введите существующий код.");
                                }

                                int roomId;
                                while (true)
                                {
                                    roomId = validator.ReadInt("Код номера: ");
                                    if (db.Rooms.Any(r => r.Id == roomId))
                                    {
                                        break;
                                    }
                                    Console.WriteLine($"Ошибка! Номер с кодом {roomId} не найден. Введите существующий код.");
                                }

                                DateTime bookingDate = validator.ReadDate("Дата бронирования (дд.мм.гггг): ");
                                DateTime checkInDate = validator.ReadDate("Дата заезда (дд.мм.гггг): ");
                                DateTime checkOutDate = validator.ReadDate("Дата выезда (дд.мм.гггг): ");

                                db.AddBooking(new Booking(id, clientId, roomId, bookingDate, checkInDate, checkOutDate));
                                Console.WriteLine("Бронирование добавлено.");
                            }

                            Pause();
                            break;
                        }

                    case 5:
                        {
                            Console.WriteLine("1) [1 таблица, перечень] Номера категории 5 от 2 мест");
                            Console.WriteLine("2) [2 таблицы, перечень] Бронирования клиентов из г. Москва");
                            Console.WriteLine("3) [3 таблицы, значение] Сумма за сутки в номерах категории 5 для г. Уфа (1-16 июня)");
                            Console.WriteLine("4) [3 таблицы, значение] Кол-во бронирований 3-го этажа клиентами из г. Казань");
                            int queryChoice = validator.ReadInt("Выберите запрос (1-4): ", 1, 4);
                            Console.WriteLine();

                            if (queryChoice == 1)
                            {
                                List<Room> rooms = db.GetLuxuryRooms();
                                Console.WriteLine($"Найдено номеров: {rooms.Count}");
                                PrintRooms(rooms);
                            }
                            else if (queryChoice == 2)
                            {
                                List<string> bookings = db.GetMoscowClientsBookings();
                                Console.WriteLine($"Найдено бронирований: {bookings.Count}");
                                foreach (string line in bookings)
                                {
                                    Console.WriteLine(line);
                                }
                            }
                            else if (queryChoice == 3)
                            {
                                decimal sum = db.GetUfaLuxuryTotalDailyPrice();
                                Console.WriteLine($"Общая стоимость проживания за сутки: {sum}");
                            }
                            else if (queryChoice == 4)
                            {
                                int count = db.GetKazanThirdFloorBookingsCount();
                                Console.WriteLine($"Количество бронирований: {count}");
                            }

                            Pause();
                            break;
                        }

                    case 6:
                        {
                            Console.Write($"Путь для сохранения (Enter для '{DefaultFilePath}'): ");
                            string? input = Console.ReadLine()?.Trim();
                            string path = string.IsNullOrEmpty(input) ? DefaultFilePath : input;

                            db.SaveToExcel(path);
                            Console.WriteLine($"Изменения сохранены в '{path}'.");
                            Pause();
                            break;
                        }

                    case 0:
                        Console.WriteLine("Выход из программы.");
                        break;

                    default:
                        Console.WriteLine("Ошибка! Введено неверное значение.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
                Pause();
            }
        }
    }

    private static void PrintClients(List<Client> clients)
    {
        Console.WriteLine("--- КЛИЕНТЫ ---");
        if (clients.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        foreach (Client c in clients)
        {
            Console.WriteLine($"ID: {c.Id,-3} | {c.LastName} {c.FirstName} {c.MiddleName} | Город: {c.City}");
        }
        Console.WriteLine();
    }

    private static void PrintRooms(List<Room> rooms)
    {
        Console.WriteLine("--- НОМЕРА ---");
        if (rooms.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        foreach (Room r in rooms)
        {
            Console.WriteLine($"ID: {r.Id,-4} | Этаж: {r.Floor,-2} | Мест: {r.Capacity} | Категория: {r.Category} | Цена: {r.PricePerDay}");
        }
        Console.WriteLine();
    }

    private static void PrintBookings(List<Booking> bookings)
    {
        Console.WriteLine("--- БРОНИРОВАНИЯ ---");
        if (bookings.Count == 0)
        {
            Console.WriteLine("Список пуст.");
            return;
        }

        foreach (Booking b in bookings)
        {
            Console.WriteLine($"ID: {b.Id,-5} | Клиент: {b.ClientId,-3} | Номер: {b.RoomId,-4} | Бронь: {b.BookingDate:dd.MM.yyyy} | Заезд: {b.CheckInDate:dd.MM.yyyy} | Выезд: {b.CheckOutDate:dd.MM.yyyy}");
        }
        Console.WriteLine();
    }
}