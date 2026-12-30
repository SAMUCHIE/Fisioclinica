using System;

namespace Modelo
{
    public class Tratamento
    {
        private decimal preco;

        public int TratamentoID { get; set; }
        public string Nome { get; set; }
        public string Descricao { get; set; }
        public int DuracaoMinutos { get; set; }
        public bool Activo { get; set; }

        public decimal Preco
        {
            get { return preco; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("O preço não pode ser negativo.");
                preco = value;
            }
        }
    }
}