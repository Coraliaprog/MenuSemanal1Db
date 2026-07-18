using Dominio.Entidades;
using Infraestructura.AccesoDatos.Interfaces;
using MenuSemana1DbApi.API.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MenuSemana1DbApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComidasController : ControllerBase
    {
        private readonly IComidaRepository _comidaRepository;

        public ComidasController(IComidaRepository comidaRepository)
        {
            _comidaRepository = comidaRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Comida>>> Get()
        {
            var comidas = await _comidaRepository.ObtenerTodasAsync();

            return Ok(comidas);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Comida>> Get(int id)
        {
            var comida = await _comidaRepository.ObtenerPorIdAsync(id);

            if (comida == null)
            {
                return NotFound();
            }

            return Ok(comida);
        }

        [HttpPost]
        public async Task<ActionResult<Comida>> Post(CreateComidaDto dto)
        {
            var comida = new Comida
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                MenuSemanalId = dto.MenuSemanalId
            };

            await _comidaRepository.CrearAsync(comida);

            return CreatedAtAction(nameof(Get), new { id = comida.Id }, comida);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<Comida>> Put(int id, UpdateComidaDto dto)
        {
            var comida = new Comida
            {
                Nombre = dto.Nombre,
                Descripcion = dto.Descripcion,
                MenuSemanalId = dto.MenuSemanalId
            };

            var resultado = await _comidaRepository.ActualizarAsync(id, comida);

            if (resultado == null)
            {
                return NotFound();
            }

            return Ok(resultado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado = await _comidaRepository.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}