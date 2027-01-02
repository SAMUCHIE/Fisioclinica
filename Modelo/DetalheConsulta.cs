using System;

namespace Modelo
{
    public class DetalheConsulta
    {
        private int sessoesPrevistas;

        public int DetalheID { get; set; }
        public int ConsultaID { get; set; }
        public int TratamentoID { get; set; }
        public string NomeTratamento { get; set; }
        public int SessoesRealizadas { get; set; }
        public decimal PrecoUnitario { get; set; }

        public int SessoesPrevistas
        {
            get { return sessoesPrevistas; }
            set
            {
                if (value <= 0)
                    throw new ArgumentException("As sessões previstas devem ser maior que zero.");
                sessoesPrevistas = value;
            }
        }

        public decimal Subtotal
        {
            get { return SessoesPrevistas * PrecoUnitario; }
        }
    }
}