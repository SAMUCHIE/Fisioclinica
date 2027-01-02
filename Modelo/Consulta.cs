using System;
using System.Collections.Generic;

namespace Modelo
{
    public class Consulta
    {
        public int ConsultaID { get; set; }
        public int PacienteID { get; set; }
        public int FisioterapeutaID { get; set; }
        public DateTime DataConsulta { get; set; }
        public string Diagnostico { get; set; }
        public string Estado { get; set; }
        public DateTime DataRegisto { get; set; }

        public List<DetalheConsulta> Detalhes { get; } = new List<DetalheConsulta>();
    }
}