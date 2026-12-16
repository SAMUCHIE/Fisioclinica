using System.Configuration;
using System.Data.SqlClient;

namespace Dados
{
    public class ConexaoSql
    {
        private readonly string stringLigacao =
            ConfigurationManager.ConnectionStrings["ClinicaFisio"].ConnectionString;

        protected SqlConnection ObterLigacao()
        {
            return new SqlConnection(stringLigacao);
        }
    }
}
