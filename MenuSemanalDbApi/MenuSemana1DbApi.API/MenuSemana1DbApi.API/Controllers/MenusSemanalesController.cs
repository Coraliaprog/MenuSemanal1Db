using Dominio.Entidades;
using Infraestructura.AccesoDatos.Interfaces;
using MenuSemana1DbApi.API.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MenuSemana1DbApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MenusSemanalesController : ControllerBase
    {
        private readonly IMenuSemanalRepository _menuSemanalRepository;

        public MenusSemanalesController(
            IMenuSemanalRepository menuSemanalRepository)
        {
            _menuSemanalRepository = menuSemanalRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuSemanal>>> Get()
        {
            var menusSemanales =
                await _menuSemanalRepository.ObtenerTodosAsync();

            return Ok(menusSemanales);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MenuSemanal>> Get(int id)
        {
            var menuSemanal =
                await _menuSemanalRepository.ObtenerPorIdAsync(id);

            if (menuSemanal == null)
            {
                return NotFound();
            }

            return Ok(menuSemanal);
        }

        [HttpPost]
        public async Task<ActionResult<MenuSemanal>> Post(
            CreateMenuSemanalDto dto)
        {
            var menuSemanal = new MenuSemanal
            {
                Nombre = dto.Nombre,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin
            };

            await _menuSemanalRepository.CrearAsync(menuSemanal);

            return CreatedAtAction(
                nameof(Get),
                new { id = menuSemanal.Id },
                menuSemanal);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<MenuSemanal>> Put(
            int id,
            UpdateMenuSemanalDto dto)
        {
            var menuSemanal = new MenuSemanal
            {
                Nombre = dto.Nombre,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin
            };

            var resultado =
                await _menuSemanalRepository.ActualizarAsync(
                    id,
                    menuSemanal);

            if (resultado == null)
            {
                return NotFound();
            }

            return Ok(resultado);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var eliminado =
                await _menuSemanalRepository.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}