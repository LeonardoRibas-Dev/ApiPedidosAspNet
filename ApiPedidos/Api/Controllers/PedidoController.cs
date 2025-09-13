using ApiPedidos.Api.DTOs;
using ApiPedidos.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Api.Controllers
{
    [ApiController]
    [Route("api/pedidos")]
    public class PedidoController : ControllerBase
    {
        private readonly IPedidoAppService _service;

        public PedidoController(IPedidoAppService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Criar([FromBody] PedidoCreateDto dto)
        {
            var result = _service.CriarPedido(dto);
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
        public IActionResult Atualizar(int id, [FromBody] PedidoUpdateDto dto)
        {
            var result = _service.AtualizarPedido(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            _service.DeletarPedido(id);
            return NoContent();
        }
    }
}
