using ApiPedidos.Api.DTOs;
using ApiPedidos.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Api.Controllers
{
    [ApiController]
    [Route("api/pedido-veiculos")]
    public class PedidoVeiculoController : ControllerBase
    {
        private readonly IPedidoVeiculosAppService _service;

        public PedidoVeiculoController(IPedidoVeiculosAppService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Criar([FromBody] PedidoVeiculosCreateDto dto)
        {
            var result = _service.CriarPedidoVeiculos(dto);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            var result = _service.GetById(id);
            return Ok(result);
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var result = _service.GetAll();
            return Ok(result);
        }

        [HttpPut("{id}")]
        public IActionResult Atualizar(int id, [FromBody] PedidoVeiculosUpdateDto dto)
        {
            var result = _service.AtualizarPedidoVeiculos(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            _service.DeletarPedidoVeiculos(id);
            return NoContent();
        }
    }
}
