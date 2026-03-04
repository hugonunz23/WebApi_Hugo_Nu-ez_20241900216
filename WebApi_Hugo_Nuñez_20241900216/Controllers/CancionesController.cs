using Microsoft.AspNetCore.Mvc;
using WebApi_Hugo_Nuñez_20241900216.Entities;
using WebApi_Hugo_Nuñez_20241900216.Features.Canciones;
namespace WebApi_Hugo_Nuñez_20241900216.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CancionesController : ControllerBase
    {
        private readonly CancionAppService _service;

        public CancionesController(CancionAppService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(_service.ObtenerTodas());
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var cancion = _service.ObtenerPorId(id);

            if (cancion == null)
                return NotFound();

            return Ok(cancion);
        }

        [HttpPost]
        public IActionResult Post(Cancion cancion)
        {
            if (!_service.Agregar(cancion))
                return BadRequest("Datos inválidos");

            return Ok(cancion);
        }

        [HttpPut("{id}")]
        public IActionResult Put(int id, Cancion cancion)
        {
            if (!_service.Actualizar(id, cancion))
                return NotFound();

            return Ok(cancion);
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            if (!_service.Eliminar(id))
                return NotFound();

            return Ok();
        }







    }
}
