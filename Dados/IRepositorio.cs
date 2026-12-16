using System.Data;

namespace Dados
{
    public interface IRepositorio<T>
    {
        void Inserir(T entidade);
        void Actualizar(T entidade);
        void Eliminar(int id);
        DataTable Listar(string procura);
    }
}