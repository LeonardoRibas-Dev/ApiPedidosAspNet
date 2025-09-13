namespace ApiPedidos.Api.DTOs
{
    public class VeiculoDto
    {
        public int Id { get; set; }
        public string Marca { get; set; } = null!;
        public string Modelo { get; set; } = null!;
        public int Ano { get; set; }
        public decimal Preco { get; set; }
    }
}
