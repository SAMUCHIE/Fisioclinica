using System;
using System.Data;
using System.Data.SqlClient;
using Modelo;

namespace Dados
{
    public class EspecialidadeDAL : ConexaoSql, IRepositorio<Especialidade>
    {
        public void Inserir(Especialidade especialidade)
        {
            string sql = "INSERT INTO Especialidades (Nome, Descricao) VALUES (@Nome, @Descricao)";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Nome", especialidade.Nome);
                comando.Parameters.AddWithValue("@Descricao", (object)especialidade.Descricao ?? DBNull.Value);
                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Actualizar(Especialidade especialidade)
        {
            string sql = @"UPDATE Especialidades
                           SET Nome = @Nome, Descricao = @Descricao
                           WHERE EspecialidadeID = @EspecialidadeID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Nome", especialidade.Nome);
                comando.Parameters.AddWithValue("@Descricao", (object)especialidade.Descricao ?? DBNull.Value);
                comando.Parameters.AddWithValue("@EspecialidadeID", especialidade.EspecialidadeID);
                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int especialidadeId)
        {
            string sql = "DELETE FROM Especialidades WHERE EspecialidadeID = @EspecialidadeID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@EspecialidadeID", especialidadeId);
                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public DataTable Listar(string procura)
        {
            string sql = @"SELECT EspecialidadeID, Nome, Descricao
                           FROM Especialidades
                           WHERE (@Procura = '' OR Nome LIKE '%' + @Procura + '%')
                           ORDER BY Nome";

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

        public bool EstaEmUso(int especialidadeId)
        {
            string sql = "SELECT COUNT(*) FROM Fisioterapeutas WHERE EspecialidadeID = @EspecialidadeID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@EspecialidadeID", especialidadeId);
                ligacao.Open();
                return (int)comando.ExecuteScalar() > 0;
            }
        }
    }
}