namespace Laba5;

public class Room
{
    private int _id;
    private int _floor;
    private int _capacity;
    private decimal _pricePerDay;
    private int _category;

    public int Id
    {
        get { return _id; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Код номера должен быть положительным числом.");
            }

            _id = value;
        }
    }

    public int Floor
    {
        get { return _floor; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Этаж должен быть положительным числом.");
            }

            _floor = value;
        }
    }

    public int Capacity
    {
        get { return _capacity; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Число мест должно быть больше нуля.");
            }

            _capacity = value;
        }
    }

    public decimal PricePerDay
    {
        get { return _pricePerDay; }
        set
        {
            if (value < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Стоимость проживания не может быть отрицательной.");
            }

            _pricePerDay = value;
        }
    }

    public int Category
    {
        get { return _category; }
        set
        {
            if (value < 1 || value > 5)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Категория номера должна быть от 1 до 5.");
            }

            _category = value;
        }
    }

    public Room()
    {
        _id = 0;
        _floor = 0;
        _capacity = 0;
        _pricePerDay = 0;
        _category = 0;
    }

    public Room(int id, int floor, int capacity, decimal pricePerDay, int category) : this()
    {
        Id = id;
        Floor = floor;
        Capacity = capacity;
        PricePerDay = pricePerDay;
        Category = category;
    }

    public override string ToString()
    {
        return $"[Код: {Id}] Этаж: {Floor} | Мест: {Capacity} | Цена/сутки: {PricePerDay} руб. | Категория: {Category}*";
    }
}