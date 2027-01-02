using System;
using System.Data;
using System.Data.SqlClient;
using Modelo;

namespace Dados
{
    public class ConsultaDAL : ConexaoSql, IRepositorio<Consulta>
    {
        private void AdicionarPreco(SqlCommand comando, string nome, decimal valor)
        {
            SqlParameter parametro = comando.Parameters.Add(nome, SqlDbType.Decimal);
            parametro.Precision = 18;
            parametro.Scale = 2;
            parametro.Value = valor;
        }

        public void Inserir(Consulta consulta)
        {
            using (SqlConnection ligacao = ObterLigacao())
            {
                ligacao.Open();
                SqlTransaction transaccao = ligacao.BeginTransaction();

                try
                {
                    string sqlCabecalho = @"INSERT INTO Consultas
                                            (PacienteID, FisioterapeutaID, DataConsulta, Diagnostico, Estado)
                                            VALUES
                                            (@PacienteID, @FisioterapeutaID, @DataConsulta, @Diagnostico, @Estado);
                                            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                    int consultaId;
                    using (SqlCommand comando = new SqlCommand(sqlCabecalho, ligacao, transaccao))
                    {
                        comando.Parameters.AddWithValue("@PacienteID", consulta.PacienteID);
                        comando.Parameters.AddWithValue("@FisioterapeutaID", consulta.FisioterapeutaID);
                        comando.Parameters.AddWithValue("@DataConsulta", consulta.DataConsulta);
                        comando.Parameters.AddWithValue("@Diagnostico", (object)consulta.Diagnostico ?? DBNull.Value);
                        comando.Parameters.AddWithValue("@Estado", consulta.Estado);
                        consultaId = (int)comando.ExecuteScalar();
                    }

                    foreach (DetalheConsulta detalhe in consulta.Detalhes)
                    {
                        string sqlDetalhe = @"INSERT INTO DetalhesConsulta
                                              (ConsultaID, TratamentoID, SessoesPrevistas, SessoesRealizadas, PrecoUnitario)
                                              VALUES
                                              (@ConsultaID, @TratamentoID, @SessoesPrevistas, 0, @PrecoUnitario)";

                        using (SqlCommand comando = new SqlCommand(sqlDetalhe, ligacao, transaccao))
                        {
                            comando.Parameters.AddWithValue("@ConsultaID", consultaId);
                            comando.Parameters.AddWithValue("@TratamentoID", detalhe.TratamentoID);
                            comando.Parameters.AddWithValue("@SessoesPrevistas", detalhe.SessoesPrevistas);
                            AdicionarPreco(comando, "@PrecoUnitario", detalhe.PrecoUnitario);
                            comando.ExecuteNonQuery();
                        }
                    }

                    transaccao.Commit();
                    consulta.ConsultaID = consultaId;
                }
                catch
                {
                    transaccao.Rollback();
                    throw;
                }
            }
        }

        public void Actualizar(Consulta consulta)
        {
            string sql = @"UPDATE Consultas
                           SET Diagnostico = @Diagnostico, Estado = @Estado
                           WHERE ConsultaID = @ConsultaID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Diagnostico", (object)consulta.Diagnostico ?? DBNull.Value);
                comando.Parameters.AddWithValue("@Estado", consulta.Estado);
                comando.Parameters.AddWithValue("@ConsultaID", consulta.ConsultaID);
                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int consultaId)
        {
            using (SqlConnection ligacao = ObterLigacao())
            {
                ligacao.Open();
                SqlTransaction transaccao = ligacao.BeginTransaction();

                try
                {
                    using (SqlCommand comando = new SqlCommand(
                        "DELETE FROM DetalhesConsulta WHERE ConsultaID = @ConsultaID", ligacao, transaccao))
                    {
                        comando.Parameters.AddWithValue("@ConsultaID", consultaId);
                        comando.ExecuteNonQuery();
                    }

                    using (SqlCommand comando = new SqlCommand(
                        "DELETE FROM Consultas WHERE ConsultaID = @ConsultaID", ligacao, transaccao))
                    {
                        comando.Parameters.AddWithValue("@ConsultaID", consultaId);
                        comando.ExecuteNonQuery();
                    }

                    transaccao.Commit();
                }
                catch
                {
                    transaccao.Rollback();
                    throw;
                }
            }
        }

        public DataTable Listar(string procura)
        {
            string sql = @"SELECT c.ConsultaID, p.Nome AS Paciente, f.Nome AS Fisioterapeuta,
                                  c.DataConsulta, c.Estado,
                                  ISNULL(SUM(d.SessoesPrevistas * d.PrecoUnitario), 0) AS Total
                           FROM Consultas c
                           INNER JOIN Pacientes p ON p.PacienteID = c.PacienteID
                           INNER JOIN Fisioterapeutas f ON f.FisioterapeutaID = c.FisioterapeutaID
                           LEFT JOIN DetalhesConsulta d ON d.ConsultaID = c.ConsultaID
                           WHERE (@Procura = ''
                                  OR p.Nome LIKE '%' + @Procura + '%'
                                  OR f.Nome LIKE '%' + @Procura + '%')
                           GROUP BY c.ConsultaID, p.Nome, f.Nome, c.DataConsulta, c.Estado
                           ORDER BY c.DataConsulta DESC, c.ConsultaID DESC";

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
    }
}