namespace Laba5;

public class Booking
{
    private int _id;
    private int _clientId;
    private int _roomId;
    private DateTime _bookingDate;
    private DateTime _checkInDate;
    private DateTime _checkOutDate;

    public int Id
    {
        get { return _id; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Код бронирования должен быть положительным числом.");
            }

            _id = value;
        }
    }

    public int ClientId
    {
        get { return _clientId; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Код клиента должен быть положительным числом.");
            }

            _clientId = value;
        }
    }

    public int RoomId
    {
        get { return _roomId; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Код номера должен быть положительным числом.");
            }

            _roomId = value;
        }
    }

    public DateTime BookingDate
    {
        get { return _bookingDate; }
        set { _bookingDate = value; }
    }

    public DateTime CheckInDate
    {
        get { return _checkInDate; }
        set { _checkInDate = value; }
    }

    public DateTime CheckOutDate
    {
        get { return _checkOutDate; }
        set { _checkOutDate = value; }
    }

    public Booking()
    {
        _id = 0;
        _clientId = 0;
        _roomId = 0;
        _bookingDate = DateTime.MinValue;
        _checkInDate = DateTime.MinValue;
        _checkOutDate = DateTime.MinValue;
    }

    public Booking(int id, int clientId, int roomId, DateTime bookingDate, DateTime checkInDate, DateTime checkOutDate) : this()
    {
        Id = id;
        ClientId = clientId;
        RoomId = roomId;
        BookingDate = bookingDate;
        CheckInDate = checkInDate;
        CheckOutDate = checkOutDate;
    }

    public override string ToString()
    {
        return $"[Бронь №{Id}] Клиент ID: {ClientId} | Номер ID: {RoomId} | Дата брони: {BookingDate:dd.MM.yyyy} | Заезд: {CheckInDate:dd.MM.yyyy} | Выезд: {CheckOutDate:dd.MM.yyyy}";
    }
}