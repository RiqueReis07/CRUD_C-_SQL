using System;
using System.Data;
using System.Data.SqlClient;
using projetoIndex;

namespace projetoIndex
{
    public class Db_produto
    {
        public int Cd_Produto { get; set; }
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Cd_Categoria { get; set; }

        public DataTable Listar()
        {
            const string sql = @"SELECT p.Cd_Produto, p.Nome, p.Preco, p.Cd_Categoria,
                c.Nome AS Categoria FROM dbo.Produto p
                INNER JOIN dbo.Categoria c ON c.Cd_Categoria = p.Cd_Categoria ORDER BY p.Nome;";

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
            const string sql = "SELECT Cd_Produto, Nome, Preco, Cd_Categoria FROM dbo.Produto WHERE Cd_Produto = @Id;";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = id;
                conn.Open();

                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    if (!leitor.Read()) return false;
                    Cd_Produto = Convert.ToInt32(leitor["Cd_Produto"]);
                    Nome = leitor["Nome"].ToString();
                    Preco = Convert.ToDecimal(leitor["Preco"]);
                    Cd_Categoria = Convert.ToInt32(leitor["Cd_Categoria"]);
                    return true;
                }
            }
        }

        public bool Incluir()
        {
            const string sql = "INSERT INTO dbo.Produto (Nome, Preco, Cd_Categoria) VALUES (@Nome, @Preco, @Cd_Categoria); SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                AdicionarParametros(comando);
                conn.Open();
                object resultado = comando.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value) return false;
                Cd_Produto = Convert.ToInt32(resultado);
                return Cd_Produto > 0;
            }
        }

        public bool Alterar()
        {
            const string sql = "UPDATE dbo.Produto SET Nome = @Nome, Preco = @Preco, Cd_Categoria = @Cd_Categoria WHERE Cd_Produto = @Id;";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                AdicionarParametros(comando);
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = Cd_Produto;
                conn.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        public bool Excluir()
        {
            const string sql = "DELETE FROM dbo.Produto WHERE Cd_Produto = @Id;";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                comando.Parameters.Add("@Id", SqlDbType.Int).Value = Cd_Produto;
                conn.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        private void AdicionarParametros(SqlCommand comando)
        {
            comando.Parameters.Add("@Nome", SqlDbType.NVarChar, 120).Value = (Nome ?? string.Empty).Trim();

            SqlParameter preco = comando.Parameters.Add("@Preco", SqlDbType.Decimal);
            preco.Precision = 12;
            preco.Scale = 2;
            preco.Value = Preco;

            comando.Parameters.Add("@Cd_Categoria", SqlDbType.Int).Value = Cd_Categoria;
        }
    }
}