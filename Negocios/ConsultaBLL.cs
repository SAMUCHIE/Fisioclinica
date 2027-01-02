using System;
using System.Collections.Generic;
using System.Data;
using Dados;
using Modelo;

namespace Negocio
{
    public class ConsultaBLL
    {
        private readonly ConsultaDAL consultaDAL = new ConsultaDAL();

        public void Registar(Consulta consulta)
        {
            if (consulta == null)
                throw new ArgumentException("Os dados da consulta não foram preenchidos.");

            if (consulta.PacienteID <= 0)
                throw new ArgumentException("Seleccione o paciente.");

            if (consulta.FisioterapeutaID <= 0)
                throw new ArgumentException("Seleccione o fisioterapeuta.");

            if (consulta.Detalhes.Count == 0)
                throw new ArgumentException("Adicione pelo menos um tratamento à consulta.");

            consulta.Estado = "Aberta";
            consultaDAL.Inserir(consulta);
        }

        public void ValidarLinha(DetalheConsulta linha, IEnumerable<DetalheConsulta> existentes)
        {
            if (linha == null || linha.TratamentoID <= 0)
                throw new ArgumentException("Seleccione um tratamento.");

            if (linha.SessoesPrevistas <= 0)
                throw new ArgumentException("As sessões devem ser maior que zero.");

            foreach (DetalheConsulta existente in existentes)
            {
                if (existente.TratamentoID == linha.TratamentoID)
                    throw new ArgumentException("Este tratamento já foi adicionado à consulta.");
            }
        }

        public decimal CalcularTotal(IEnumerable<DetalheConsulta> detalhes)
        {
            decimal total = 0;
            foreach (DetalheConsulta detalhe in detalhes)
                total += detalhe.Subtotal;
            return total;
        }

        public DataTable Listar(string procura)
        {
            return consultaDAL.Listar(procura);
        }
    }
}