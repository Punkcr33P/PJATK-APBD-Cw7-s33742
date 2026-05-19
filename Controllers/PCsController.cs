using PJATK_APBD_Cw7_s33742.DTOs;
using PJATK_APBD_Cw7_s33742.Services;

namespace PJATK_APBD_Cw7_s33742.Controllers;

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class PCsController : ControllerBase
{
    private readonly IPcService _pcService;

    public PCsController(IPcService pcService)
    {
        _pcService = pcService;
    }
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var pcs = await _pcService.GetAllPcsAsync();
        return Ok(pcs);
    }
    [HttpPost]
    public async Task<IActionResult> Create(PCCreateRequestDto request)
    {
        var createdPc = await _pcService.CreatePcAsync(request);
        return Created($"api/pcs/{createdPc.Id}", createdPc);
    }
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, PCCreateRequestDto request)
    {
        var updated = await _pcService.UpdatePcAsync(id, request);
        if (!updated) return NotFound();
        return Ok();
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _pcService.DeletePcAsync(id);
        if (!deleted) return NotFound();
        return NoContent();
    }
    [HttpGet("{id}/components")]
    public async Task<IActionResult> GetComponents(int id)
    {
        var result = await _pcService.GetPcComponentsAsync(id);
        if (result == null) 
            return NotFound();
        return Ok(result);
    }
}