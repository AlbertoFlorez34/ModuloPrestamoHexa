using Microsoft.AspNetCore.Mvc;
using ModuloPrestamoHexa.Application.Ports;
using ModuloPrestamoHexa.Application.UseCases.CrearPrestamo;
using ModuloPrestamoHexa.Domain.Entities;

namespace ModuloPrestamoHexa.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]


    public class PrestamosController : ControllerBase
    {
        private readonly CrearPrestamoHandler _crearPrestamoHandler;
        private readonly IPrestamoRepository _repository;

        public PrestamosController(IPrestamoRepository repository)
        {
            _repository = repository;
            _crearPrestamoHandler = new CrearPrestamoHandler(repository);
        }

        [HttpGet]
        public async Task<IActionResult> Listar()
        {
            var prestamos = await _repository.ListarAsync();
            return Ok(prestamos);
        }

        [HttpPost]

        public async Task<IActionResult> Crear([FromBody] Prestamo nuevo)
        {
            var prestamo = await _crearPrestamoHandler.EjecutarAsync(nuevo);
            return CreatedAtAction(nameof(Listar), new { id = prestamo.Id }, prestamo);
        }
    }
}
