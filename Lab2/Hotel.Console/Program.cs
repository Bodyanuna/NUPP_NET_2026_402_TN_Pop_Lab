using System.Text;
using Hotel.Common;

Console.OutputEncoding = Encoding.UTF8;

Console.WriteLine("=== Система бронювання готелю (Лаб 2) ===");

string filePath = "rooms_lab2.json";
var service = new CrudServiceAsync<StandardRoom>(filePath);

const int totalCount = 1200;
Parallel.For(0, totalCount, _ =>
{
    var room = StandardRoom.CreateNew();
    service.CreateAsync(room).GetAwaiter().GetResult();
});

var allRooms = (await service.ReadAllAsync()).ToList();
Console.WriteLine($"Паралельно створено номерів: {allRooms.Count}");

Console.WriteLine("\n--- Статистика LINQ ---");
Console.WriteLine($"Ціна за ніч: min={allRooms.Min(r => r.PricePerNight):F2}, max={allRooms.Max(r => r.PricePerNight):F2}, avg={allRooms.Average(r => r.PricePerNight):F2} грн");
Console.WriteLine($"Місткість: min={allRooms.Min(r => r.Capacity)}, max={allRooms.Max(r => r.Capacity)}, avg={allRooms.Average(r => r.Capacity):F2} місць");
Console.WriteLine($"Поверх: min={allRooms.Min(r => r.Floor)}, max={allRooms.Max(r => r.Floor)}, avg={allRooms.Average(r => r.Floor):F2}");

Console.WriteLine("\n--- Пагінація: сторінка 1 по 3 записи ---");
var page1 = await service.ReadAllAsync(1, 3);
foreach (var r in page1)
{
    Console.WriteLine("  " + r.GetInfo());
}

int iterated = 0;
foreach (var _ in service)
{
    iterated++;
}
Console.WriteLine($"\nПеребір через IEnumerable (foreach): {iterated} елементів");

bool saved = await service.SaveAsync();
Console.WriteLine($"Асинхронне збереження у {filePath}: {(saved ? "успішно" : "помилка")}");

Console.WriteLine("\n--- Примітиви синхронізації ---");

// 1. lock
object locker = new();
int counter = 0;
Parallel.For(0, 1000, _ =>
{
    lock (locker)
    {
        counter++;
    }
});
Console.WriteLine($"lock: фінальне значення лічильника = {counter}");

// 2. Semaphore (максимум 2 потоки одночасно)
using var semaphore = new Semaphore(2, 2);
int entered = 0;
int maxConcurrent = 0;
var semTasks = Enumerable.Range(1, 5).Select(i => Task.Run(() =>
{
    semaphore.WaitOne();
    try
    {
        int now = Interlocked.Increment(ref entered);
        int prev;
        do
        {
            prev = maxConcurrent;
            if (now <= prev) break;
        } while (Interlocked.CompareExchange(ref maxConcurrent, now, prev) != prev);

        Thread.Sleep(40);
    }
    finally
    {
        Interlocked.Decrement(ref entered);
        semaphore.Release();
    }
})).ToArray();
await Task.WhenAll(semTasks);
Console.WriteLine($"Semaphore(2,2): максимум потоків одночасно = {maxConcurrent}");

// 3. AutoResetEvent
using var signal = new AutoResetEvent(false);
string eventMessage = string.Empty;
var worker = Task.Run(() =>
{
    signal.WaitOne();
    eventMessage = "сигнал отримано";
});
Thread.Sleep(30);
signal.Set();
await worker;
Console.WriteLine($"AutoResetEvent: {eventMessage}");
