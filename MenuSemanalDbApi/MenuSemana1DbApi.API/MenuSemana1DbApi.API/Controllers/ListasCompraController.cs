using Dominio.Entidades;
using Infraestructura.AccesoDatos.Interfaces;
using MenuSemana1DbApi.API.Models.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace MenuSemana1DbApi.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ListasCompraController : ControllerBase
    {
        private readonly IListaCompraRepository _listaCompraRepository;

        public ListasCompraController(
            IListaCompraRepository listaCompraRepository)
        {
            _listaCompraRepository = listaCompraRepository;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ListaCompra>>> Get()
        {
            var listasCompra =
                await _listaCompraRepository.ObtenerTodasAsync();

            return Ok(listasCompra);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ListaCompra>> Get(int id)
        {
            var listaCompra =
                await _listaCompraRepository.ObtenerPorIdAsync(id);

            if (listaCompra == null)
            {
                return NotFound();
            }

            return Ok(listaCompra);
        }

        [HttpPost]
        public async Task<ActionResult<ListaCompra>> Post(
            CreateListaCompraDto dto)
        {
            var listaCompra = new ListaCompra
            {
                Producto = dto.Producto,
                Cantidad = dto.Cantidad,
                UnidadMedida = dto.UnidadMedida,
                Comprado = dto.Comprado
            };

            await _listaCompraRepository.CrearAsync(listaCompra);

            return CreatedAtAction(
                nameof(Get),
                new { id = listaCompra.Id },
                listaCompra);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ListaCompra>> Put(
            int id,
            UpdateListaCompraDto dto)
        {
            var listaCompra = new ListaCompra
            {
                Producto = dto.Producto,
                Cantidad = dto.Cantidad,
                UnidadMedida = dto.UnidadMedida,
                Comprado = dto.Comprado
            };

            var resultado =
                await _listaCompraRepository.ActualizarAsync(
                    id,
                    listaCompra);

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
                await _listaCompraRepository.EliminarAsync(id);

            if (!eliminado)
            {
                return NotFound();
            }

            return NoContent();
        }
    }
}
