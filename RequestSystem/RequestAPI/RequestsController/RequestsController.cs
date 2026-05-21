using Microsoft.AspNetCore.Mvc;
using RequestAPI.Models;
using RequestAPI.Services;

namespace RequestAPI.Controllers;

[ApiController]
[Route("api/requests")]
public class RequestsController : ControllerBase
{
    private readonly IRequestService _service;

    public RequestsController(IRequestService service)
        => _service = service;

    [HttpGet]
    public async Task<ActionResult<List<UserRequest>>> GetAll()
        => Ok(await _service.GetAllAsync());

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<UserRequest>> GetById(Guid id)
    {
        var r = await _service.GetByIdAsync(id);
        return r is null ? NotFound() : Ok(r);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<UserRequest>>> Search(
        [FromQuery] string query)
        => Ok(await _service.SearchAsync(query));

    [HttpPost]
    public async Task<ActionResult<UserRequest>> Create(
        [FromBody] UserRequest request)
    {
        try
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById),
                new { id = created.Id }, created);
        }
        catch (ArgumentException ex) { return BadRequest(ex.Message); }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id, [FromBody] UserRequest request)
    {
        var ok = await _service.UpdateAsync(id, request);
        return ok ? NoContent() : NotFound();
    }

    [HttpPut("{id:guid}/status")]
    public async Task<IActionResult> ChangeStatus(
        Guid id, [FromQuery] RequestStatus status)
    {
        try
        {
            var ok = await _service.ChangeStatusAsync(id, status);
            return ok ? NoContent() : NotFound();
        }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var ok = await _service.DeleteAsync(id);
        return ok ? NoContent() : NotFound();
    }
}