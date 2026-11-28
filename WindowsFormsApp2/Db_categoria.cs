using System;
using System.Data;
using System.Data.SqlClient;
using projetoIndex;

namespace projetoIndex
{
    public class Db_categoria
    {
        public int Cd_Categoria { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Descricao { get; set; } = string.Empty;

        public DataTable Listar()
        {
            const string sql = "SELECT Cd_Categoria, Nome, Descricao FROM dbo.Categoria ORDER BY Nome;";
            DataTable tabela = new DataTable();

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, conn))
            {
                adaptador.Fill(tabela);
            }

            return tabela;
        }

        public bool Consultar(int id)
        {
            const string sql = "SELECT Cd_Categoria, Nome, Descricao FROM dbo.Categoria WHERE Cd_Categoria = @Id;";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conn.Open();

                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    if (!leitor.Read())
                        return false;

                    Cd_Categoria = Convert.ToInt32(leitor["Cd_Categoria"]);
                    Nome = leitor["Nome"].ToString();
                    Descricao = leitor["Descricao"] == DBNull.Value ? string.Empty : leitor["Descricao"].ToString();
                    return true;
                }
            }
        }

        public bool Incluir()
        {
            const string sql = "INSERT INTO dbo.Categoria (Nome, Descricao) VALUES (@Nome, @Descricao); SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                AdicionarParametros(comando);
                conn.Open();

                object resultado = comando.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value)
                    return false;

                Cd_Categoria = Convert.ToInt32(resultado);
                return Cd_Categoria > 0;
            }
        }

        public bool Alterar()
        {
            const string sql = "UPDATE dbo.Categoria SET Nome = @Nome, Descricao = @Descricao WHERE Cd_Categoria = @Id;";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                AdicionarParametros(comando);
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = Cd_Categoria;
                conn.Open();

                return comando.ExecuteNonQuery() > 0;
            }
        }

        public bool Excluir()
        {
            const string sql = "DELETE FROM dbo.Categoria WHERE Cd_Categoria = @Id;";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = Cd_Categoria;
                conn.Open();

                return comando.ExecuteNonQuery() > 0;
            }
        }

        private void AdicionarParametros(SqlCommand comando)
        {
            comando.Parameters.Add("@Nome", SqlDbType.NVarChar, 80).Value = (Nome ?? string.Empty).Trim();

            string descricao = (Descricao ?? string.Empty).Trim();
            comando.Parameters.Add("@Descricao", SqlDbType.NVarChar, 250).Value = descricao.Length == 0 ? (object)DBNull.Value : descricao;
        }
    }
}
