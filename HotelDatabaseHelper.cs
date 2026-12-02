using NPOI.HSSF.UserModel;
using NPOI.SS.UserModel;

namespace Laba5;

public class HotelDatabaseHelper
{
    private List<Client> _clients;
    private List<Room> _rooms;
    private List<Booking> _bookings;

    public List<Client> Clients
    {
        get { return _clients; }
    }

    public List<Room> Rooms
    {
        get { return _rooms; }
    }

    public List<Booking> Bookings
    {
        get { return _bookings; }
    }

    public HotelDatabaseHelper()
    {
        _clients = new List<Client>();
        _rooms = new List<Room>();
        _bookings = new List<Booking>();
    }

    public void LoadFromExcel(string filePath)
    {
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException("Файл базы данных не найден.", filePath);
        }

        using FileStream fileStream = new FileStream(filePath, FileMode.Open, FileAccess.Read);
        HSSFWorkbook workbook = new HSSFWorkbook(fileStream);

        _clients = ReadClients(workbook);
        _rooms = ReadRooms(workbook);
        _bookings = ReadBookings(workbook);
    }

    public void SaveToExcel(string filePath)
    {
        HSSFWorkbook workbook = new HSSFWorkbook();

        WriteClients(workbook);
        WriteRooms(workbook);
        WriteBookings(workbook);

        using FileStream fileStream = new FileStream(filePath, FileMode.Create, FileAccess.Write);
        workbook.Write(fileStream);
    }

    public bool DeleteClient(int id)
    {
        Client? client = _clients.FirstOrDefault(c => c.Id == id);
        if (client == null)
        {
            return false;
        }

        _bookings.RemoveAll(b => b.ClientId == id);
        return _clients.Remove(client);
    }

    public bool DeleteRoom(int id)
    {
        Room? room = _rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
        {
            return false;
        }

        _bookings.RemoveAll(b => b.RoomId == id);
        return _rooms.Remove(room);
    }

    public bool DeleteBooking(int id)
    {
        Booking? booking = _bookings.FirstOrDefault(b => b.Id == id);
        if (booking == null)
        {
            return false;
        }

        return _bookings.Remove(booking);
    }

    public void AddClient(Client client)
    {
        ArgumentNullException.ThrowIfNull(client);

        if (_clients.Any(c => c.Id == client.Id))
        {
            throw new ArgumentException($"Клиент с кодом {client.Id} уже существует.", nameof(client));
        }

        _clients.Add(client);
    }

    public void AddRoom(Room room)
    {
        ArgumentNullException.ThrowIfNull(room);

        if (_rooms.Any(r => r.Id == room.Id))
        {
            throw new ArgumentException($"Номер с кодом {room.Id} уже существует.", nameof(room));
        }

        _rooms.Add(room);
    }

    public void AddBooking(Booking booking)
    {
        ArgumentNullException.ThrowIfNull(booking);

        if (_bookings.Any(b => b.Id == booking.Id))
        {
            throw new ArgumentException($"Бронирование с кодом {booking.Id} уже существует.", nameof(booking));
        }

        if (!_clients.Any(c => c.Id == booking.ClientId))
        {
            throw new ArgumentException($"Клиент с кодом {booking.ClientId} не найден.", nameof(booking));
        }

        if (!_rooms.Any(r => r.Id == booking.RoomId))
        {
            throw new ArgumentException($"Номер с кодом {booking.RoomId} не найден.", nameof(booking));
        }

        if (booking.CheckOutDate < booking.CheckInDate)
        {
            throw new ArgumentOutOfRangeException(nameof(booking), "Дата выезда не может быть раньше даты заезда.");
        }

        _bookings.Add(booking);
    }

    public List<Room> GetLuxuryRooms()
    {
        return (from room in _rooms
                where room.Category == 5 && room.Capacity >= 2
                orderby room.PricePerDay
                select room).ToList();
    }

    public List<string> GetMoscowClientsBookings()
    {
        return (from booking in _bookings
                join client in _clients on booking.ClientId equals client.Id
                where client.City.Contains("Москва", StringComparison.OrdinalIgnoreCase)
                select $"Бронь №{booking.Id} | Клиент: {client.LastName} {client.FirstName} | Заезд: {booking.CheckInDate:dd.MM.yyyy}").ToList();
    }

    public decimal GetUfaLuxuryTotalDailyPrice()
    {
        return (from booking in _bookings
                join client in _clients on booking.ClientId equals client.Id
                join room in _rooms on booking.RoomId equals room.Id
                where room.Category == 5
                      && client.City.Contains("Уфа", StringComparison.OrdinalIgnoreCase)
                      && booking.BookingDate.Month == 6
                      && booking.BookingDate.Day >= 1
                      && booking.BookingDate.Day <= 16
                select room.PricePerDay).Sum();
    }

    public int GetKazanThirdFloorBookingsCount()
    {
        return (from booking in _bookings
                join client in _clients on booking.ClientId equals client.Id
                join room in _rooms on booking.RoomId equals room.Id
                where room.Floor == 3 && client.City.Contains("Казань", StringComparison.OrdinalIgnoreCase)
                select booking).Count();
    }

    private static List<Client> ReadClients(HSSFWorkbook workbook)
    {
        ISheet sheet = workbook.GetSheet("Клиенты") ?? throw new InvalidDataException("Лист 'Клиенты' не найден в книге Excel.");

        List<Client> result = new List<Client>();
        for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
        {
            IRow? row = sheet.GetRow(rowIndex);
            if (row == null || row.GetCell(0) == null)
            {
                continue;
            }

            Client client = new Client(
                id: (int)row.GetCell(0).NumericCellValue,
                lastName: GetCellString(row.GetCell(1)),
                firstName: GetCellString(row.GetCell(2)),
                middleName: GetCellString(row.GetCell(3)),
                city: GetCellString(row.GetCell(4)));

            result.Add(client);
        }

        return result;
    }

    private static List<Room> ReadRooms(HSSFWorkbook workbook)
    {
        ISheet sheet = workbook.GetSheet("Номера") ?? throw new InvalidDataException("Лист 'Номера' не найден в книге Excel.");

        List<Room> result = new List<Room>();
        for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
        {
            IRow? row = sheet.GetRow(rowIndex);
            if (row == null || row.GetCell(0) == null)
            {
                continue;
            }

            Room room = new Room(
                id: (int)row.GetCell(0).NumericCellValue,
                floor: (int)row.GetCell(1).NumericCellValue,
                capacity: (int)row.GetCell(2).NumericCellValue,
                pricePerDay: (decimal)row.GetCell(3).NumericCellValue,
                category: (int)row.GetCell(4).NumericCellValue);

            result.Add(room);
        }

        return result;
    }

    private static List<Booking> ReadBookings(HSSFWorkbook workbook)
    {
        ISheet sheet = workbook.GetSheet("Бронирование") ?? throw new InvalidDataException("Лист 'Бронирование' не найден в книге Excel.");

        List<Booking> result = new List<Booking>();
        for (int rowIndex = 1; rowIndex <= sheet.LastRowNum; rowIndex++)
        {
            IRow? row = sheet.GetRow(rowIndex);
            if (row == null || row.GetCell(0) == null)
            {
                continue;
            }

            Booking booking = new Booking(
                id: (int)row.GetCell(0).NumericCellValue,
                clientId: (int)row.GetCell(1).NumericCellValue,
                roomId: (int)row.GetCell(2).NumericCellValue,
                bookingDate: GetCellDateTime(row.GetCell(3)),
                checkInDate: GetCellDateTime(row.GetCell(4)),
                checkOutDate: GetCellDateTime(row.GetCell(5)));

            result.Add(booking);
        }

        return result;
    }

    private void WriteClients(HSSFWorkbook workbook)
    {
        ISheet sheet = workbook.CreateSheet("Клиенты");
        IRow header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("Код клиента");
        header.CreateCell(1).SetCellValue("Фамилия");
        header.CreateCell(2).SetCellValue("Имя");
        header.CreateCell(3).SetCellValue("Отчество");
        header.CreateCell(4).SetCellValue("Место жительства");

        for (int i = 0; i < _clients.Count; i++)
        {
            IRow row = sheet.CreateRow(i + 1);
            row.CreateCell(0).SetCellValue(_clients[i].Id);
            row.CreateCell(1).SetCellValue(_clients[i].LastName);
            row.CreateCell(2).SetCellValue(_clients[i].FirstName);
            row.CreateCell(3).SetCellValue(_clients[i].MiddleName);
            row.CreateCell(4).SetCellValue(_clients[i].City);
        }
    }

    private void WriteRooms(HSSFWorkbook workbook)
    {
        ISheet sheet = workbook.CreateSheet("Номера");
        IRow header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("Код номера");
        header.CreateCell(1).SetCellValue("Этаж");
        header.CreateCell(2).SetCellValue("Число мест");
        header.CreateCell(3).SetCellValue("Стоимость проживания");
        header.CreateCell(4).SetCellValue("Категория");

        for (int i = 0; i < _rooms.Count; i++)
        {
            IRow row = sheet.CreateRow(i + 1);
            row.CreateCell(0).SetCellValue(_rooms[i].Id);
            row.CreateCell(1).SetCellValue(_rooms[i].Floor);
            row.CreateCell(2).SetCellValue(_rooms[i].Capacity);
            row.CreateCell(3).SetCellValue((double)_rooms[i].PricePerDay);
            row.CreateCell(4).SetCellValue(_rooms[i].Category);
        }
    }

    private void WriteBookings(HSSFWorkbook workbook)
    {
        ISheet sheet = workbook.CreateSheet("Бронирование");
        IRow header = sheet.CreateRow(0);
        header.CreateCell(0).SetCellValue("Код бронирования");
        header.CreateCell(1).SetCellValue("Код клиента");
        header.CreateCell(2).SetCellValue("Код номера");
        header.CreateCell(3).SetCellValue("Дата бронирования");
        header.CreateCell(4).SetCellValue("Дата заезда");
        header.CreateCell(5).SetCellValue("Дата выезда");

        ICellStyle dateStyle = workbook.CreateCellStyle();
        IDataFormat format = workbook.CreateDataFormat();
        dateStyle.DataFormat = format.GetFormat("dd.MM.yyyy");

        for (int i = 0; i < _bookings.Count; i++)
        {
            IRow row = sheet.CreateRow(i + 1);
            row.CreateCell(0).SetCellValue(_bookings[i].Id);
            row.CreateCell(1).SetCellValue(_bookings[i].ClientId);
            row.CreateCell(2).SetCellValue(_bookings[i].RoomId);

            ICell bookingDateCell = row.CreateCell(3);
            bookingDateCell.SetCellValue(_bookings[i].BookingDate);
            bookingDateCell.CellStyle = dateStyle;

            ICell checkInDateCell = row.CreateCell(4);
            checkInDateCell.SetCellValue(_bookings[i].CheckInDate);
            checkInDateCell.CellStyle = dateStyle;

            ICell checkOutDateCell = row.CreateCell(5);
            checkOutDateCell.SetCellValue(_bookings[i].CheckOutDate);
            checkOutDateCell.CellStyle = dateStyle;
        }
    }

    private static string GetCellString(ICell? cell)
    {
        if (cell == null)
        {
            return string.Empty;
        }

        return cell.CellType == CellType.String ? cell.StringCellValue.Trim() : cell.ToString()?.Trim() ?? string.Empty;
    }

    private static DateTime GetCellDateTime(ICell? cell)
    {
        if (cell == null)
        {
            throw new InvalidDataException("Обнаружена пустая ячейка даты.");
        }

        if (cell.CellType == CellType.Numeric && DateUtil.IsCellDateFormatted(cell))
        {
            return cell.DateCellValue ?? throw new InvalidDataException("Не удалось прочитать дату из ячейки.");
        }

        if (DateTime.TryParse(cell.ToString(), out DateTime parsedDate))
        {
            return parsedDate;
        }

        throw new InvalidDataException($"Некорректный формат даты в ячейке: {cell}");
    }
}