using AspNetMedicalSuppliesWeek1.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace AspNetMedicalSuppliesWeek1.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SuppliesController : ControllerBase
{
    private readonly MedicalSupplyService _medicalSupplyService;

    public SuppliesController(MedicalSupplyService medicalSupplyService)
    {
        _medicalSupplyService = medicalSupplyService;
    }

    [HttpGet]
    public IActionResult GetAll()
    {
        var supplies = _medicalSupplyService.GetAll()
            .Select(s => new
            {
                s.Id,
                s.Name,
                s.Category,
                s.Brand,
                s.ImportYear,
                s.Quantity,
                Status = _medicalSupplyService.GetStockStatus(s.Quantity)
            });

        return Ok(supplies);
    }

    [HttpGet("stats")]
    public IActionResult GetStats()
    {
        return Ok(_medicalSupplyService.GetStats());
    }
}