using System.ComponentModel.DataAnnotations;

namespace ApiPedidos.Domain.Entities
{
    public class Veiculos
    {
        public int Id { get; private set; }
        public string Marca { get; private set; }
        public string Modelo { get; private set; }
        public int AnoFabricacao { get; private set; }
        public decimal Preco { get; private set; }

        public Veiculos(string marca, string modelo, int anoFabricacao, decimal preco)
        {
            Validar(marca, modelo, anoFabricacao, preco);

            Marca = marca;
            Modelo = modelo;
            AnoFabricacao = anoFabricacao;
            Preco = preco;
        }

        public void Atualizar(string marca, string modelo, int anoFabricacao, decimal preco)
        {
            Validar(marca ?? Marca, modelo ?? Modelo, anoFabricacao, preco);

            Marca = marca ?? Marca;
            Modelo = modelo ?? Modelo;
            AnoFabricacao = anoFabricacao;
            Preco = preco;
        }

        private void Validar(string marca, string modelo, int anoFabricacao, decimal preco)
        {
            if (string.IsNullOrEmpty(marca) || marca.Length < 2)
                throw new ArgumentException("Marca inválida");
            if (string.IsNullOrEmpty(modelo) || modelo.Length < 2)
                throw new ArgumentException("Modelo inválido");
            if (anoFabricacao < 1886 || anoFabricacao > (DateTime.Now.Year + 1))
                throw new ArgumentException("Ano inválido");
            if (preco < 10)
                throw new ArgumentException("Preço inválido");
        }
    }

}
