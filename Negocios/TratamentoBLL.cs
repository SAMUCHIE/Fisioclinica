using System;
using System.Data;
using Dados;
using Modelo;

namespace Negocio
{
    public class TratamentoBLL
    {
        private readonly TratamentoDAL tratamentoDAL = new TratamentoDAL();

        public void Inserir(Tratamento tratamento)
        {
            Validar(tratamento);
            tratamento.Activo = true;
            tratamentoDAL.Inserir(tratamento);
        }

        public void Actualizar(Tratamento tratamento)
        {
            if (tratamento.TratamentoID <= 0)
                throw new ArgumentException("Seleccione um tratamento da lista.");

            Validar(tratamento);
            tratamentoDAL.Actualizar(tratamento);
        }

        public void Eliminar(int tratamentoId)
        {
            if (tratamentoId <= 0)
                throw new ArgumentException("Seleccione um tratamento da lista.");

            if (tratamentoDAL.EstaEmUso(tratamentoId))
                throw new InvalidOperationException(
                    "Este tratamento já foi usado em consultas e não pode ser eliminado. " +
                    "Marque-o como inactivo.");

            tratamentoDAL.Eliminar(tratamentoId);
        }

        public DataTable Listar(string procura)
        {
            return tratamentoDAL.Listar(procura);
        }

        private void Validar(Tratamento tratamento)
        {
            if (tratamento == null || string.IsNullOrWhiteSpace(tratamento.Nome))
                throw new ArgumentException("O nome do tratamento é obrigatório.");

            if (tratamento.DuracaoMinutos <= 0)
                throw new ArgumentException("A duração deve ser maior que zero.");

            if (tratamento.Preco <= 0)
                throw new ArgumentException("O preço deve ser maior que zero.");
        }
    }
}