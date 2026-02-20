using Servicentro.Models;
using Servicentro.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace Servicentro.Controllers;  
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CombustibleController : ControllerBase
{
    private readonly ICombustibleServices _combustibleServices;
    public CombustibleController(ICombustibleServices combustibleServices)
    {
        _combustibleServices = combustibleServices;
    }
    [HttpGet]
    public ActionResult<List<Combustible>> GetAll()    {
        var combustibles = _combustibleServices.GetAll();
        return Ok(combustibles);
    }
    [HttpGet("{id}")]
    public ActionResult<Combustible> GetById(int id)
    {
        var combustible = _combustibleServices.GetById(id);
        if (combustible == null) return NotFound("Combustible no encontrado");
        return Ok(combustible);
    }
    [HttpPost]
    public ActionResult Create(Combustible combustible)
    {
        _combustibleServices.Add(combustible);
        return CreatedAtAction(nameof(GetById), new { id = combustible.Id }, combustible);
    }
    [HttpPut("{id}")]
    public ActionResult Update(int id, Combustible combustible)
    {   if (id != combustible.Id) return BadRequest("El ID del combustible no coincide con el ID de la ruta");
        _combustibleServices.Update(combustible);
        return Ok(combustible);
    }
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {        _combustibleServices.Delete(id);
        return NoContent();
    }
}