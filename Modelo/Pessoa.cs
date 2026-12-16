using System;

namespace Modelo
{
    public abstract class Pessoa
    {
        private string nome;

        public string Nome
        {
            get { return nome; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("O nome é obrigatório.");
                if (value.Trim().Length < 3)
                    throw new ArgumentException("O nome deve ter pelo menos três caracteres.");
                nome = value.Trim();
            }
        }

        public string Telefone { get; set; }
        public bool Activo { get; set; }

        public abstract string ObterIdentificacao();

        public override string ToString()
        {
            return ObterIdentificacao();
        }
    }
}