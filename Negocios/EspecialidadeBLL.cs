using System;
using System.Data;
using Dados;
using Modelo;

namespace Negocio
{
    public class EspecialidadeBLL
    {
        private readonly EspecialidadeDAL especialidadeDAL = new EspecialidadeDAL();

        public void Inserir(Especialidade especialidade)
        {
            Validar(especialidade);
            especialidadeDAL.Inserir(especialidade);
        }

        public void Actualizar(Especialidade especialidade)
        {
            if (especialidade.EspecialidadeID <= 0)
                throw new ArgumentException("Seleccione uma especialidade da lista.");

            Validar(especialidade);
            especialidadeDAL.Actualizar(especialidade);
        }

        public void Eliminar(int especialidadeId)
        {
            if (especialidadeId <= 0)
                throw new ArgumentException("Seleccione uma especialidade da lista.");

            if (especialidadeDAL.EstaEmUso(especialidadeId))
                throw new InvalidOperationException(
                    "Esta especialidade está associada a fisioterapeutas e não pode ser eliminada.");

            especialidadeDAL.Eliminar(especialidadeId);
        }

        public DataTable Listar(string procura)
        {
            return especialidadeDAL.Listar(procura);
        }

        private void Validar(Especialidade especialidade)
        {
            if (especialidade == null || string.IsNullOrWhiteSpace(especialidade.Nome))
                throw new ArgumentException("O nome da especialidade é obrigatório.");
        }
    }
}