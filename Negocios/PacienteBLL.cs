using System;
using System.Data;
using Dados;
using Modelo;

namespace Negocio
{
    public class PacienteBLL
    {
        private readonly PacienteDAL pacienteDAL = new PacienteDAL();

        public void Inserir(Paciente paciente)
        {
            Validar(paciente);
            paciente.DataRegisto = DateTime.Now;
            paciente.Activo = true;
            pacienteDAL.Inserir(paciente);
        }

        public void Actualizar(Paciente paciente)
        {
            if (paciente.PacienteID <= 0)
                throw new ArgumentException("Seleccione um paciente da lista.");

            Validar(paciente);
            pacienteDAL.Actualizar(paciente);
        }

        public void Eliminar(int pacienteId)
        {
            if (pacienteId <= 0)
                throw new ArgumentException("Seleccione um paciente da lista.");

            if (pacienteDAL.EstaEmUso(pacienteId))
                throw new InvalidOperationException(
                    "Este paciente tem consultas registadas e não pode ser eliminado. " +
                    "Marque-o como inactivo.");

            pacienteDAL.Eliminar(pacienteId);
        }

        public DataTable Listar(string procura)
        {
            return pacienteDAL.Listar(procura);
        }

        private void Validar(Paciente paciente)
        {
            if (paciente == null)
                throw new ArgumentException("Os dados do paciente não foram preenchidos.");

            if (string.IsNullOrWhiteSpace(paciente.Nome))
                throw new ArgumentException("O nome do paciente é obrigatório.");

            if (!string.IsNullOrWhiteSpace(paciente.Telefone))
            {
                string telefone = paciente.Telefone.Trim();

                foreach (char c in telefone)
                {
                    if (!char.IsDigit(c))
                        throw new ArgumentException("O telefone só pode ter números.");
                }

                if (telefone.Length != 9)
                    throw new ArgumentException("O telefone deve ter 9 dígitos.");
            }

            if (paciente.DataNascimento.HasValue && paciente.DataNascimento.Value.Date > DateTime.Today)
                throw new ArgumentException("A data de nascimento não pode ser no futuro.");
        }
    }
}