namespace Laba5;

public class Client
{
    private int _id;
    private string _lastName;
    private string _firstName;
    private string _middleName;
    private string _city;

    public int Id
    {
        get { return _id; }
        set
        {
            if (value <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Код клиента должен быть положительным числом.");
            }

            _id = value;
        }
    }

    public string LastName
    {
        get { return _lastName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Фамилия не может быть пустой.", nameof(value));
            }

            _lastName = value.Trim();
        }
    }

    public string FirstName
    {
        get { return _firstName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Имя не может быть пустым.", nameof(value));
            }

            _firstName = value.Trim();
        }
    }

    public string MiddleName
    {
        get { return _middleName; }
        set { _middleName = value?.Trim() ?? string.Empty; }
    }

    public string City
    {
        get { return _city; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                throw new ArgumentException("Место жительства не может быть пустым.", nameof(value));
            }

            _city = value.Trim();
        }
    }

    public Client()
    {
        _id = 0;
        _lastName = string.Empty;
        _firstName = string.Empty;
        _middleName = string.Empty;
        _city = string.Empty;
    }

    public Client(int id, string lastName, string firstName, string middleName, string city) : this()
    {
        Id = id;
        LastName = lastName;
        FirstName = firstName;
        MiddleName = middleName;
        City = city;
    }

    public override string ToString()
    {
        return $"[ID: {Id}] {LastName} {FirstName} {MiddleName} | Город: {City}";
    }
}
