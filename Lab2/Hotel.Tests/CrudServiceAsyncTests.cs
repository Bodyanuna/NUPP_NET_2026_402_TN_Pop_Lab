using System.Text.Json;
using Hotel.Common;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Hotel.Tests;

[TestClass]
public class CrudServiceAsyncTests
{
    private string _tempFile = string.Empty;
    private CrudServiceAsync<StandardRoom> _service = null!;

    [TestInitialize]
    public void Setup()
    {
        _tempFile = Path.Combine(Path.GetTempPath(), $"hotel_test_{Guid.NewGuid()}.json");
        _service = new CrudServiceAsync<StandardRoom>(_tempFile);
    }

    [TestCleanup]
    public void Cleanup()
    {
        if (File.Exists(_tempFile))
        {
            File.Delete(_tempFile);
        }
    }

    [TestMethod]
    public async Task CreateAsync_AddsNewItem_ReturnsTrue()
    {
        var room = StandardRoom.CreateNew();
        bool result = await _service.CreateAsync(room);
        Assert.IsTrue(result);
        Assert.AreEqual(1, (await _service.ReadAllAsync()).Count());
    }

    [TestMethod]
    public async Task CreateAsync_DuplicateId_ReturnsFalse()
    {
        var room = StandardRoom.CreateNew();
        await _service.CreateAsync(room);
        bool second = await _service.CreateAsync(room);
        Assert.IsFalse(second);
    }

    [TestMethod]
    public async Task ReadAsync_ExistingId_ReturnsItem()
    {
        var room = new StandardRoom(101, 1500, 2, true, "двоспальне", 1);
        await _service.CreateAsync(room);
        var found = await _service.ReadAsync(room.Id);
        Assert.IsNotNull(found);
        Assert.AreEqual(101, found.Number);
    }

    [TestMethod]
    public async Task ReadAsync_MissingId_ReturnsNull()
    {
        var found = await _service.ReadAsync(Guid.NewGuid());
        Assert.IsNull(found);
    }

    [TestMethod]
    public async Task ReadAllAsync_ReturnsAllCreatedItems()
    {
        for (int i = 0; i < 5; i++)
        {
            await _service.CreateAsync(StandardRoom.CreateNew());
        }
        var all = (await _service.ReadAllAsync()).ToList();
        Assert.HasCount(5, all);
    }

    [TestMethod]
    public async Task ReadAllAsync_Pagination_ReturnsExpectedPage()
    {
        for (int i = 0; i < 10; i++)
        {
            await _service.CreateAsync(StandardRoom.CreateNew());
        }
        var page1 = (await _service.ReadAllAsync(1, 4)).ToList();
        var page2 = (await _service.ReadAllAsync(2, 4)).ToList();
        var page3 = (await _service.ReadAllAsync(3, 4)).ToList();

        Assert.HasCount(4, page1);
        Assert.HasCount(4, page2);
        Assert.HasCount(2, page3);
    }

    [TestMethod]
    public async Task ReadAllAsync_InvalidPagination_ReturnsEmpty()
    {
        await _service.CreateAsync(StandardRoom.CreateNew());
        Assert.AreEqual(0, (await _service.ReadAllAsync(0, 5)).Count());
        Assert.AreEqual(0, (await _service.ReadAllAsync(1, 0)).Count());
    }

    [TestMethod]
    public async Task UpdateAsync_ExistingItem_UpdatesValue()
    {
        var room = new StandardRoom(201, 1200, 2, false, "односпальне", 2);
        await _service.CreateAsync(room);
        room.PricePerNight = 1650;
        bool updated = await _service.UpdateAsync(room);
        Assert.IsTrue(updated);
        Assert.AreEqual(1650, (await _service.ReadAsync(room.Id)).PricePerNight);
    }

    [TestMethod]
    public async Task UpdateAsync_MissingItem_ReturnsFalse()
    {
        var room = StandardRoom.CreateNew();
        bool updated = await _service.UpdateAsync(room);
        Assert.IsFalse(updated);
    }

    [TestMethod]
    public async Task RemoveAsync_ExistingAndMissingItem()
    {
        var room = StandardRoom.CreateNew();
        await _service.CreateAsync(room);
        Assert.IsTrue(await _service.RemoveAsync(room));
        Assert.IsFalse(await _service.RemoveAsync(room));
        Assert.IsNull(await _service.ReadAsync(room.Id));
    }

    [TestMethod]
    public async Task SaveAsync_CreatesValidJsonFile()
    {
        await _service.CreateAsync(StandardRoom.CreateNew());
        await _service.CreateAsync(StandardRoom.CreateNew());
        bool saved = await _service.SaveAsync();
        Assert.IsTrue(saved);
        Assert.IsTrue(File.Exists(_tempFile));
        string json = await File.ReadAllTextAsync(_tempFile);
        var loaded = JsonSerializer.Deserialize<List<StandardRoom>>(json);
        Assert.IsNotNull(loaded);
        Assert.HasCount(2, loaded);
    }

    [TestMethod]
    public async Task ParallelCreateAsync_IsThreadSafe()
    {
        Parallel.For(0, 1000, _ =>
        {
            _service.CreateAsync(StandardRoom.CreateNew()).GetAwaiter().GetResult();
        });
        int count = (await _service.ReadAllAsync()).Count();
        Assert.AreEqual(1000, count);
        Assert.AreEqual(1000, _service.Count());
    }
}
