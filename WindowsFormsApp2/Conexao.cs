using System.Configuration;
using System.Data.SqlClient;

namespace projetoIndex
{
    public static class Conexao
    {
        private const string ConexaoPadrao = "Data Source=.\\SQLEXPRESS;Initial Catalog=db_loja;Integrated Security=True;TrustServerCertificate=True;";
        public static SqlConnection CriarConexao()
        {
            ConnectionStringSettings configuracao = ConfigurationManager.ConnectionStrings["db_loja"];
            string stringConexao = configuracao == null ? ConexaoPadrao : configuracao.ConnectionString;
            return new SqlConnection(stringConexao);
        }
    }
}