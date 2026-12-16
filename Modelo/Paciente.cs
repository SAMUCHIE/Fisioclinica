using System;

namespace Modelo
{
    public class Paciente : Pessoa
    {
        public int PacienteID { get; set; }
        public DateTime? DataNascimento { get; set; }
        public string Endereco { get; set; }
        public DateTime DataRegisto { get; set; }

        public override string ObterIdentificacao()
        {
            return "Paciente: " + Nome;
        }
    }
}