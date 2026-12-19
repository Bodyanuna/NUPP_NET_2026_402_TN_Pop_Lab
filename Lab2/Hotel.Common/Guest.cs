namespace Hotel.Common;

public class Guest : IEntity
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // конструктор
    public Guest()
    {
        Id = Guid.NewGuid();
    }

    // конструктор
    public Guest(string fullName, string phone, string email)
    {
        Id = Guid.NewGuid();
        FullName = fullName;
        Phone = phone;
        Email = email;
    }

    // статичний метод створення з випадковими даними
    public static Guest CreateNew()
    {
        string[] names = { "Олег Коваленко", "Ірина Бондар", "Тарас Мельник", "Олена Савченко", "Дмитро Шевченко" };
        string fullName = names[Random.Shared.Next(names.Length)];
        string phone = $"+380{Random.Shared.Next(50, 99)}{Random.Shared.Next(1000000, 9999999)}";
        string email = $"guest{Random.Shared.Next(1000, 9999)}@example.com";
        return new Guest(fullName, phone, email);
    }

    // метод
    public string GetInfo()
    {
        return $"Гість: {FullName} | тел: {Phone} | {Email}";
    }
}
