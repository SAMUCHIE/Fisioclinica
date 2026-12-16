using System;
using System.Data;
using System.Data.SqlClient;
using Modelo;

namespace Dados
{
    public class PacienteDAL : ConexaoSql, IRepositorio<Paciente>
    {
        public void Inserir(Paciente paciente)
        {
            string sql = @"INSERT INTO Pacientes
                           (Nome, Telefone, DataNascimento, Endereco, DataRegisto, Activo)
                           VALUES
                           (@Nome, @Telefone, @DataNascimento, @Endereco, @DataRegisto, @Activo)";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Nome", paciente.Nome);
                comando.Parameters.AddWithValue("@Telefone", (object)paciente.Telefone ?? DBNull.Value);
                comando.Parameters.AddWithValue("@DataNascimento", (object)paciente.DataNascimento ?? DBNull.Value);
                comando.Parameters.AddWithValue("@Endereco", (object)paciente.Endereco ?? DBNull.Value);
                comando.Parameters.AddWithValue("@DataRegisto", paciente.DataRegisto);
                comando.Parameters.AddWithValue("@Activo", paciente.Activo);

                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Actualizar(Paciente paciente)
        {
            string sql = @"UPDATE Pacientes
                           SET Nome = @Nome, Telefone = @Telefone,
                               DataNascimento = @DataNascimento,
                               Endereco = @Endereco, Activo = @Activo
                           WHERE PacienteID = @PacienteID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@Nome", paciente.Nome);
                comando.Parameters.AddWithValue("@Telefone", (object)paciente.Telefone ?? DBNull.Value);
                comando.Parameters.AddWithValue("@DataNascimento", (object)paciente.DataNascimento ?? DBNull.Value);
                comando.Parameters.AddWithValue("@Endereco", (object)paciente.Endereco ?? DBNull.Value);
                comando.Parameters.AddWithValue("@Activo", paciente.Activo);
                comando.Parameters.AddWithValue("@PacienteID", paciente.PacienteID);

                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public void Eliminar(int pacienteId)
        {
            string sql = "DELETE FROM Pacientes WHERE PacienteID = @PacienteID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@PacienteID", pacienteId);
                ligacao.Open();
                comando.ExecuteNonQuery();
            }
        }

        public DataTable Listar(string procura)
        {
            string sql = @"SELECT PacienteID, Nome, Telefone, DataNascimento,
                                  Endereco, DataRegisto, Activo
                           FROM Pacientes
                           WHERE (@Procura = ''
                                  OR Nome LIKE '%' + @Procura + '%'
                                  OR Telefone LIKE '%' + @Procura + '%')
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

        public bool EstaEmUso(int pacienteId)
        {
            string sql = "SELECT COUNT(*) FROM Consultas WHERE PacienteID = @PacienteID";

            using (SqlConnection ligacao = ObterLigacao())
            using (SqlCommand comando = new SqlCommand(sql, ligacao))
            {
                comando.Parameters.AddWithValue("@PacienteID", pacienteId);
                ligacao.Open();
                return (int)comando.ExecuteScalar() > 0;
            }
        }
    }
}
