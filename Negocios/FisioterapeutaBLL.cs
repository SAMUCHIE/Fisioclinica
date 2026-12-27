using System;
using System.Data;
using Dados;
using Modelo;

namespace Negocio
{
    public class FisioterapeutaBLL
    {
        private readonly FisioterapeutaDAL fisioterapeutaDAL = new FisioterapeutaDAL();

        public void Inserir(Fisioterapeuta fisio)
        {
            Validar(fisio);
            fisio.Activo = true;
            fisioterapeutaDAL.Inserir(fisio);
        }

        public void Actualizar(Fisioterapeuta fisio)
        {
            if (fisio.FisioterapeutaID <= 0)
                throw new ArgumentException("Seleccione um fisioterapeuta da lista.");

            Validar(fisio);
            fisioterapeutaDAL.Actualizar(fisio);
        }

        public void Eliminar(int fisioterapeutaId)
        {
            if (fisioterapeutaId <= 0)
                throw new ArgumentException("Seleccione um fisioterapeuta da lista.");

            if (fisioterapeutaDAL.EstaEmUso(fisioterapeutaId))
                throw new InvalidOperationException(
                    "Este fisioterapeuta tem consultas registadas e não pode ser eliminado. " +
                    "Marque-o como inactivo.");

            fisioterapeutaDAL.Eliminar(fisioterapeutaId);
        }

        public DataTable Listar(string procura)
        {
            return fisioterapeutaDAL.Listar(procura);
        }

        private void Validar(Fisioterapeuta fisio)
        {
            if (fisio == null)
                throw new ArgumentException("Os dados do fisioterapeuta não foram preenchidos.");

            if (fisio.EspecialidadeID <= 0)
                throw new ArgumentException("Seleccione uma especialidade.");

            if (!string.IsNullOrWhiteSpace(fisio.Telefone))
            {
                string telefone = fisio.Telefone.Trim();

                foreach (char c in telefone)
                {
                    if (!char.IsDigit(c))
                        throw new ArgumentException("O telefone só pode ter números.");
                }

                if (telefone.Length != 9)
                    throw new ArgumentException("O telefone deve ter 9 dígitos.");
            }
        }
    }
}