namespace ApiPedidos.Api.DTOs
{
    public class ClienteCreateDto
    {
        public string Nome { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Telefone { get; set; } = null!;
        public DateTime DataNascimento { get; set; }
    }
}
