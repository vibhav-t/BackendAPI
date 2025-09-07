using BackendAPI.Billing.Service;
using Microsoft.AspNetCore.Mvc;

namespace BackendAPI.Billing;
[ApiController]
[Route("api/[controller]")]
public class BillingController(BillingService _service) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var billing = await _service.GetByIdAsync(id);
        return billing is null ? NotFound() : Ok(billing);
    }

    [HttpPost]
    public async Task<IActionResult> Create(Billing billing)
    {
        var created = await _service.CreateAsync(billing);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, Billing billing)
    {
        await _service.UpdateAsync(id, billing);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

}
