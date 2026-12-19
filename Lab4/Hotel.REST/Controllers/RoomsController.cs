using Hotel.Common;
using Hotel.Infrastructure.Models;
using Hotel.REST.Models;
using Microsoft.AspNetCore.Mvc;

namespace Hotel.REST.Controllers;

[ApiController]
[Route("api/rooms")]
public class RoomsController : ControllerBase
{
    private readonly ICrudServiceAsync<StandardRoomModel> _roomService;

    public RoomsController(ICrudServiceAsync<StandardRoomModel> roomService)
    {
        _roomService = roomService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<StandardRoomDto>>> GetAll([FromQuery] int? page, [FromQuery] int? amount)
    {
        var items = (page.HasValue && amount.HasValue)
            ? await _roomService.ReadAllAsync(page.Value, amount.Value)
            : await _roomService.ReadAllAsync();

        var result = items.Select(ToDto).ToList();
        return Ok(result);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<StandardRoomDto>> GetById(Guid id)
    {
        var item = await _roomService.ReadAsync(id);
        if (item == null)
        {
            return NotFound();
        }
        return Ok(ToDto(item));
    }

    [HttpPost]
    public async Task<ActionResult<StandardRoomDto>> Create([FromBody] SaveStandardRoomDto dto)
    {
        var model = new StandardRoomModel
        {
            ExternalId = Guid.NewGuid(),
            Number = dto.Number,
            PricePerNight = dto.PricePerNight,
            Capacity = dto.Capacity,
            IsAvailable = dto.IsAvailable,
            HasBalcony = dto.HasBalcony,
            BedType = dto.BedType,
            Floor = dto.Floor
        };

        await _roomService.CreateAsync(model);
        await _roomService.SaveAsync();

        var created = ToDto(model);
        return CreatedAtAction(nameof(GetById), new { id = created.ExternalId }, created);
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<StandardRoomDto>> Update(Guid id, [FromBody] SaveStandardRoomDto dto)
    {
        var existing = await _roomService.ReadAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        existing.Number = dto.Number;
        existing.PricePerNight = dto.PricePerNight;
        existing.Capacity = dto.Capacity;
        existing.IsAvailable = dto.IsAvailable;
        existing.HasBalcony = dto.HasBalcony;
        existing.BedType = dto.BedType;
        existing.Floor = dto.Floor;

        await _roomService.UpdateAsync(existing);
        await _roomService.SaveAsync();

        return Ok(ToDto(existing));
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var existing = await _roomService.ReadAsync(id);
        if (existing == null)
        {
            return NotFound();
        }

        await _roomService.RemoveAsync(existing);
        await _roomService.SaveAsync();
        return NoContent();
    }

    private static StandardRoomDto ToDto(StandardRoomModel m) => new()
    {
        ExternalId = m.ExternalId,
        Number = m.Number,
        PricePerNight = m.PricePerNight,
        Capacity = m.Capacity,
        IsAvailable = m.IsAvailable,
        HasBalcony = m.HasBalcony,
        BedType = m.BedType,
        Floor = m.Floor
    };
}
