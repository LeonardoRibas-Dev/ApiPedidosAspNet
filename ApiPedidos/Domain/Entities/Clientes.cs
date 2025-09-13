namespace ApiPedidos.Domain.Entities
{
    public class Clientes
    {

            public int Id { get; private set; }
            public string Nome { get; private set; }
            public string Email { get; private set; }
            public string Telefone { get; private set; }
            public DateTime DataNascimento { get; private set; }

        public Clientes (string nome, string email, string telefone, DateTime dataNascimento)
        {
            Nome = nome;
            Email = email ?? throw new ArgumentNullException(nameof(email));
            Telefone = telefone ?? throw new ArgumentNullException(nameof(telefone));
            DataNascimento = dataNascimento;
        }

        public void Atualizar(string nome, string email, string telefone)
        {
            Nome = nome ?? Nome;
            Email = email ?? Email;
            Telefone = telefone ?? Telefone;
        }

        private void Validar(string nome, string email, string telefone)
        {
            if (!string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("Nome inválido");
            if (string.IsNullOrEmpty(nome) || nome.Length < 3)
                throw new ArgumentException("Nome inválido");
            if (string.IsNullOrEmpty(email) || email.Length < 3 || !email.Contains("@"))
                throw new ArgumentException("E-mail inválido");
            if (telefone.Length > 20 || telefone.Length < 5)
                throw new ArgumentException("Telefone precisa ter entre 5 e 20 caracteres");
        }
    }

}
