using ApiPedidos.Api.DTOs;
using ApiPedidos.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Api.Controllers
{
    [ApiController]
    [Route("api/clientes")]
    public class ClienteController : ControllerBase
    {
        private readonly IClienteAppService _service;

        public ClienteController(IClienteAppService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Criar([FromBody] ClienteCreateDto dto)
        {
            var result = _service.CriarCliente(dto);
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
        public IActionResult Atualizar(int id, [FromBody] ClienteUpdateDto dto)
        {
            var result = _service.AtualizarCliente(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            _service.DeletarCliente(id);
            return NoContent();
        }
    }
}
