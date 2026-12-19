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

    // метод
    public string GetInfo()
    {
        return $"Гість: {FullName} | тел: {Phone} | {Email}";
    }
}
