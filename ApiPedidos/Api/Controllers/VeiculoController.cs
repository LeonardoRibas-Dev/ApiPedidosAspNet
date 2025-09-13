using ApiPedidos.Api.DTOs;
using ApiPedidos.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ApiPedidos.Api.Controllers
{
    [ApiController]
    [Route("api/veiculos")]
    public class VeiculoController : ControllerBase
    {
        private readonly IVeiculoAppService _service;

        public VeiculoController(IVeiculoAppService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult Criar([FromBody] VeiculoCreateDto dto)
        {
            var result = _service.CriarVeiculo(dto);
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
        public IActionResult Atualizar(int id, [FromBody] VeiculoUpdateDto dto)
        {
            var result = _service.AtualizarVeiculo(id, dto);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public IActionResult Deletar(int id)
        {
            _service.DeletarVeiculo(id);
            return NoContent();
        }
    }
}
