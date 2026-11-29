using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using projetoIndex;

namespace projetoIndex
{
    public class ItemVendaModelo
    {
        public int Cd_Produto { get; set; }
        public string NomeProduto { get; set; } = string.Empty;
        public int Quantidade { get; set; }
        public decimal PrecoUnitario { get; set; }
        public decimal Subtotal => Quantidade * PrecoUnitario;
    }

    public class Db_venda
    {
        public int Cd_Venda { get; set; }
        public DateTime DataVenda { get; set; } = DateTime.Now;
        public int Cd_Cliente { get; set; }
        public decimal TotalVenda { get; set; }
        public List<ItemVendaModelo> Itens { get; set; } = new List<ItemVendaModelo>();

        public bool Incluir()
        {
            const string sqlVenda = @"INSERT INTO dbo.Venda (DataVenda, Cd_Cliente, TotalVenda)
                                      VALUES (@DataVenda, @Cd_Cliente, @TotalVenda);
                                      SELECT CAST(SCOPE_IDENTITY() AS int);";

            const string sqlItem = @"INSERT INTO dbo.ItemVenda (Cd_Venda, Cd_Produto, Quantidade, PrecoUnitario, Subtotal)
                                     VALUES (@Cd_Venda, @Cd_Produto, @Quantidade, @PrecoUnitario, @Subtotal);";

            using (SqlConnection conn = Conexao.CriarConexao())
            {
                conn.Open();
                using (SqlTransaction transacao = conn.BeginTransaction())
                {
                    try
                    {
                        using (SqlCommand cmdVenda = new SqlCommand(sqlVenda, conn, transacao))
                        {
                            cmdVenda.Parameters.Add("@DataVenda", SqlDbType.DateTime).Value = DataVenda;
                            cmdVenda.Parameters.Add("@Cd_Cliente", SqlDbType.Int).Value = Cd_Cliente;

                            SqlParameter pTotal = cmdVenda.Parameters.Add("@TotalVenda", SqlDbType.Decimal);
                            pTotal.Precision = 12;
                            pTotal.Scale = 2;
                            pTotal.Value = TotalVenda;

                            object idGerado = cmdVenda.ExecuteScalar();
                            if (idGerado == null || idGerado == DBNull.Value)
                                throw new InvalidOperationException("Não foi possível gerar o código da venda.");

                            Cd_Venda = Convert.ToInt32(idGerado);
                        }

                        foreach (ItemVendaModelo item in Itens)
                        {
                            using (SqlCommand cmdItem = new SqlCommand(sqlItem, conn, transacao))
                            {
                                cmdItem.Parameters.Add("@Cd_Venda", SqlDbType.Int).Value = Cd_Venda;
                                cmdItem.Parameters.Add("@Cd_Produto", SqlDbType.Int).Value = item.Cd_Produto;
                                cmdItem.Parameters.Add("@Quantidade", SqlDbType.Int).Value = item.Quantidade;

                                SqlParameter pUnit = cmdItem.Parameters.Add("@PrecoUnitario", SqlDbType.Decimal);
                                pUnit.Precision = 12;
                                pUnit.Scale = 2;
                                pUnit.Value = item.PrecoUnitario;

                                SqlParameter pSub = cmdItem.Parameters.Add("@Subtotal", SqlDbType.Decimal);
                                pSub.Precision = 12;
                                pSub.Scale = 2;
                                pSub.Value = item.Subtotal;

                                cmdItem.ExecuteNonQuery();
                            }
                        }

                        transacao.Commit();
                        return Cd_Venda > 0;
                    }
                    catch
                    {
                        transacao.Rollback();
                        throw;
                    }
                }
            }
        }
    }
}
