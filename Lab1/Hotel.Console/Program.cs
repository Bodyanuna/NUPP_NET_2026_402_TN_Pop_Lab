using System.Text;
using Hotel.Common;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Система бронювання готелю (Лаб 1) ===");

var standard1 = new StandardRoom(101, 1400, 2, true, "двоспальне", 1);
var standard2 = new StandardRoom(102, 1200, 2, false, "два односпальні", 1);
var suite1 = new SuiteRoom(301, 3200, 4, true, 2, 28.5);
var guest = new Guest("Коваленко Олег", "+380501112233", "oleg@example.com");

Console.WriteLine($"Створено номерів (статичне поле): {Room.TotalRoomsCreated}");
Console.WriteLine($"Ціна 3 ночей у номері 301 (статичний метод): {Room.CalculateStayPrice(suite1.PricePerNight, 3):F2} грн");
Console.WriteLine($"Цінник (метод розширення): {standard1.GetPriceTag()}");
Console.WriteLine(suite1.GetInfo());
Console.WriteLine(guest.GetInfo());

var booking = new Booking(suite1.Id, guest.Id, 3, Room.CalculateStayPrice(suite1.PricePerNight, 3));
Console.WriteLine(booking.GetInfo());

Console.WriteLine("\n--- Подія зміни статусу номера ---");
standard1.StatusChanged += (room, available) =>
{
    Console.WriteLine($"Подія: номер {room.Number} тепер {(available ? "вільний" : "зайнятий")}");
};
standard1.SetAvailability(false);

Console.WriteLine("\n--- Перевірка CRUD сервісу ---");
var roomService = new CrudService<StandardRoom>();
roomService.Create(standard1);
roomService.Create(standard2);

Console.WriteLine("Після додавання:");
foreach (var r in roomService.ReadAll())
{
    Console.WriteLine("  " + r.GetInfo());
}

var found = roomService.Read(standard1.Id);
Console.WriteLine($"Знайдено за Id: номер {found.Number}, ціна {found.PricePerNight:F2} грн");

standard2.PricePerNight = 1300;
standard2.HasBalcony = true;
roomService.Update(standard2);
Console.WriteLine("Після оновлення номера 102:");
Console.WriteLine("  " + roomService.Read(standard2.Id).GetInfo());

string filePath = "rooms.json";
roomService.Save(filePath);
Console.WriteLine($"\n--- Додаткове завдання: Save / Load ({filePath}) ---");

var loadedService = new CrudService<StandardRoom>();
loadedService.Load(filePath);
Console.WriteLine("Завантажено з файлу:");
foreach (var r in loadedService.ReadAll())
{
    Console.WriteLine("  " + r.GetInfo());
}

roomService.Remove(standard1);
Console.WriteLine($"\nПісля видалення номера 101 залишилось у сервісі: {roomService.ReadAll().Count()}");
