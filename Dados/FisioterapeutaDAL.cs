using System;
using System.Data;
using System.Data.SqlClient;
using Modelo;

namespace Dados
{
    public class FisioterapeutaDAL : ConexaoSql, IRepositorio<Fisioterapeuta>
    {
        public void Inserir(Fisioterapeuta fisio)
        {
            string sql = @"INSERT INTO Fisioterapeutas (Nome, Telefone, EspecialidadeID, Activo)
                           VALUES (@Nome, @Telefone, @EspecialidadeID, @Activo)";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Nome", fisio.Nome);
                comando.Parameters.AddWithValue("@Telefone", (object)fisio.Telefone ?? DBNull.Value);
                comando.Parameters.AddWithValue("@EspecialidadeID", fisio.EspecialidadeID);
                comando.Parameters.AddWithValue("@Activo", fisio.Activo);

                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Actualizar(Fisioterapeuta fisio)
        {
            string sql = @"UPDATE Fisioterapeutas
                           SET Nome = @Nome, Telefone = @Telefone,
                               EspecialidadeID = @EspecialidadeID, Activo = @Activo
                           WHERE FisioterapeutaID = @FisioterapeutaID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Nome", fisio.Nome);
                comando.Parameters.AddWithValue("@Telefone", (object)fisio.Telefone ?? DBNull.Value);
                comando.Parameters.AddWithValue("@EspecialidadeID", fisio.EspecialidadeID);
                comando.Parameters.AddWithValue("@Activo", fisio.Activo);
                comando.Parameters.AddWithValue("@FisioterapeutaID", fisio.FisioterapeutaID);

                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int fisioterapeutaId)
        {
            string sql = "DELETE FROM Fisioterapeutas WHERE FisioterapeutaID = @FisioterapeutaID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@FisioterapeutaID", fisioterapeutaId);
                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public DataTable Listar(string procura)
        {
            string sql = @"SELECT f.FisioterapeutaID, f.Nome, f.Telefone,
                                  f.EspecialidadeID, e.Nome AS Especialidade, f.Activo
                           FROM Fisioterapeutas f
                           INNER JOIN Especialidades e ON e.EspecialidadeID = f.EspecialidadeID
                           WHERE (@Procura = ''
                                  OR f.Nome LIKE '%' + @Procura + '%'
                                  OR e.Nome LIKE '%' + @Procura + '%')
                           ORDER BY f.Nome";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Procura", procura ?? "");
                SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                DataTable tabela = new DataTable();
                adaptador.Fill(tabela);
                return tabela;
            }
        }

        public bool EstaEmUso(int fisioterapeutaId)
        {
            string sql = "SELECT COUNT(*) FROM Consultas WHERE FisioterapeutaID = @FisioterapeutaID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@FisioterapeutaID", fisioterapeutaId);
                ligacao.Open();
                return (int)comando.ExecuteScalar() > 0;
            }
        }
    }
}