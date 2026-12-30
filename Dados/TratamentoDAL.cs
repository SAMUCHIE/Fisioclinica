using System;
using System.Data;
using System.Data.SqlClient;
using Modelo;

namespace Dados
{
    public class TratamentoDAL : ConexaoSql, IRepositorio<Tratamento>
    {
        private void AdicionarPreco(SqlCommand comando, decimal valor)
        {
            SqlParameter parametro = comando.Parameters.Add("@Preco", SqlDbType.Decimal);
            parametro.Precision = 18;
            parametro.Scale = 2;
            parametro.Value = valor;
        }

        public void Inserir(Tratamento tratamento)
        {
            string sql = @"INSERT INTO Tratamentos (Nome, Descricao, DuracaoMinutos, Preco, Activo)
                           VALUES (@Nome, @Descricao, @DuracaoMinutos, @Preco, @Activo)";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Nome", tratamento.Nome);
                comando.Parameters.AddWithValue("@Descricao", (object)tratamento.Descricao ?? DBNull.Value);
                comando.Parameters.AddWithValue("@DuracaoMinutos", tratamento.DuracaoMinutos);
                AdicionarPreco(comando, tratamento.Preco);
                comando.Parameters.AddWithValue("@Activo", tratamento.Activo);

                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Actualizar(Tratamento tratamento)
        {
            string sql = @"UPDATE Tratamentos
                           SET Nome = @Nome, Descricao = @Descricao,
                               DuracaoMinutos = @DuracaoMinutos, Preco = @Preco,
                               Activo = @Activo
                           WHERE TratamentoID = @TratamentoID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Nome", tratamento.Nome);
                comando.Parameters.AddWithValue("@Descricao", (object)tratamento.Descricao ?? DBNull.Value);
                comando.Parameters.AddWithValue("@DuracaoMinutos", tratamento.DuracaoMinutos);
                AdicionarPreco(comando, tratamento.Preco);
                comando.Parameters.AddWithValue("@Activo", tratamento.Activo);
                comando.Parameters.AddWithValue("@TratamentoID", tratamento.TratamentoID);

                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int tratamentoId)
        {
            string sql = "DELETE FROM Tratamentos WHERE TratamentoID = @TratamentoID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@TratamentoID", tratamentoId);
                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public DataTable Listar(string procura)
        {
            string sql = @"SELECT TratamentoID, Nome, Descricao, DuracaoMinutos, Preco, Activo
                           FROM Tratamentos
                           WHERE (@Procura = ''
                                  OR Nome LIKE '%' + @Procura + '%'
                                  OR Descricao LIKE '%' + @Procura + '%')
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

        public bool EstaEmUso(int tratamentoId)
        {
            string sql = "SELECT COUNT(*) FROM DetalhesConsulta WHERE TratamentoID = @TratamentoID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@TratamentoID", tratamentoId);
                ligacao.Open();
                return (int)comando.ExecuteScalar() > 0;
            }
        }
    }
}