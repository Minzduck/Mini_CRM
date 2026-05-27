using System;
using System.Threading.Tasks;
using backend.DTOs;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers;

[ApiController]
[Route("api/[controller]")]
public class LeadController : ControllerBase
{
    private readonly ILeadService _leadService;

    public LeadController(ILeadService leadService)
    {
        _leadService = leadService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var leads = await _leadService.GetAllAsync();
        return Ok(leads);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var lead = await _leadService.GetByIdAsync(id);
        if (lead is null)
        {
            return NotFound();
        }

        return Ok(lead);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LeadDto leadDto)
    {
        var createdLead = await _leadService.CreateAsync(leadDto);
        return CreatedAtAction(nameof(GetById), new { id = createdLead.Id }, createdLead);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] LeadDto leadDto)
    {
        if (id != leadDto.Id)
        {
            return BadRequest();
        }

        await _leadService.UpdateAsync(leadDto);
        return NoContent();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        await _leadService.DeleteAsync(id);
        return NoContent();
    }
}
