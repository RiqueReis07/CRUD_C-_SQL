using System;
using System.Data;
using System.Data.SqlClient;
using projetoIndex;

namespace projetoIndex
{
    public class Db_loja
    {
        public int Cd_Cliente { get; set; }
        public string Nome { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Telefone { get; set; } = string.Empty;
        public string CPF { get; set; } = string.Empty;
        public string RG { get; set; } = string.Empty;
        public string UfRg { get; set; } = string.Empty;
        public string CEP { get; set; } = string.Empty;
        public string Bairro { get; set; } = string.Empty;
        public string Rua { get; set; } = string.Empty;
        public string Numero { get; set; } = string.Empty;
        public string Complemento { get; set; } = string.Empty;
        public string Cidade { get; set; } = string.Empty;
        public string UF { get; set; } = string.Empty;
        public string Status { get; set; } = "Ativo";
        public decimal LimiteCredito { get; set; }

        public DataTable Listar()
        {
            const string sql = "SELECT Cd_Cliente, Nome, Email, Telefone, Status FROM dbo.Cliente ORDER BY Nome;";
            DataTable tabela = new DataTable();
            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlDataAdapter adaptador = new SqlDataAdapter(sql, conn))
            {
                adaptador.Fill(tabela);
            }
            return tabela;
        }

        public bool Incluir()
        {
            const string sql = @"INSERT INTO dbo.Cliente
                (Nome, Email, Telefone, CPF, RG, UfRg, CEP, Bairro, Rua, Numero, Complemento, Cidade, UF, Status, LimiteCredito)
                VALUES (@Nome, @Email, @Telefone, @CPF, @RG, @UfRg, @CEP, @Bairro, @Rua, @Numero, @Complemento, @Cidade, @UF, @Status, @LimiteCredito);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                AdicionarParametros(comando);
                conn.Open();
                object resultado = comando.ExecuteScalar();
                if (resultado == null || resultado == DBNull.Value) return false;
                Cd_Cliente = Convert.ToInt32(resultado);
                return Cd_Cliente > 0;
            }
        }

        public bool Consultar(int idCliente)
        {
            const string sql = @"SELECT Cd_Cliente, Nome, Email, Telefone, CPF, RG, UfRg, CEP, Bairro, Rua, Numero, Complemento, Cidade, UF, Status, LimiteCredito 
                                 FROM dbo.Cliente WHERE Cd_Cliente = @Cd_Cliente;";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                comando.Parameters.Add("@Cd_Cliente", SqlDbType.Int).Value = idCliente;
                conn.Open();
                using (SqlDataReader leitor = comando.ExecuteReader())
                {
                    if (!leitor.Read()) return false;
                    Cd_Cliente = Convert.ToInt32(leitor["Cd_Cliente"]);
                    Nome = Texto(leitor, "Nome");
                    Email = Texto(leitor, "Email");
                    Telefone = Texto(leitor, "Telefone");
                    CPF = Texto(leitor, "CPF");
                    RG = Texto(leitor, "RG");
                    UfRg = Texto(leitor, "UfRg");
                    CEP = Texto(leitor, "CEP");
                    Bairro = Texto(leitor, "Bairro");
                    Rua = Texto(leitor, "Rua");
                    Numero = Texto(leitor, "Numero");
                    Complemento = Texto(leitor, "Complemento");
                    Cidade = Texto(leitor, "Cidade");
                    UF = Texto(leitor, "UF");
                    Status = Texto(leitor, "Status");
                    LimiteCredito = leitor["LimiteCredito"] == DBNull.Value ? 0m : Convert.ToDecimal(leitor["LimiteCredito"]);
                    return true;
                }
            }
        }

        public bool Alterar()
        {
            const string sql = @"UPDATE dbo.Cliente SET Nome=@Nome, Email=@Email, Telefone=@Telefone, CPF=@CPF, RG=@RG,
                UfRg=@UfRg, CEP=@CEP, Bairro=@Bairro, Rua=@Rua, Numero=@Numero, Complemento=@Complemento,
                Cidade=@Cidade, UF=@UF, Status=@Status, LimiteCredito=@LimiteCredito WHERE Cd_Cliente=@Cd_Cliente;";

            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                AdicionarParametros(comando);
                comando.Parameters.Add("@Cd_Cliente", SqlDbType.Int).Value = Cd_Cliente;
                conn.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        public bool Excluir()
        {
            const string sql = "DELETE FROM dbo.Cliente WHERE Cd_Cliente = @Cd_Cliente;";
            using (SqlConnection conn = Conexao.CriarConexao())
            using (SqlCommand comando = new SqlCommand(sql, conn))
            {
                comando.Parameters.Add("@Cd_Cliente", SqlDbType.Int).Value = Cd_Cliente;
                conn.Open();
                return comando.ExecuteNonQuery() > 0;
            }
        }

        private void AdicionarParametros(SqlCommand comando)
        {
            AdicionarTexto(comando, "@Nome", 50, Nome, false);
            AdicionarTexto(comando, "@Email", 100, Email, false);
            AdicionarTexto(comando, "@Telefone", 20, Telefone, true);
            AdicionarTexto(comando, "@CPF", 14, CPF, true);
            AdicionarTexto(comando, "@RG", 20, RG, true);
            AdicionarTexto(comando, "@UfRg", 2, UfRg, true);
            AdicionarTexto(comando, "@CEP", 9, CEP, true);
            AdicionarTexto(comando, "@Bairro", 80, Bairro, true);
            AdicionarTexto(comando, "@Rua", 120, Rua, true);
            AdicionarTexto(comando, "@Numero", 20, Numero, true);
            AdicionarTexto(comando, "@Complemento", 80, Complemento, true);
            AdicionarTexto(comando, "@Cidade", 80, Cidade, true);
            AdicionarTexto(comando, "@UF", 2, UF, true);
            AdicionarTexto(comando, "@Status", 20, Status, false);

            comando.Parameters.Add("@LimiteCredito", SqlDbType.Decimal).Value = LimiteCredito;
            comando.Parameters["@LimiteCredito"].Precision = 12;
            comando.Parameters["@LimiteCredito"].Scale = 2;
        }

        private static void AdicionarTexto(SqlCommand comando, string nome, int tamanho, string valor, bool aceitaNulo)
        {
            SqlParameter parametro = comando.Parameters.Add(nome, SqlDbType.NVarChar, tamanho);
            string texto = (valor ?? string.Empty).Trim();
            parametro.Value = aceitaNulo && texto.Length == 0 ? (object)DBNull.Value : texto;
        }

        private static string Texto(SqlDataReader leitor, string coluna)
        {
            return leitor[coluna] == DBNull.Value ? string.Empty : Convert.ToString(leitor[coluna]);
        }
    }
}