using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Reflection.Emit;
using System.Windows.Forms;

namespace projetoIndex
{
    public partial class FrmVenda : Form
    {
        private readonly List<ItemVendaModelo> itensCarrinho = new List<ItemVendaModelo>();
        private DataTable tabelaProdutos;
        private DataGridView gradeItens;

        public FrmVenda()
        {
            InitializeComponent();
            Text = "Realizar Venda";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(980, 560);

            ConfigurarControles();

            addItem.Click += AddItem_Click;
            remItem.Click += RemItem_Click;
            salvVenda.Click += SalvVenda_Click;
            cancelarVenda.Click += (s, e) => LimparVenda();
            fecharCad.Click += (s, e) => Close();

            comboProduto.SelectedIndexChanged += ComboProduto_SelectedIndexChanged;
            txtQuantidade.TextChanged += (s, e) => AtualizarSubtotal();
            Load += FrmVenda_Load;
        }

        private void ConfigurarControles()
        {
            int xLabel = 20;
            int xCampo = 175;
            int larguraCampo = 230;


            label1.Location = new Point(xLabel, 25); cdVenda.Location = new Point(xCampo, 22); cdVenda.Width = 120;
            label2.Location = new Point(xLabel, 65); dateVenda.Location = new Point(xCampo, 62); dateVenda.Width = larguraCampo;
            label3.Location = new Point(xLabel, 105); comboCliente.Location = new Point(xCampo, 102); comboCliente.Width = larguraCampo;
            label4.Location = new Point(xLabel, 148); comboProduto.Location = new Point(xCampo, 145); comboProduto.Width = larguraCampo;
            label5.Location = new Point(xLabel, 190); txtQuantidade.Location = new Point(xCampo, 187); txtQuantidade.Width = 120;
            label6.Location = new Point(xLabel, 232); txtPrecoUnit.Location = new Point(xCampo, 229); txtPrecoUnit.Width = 150;
            label7.Location = new Point(xLabel, 274); txtSubtotal.Location = new Point(xCampo, 271); txtSubtotal.Width = 150;
            label8.Location = new Point(xLabel, 350); txtTotaldeVendas.Location = new Point(xCampo, 350); txtTotaldeVendas.Width = 170;

            dateVenda.Format = DateTimePickerFormat.Custom;
            dateVenda.CustomFormat = "dd/MM/yy HH:mm";

            cdVenda.ReadOnly = true;
            txtPrecoUnit.ReadOnly = true;
            txtSubtotal.ReadOnly = true;
            txtTotaldeVendas.ReadOnly = true;
            txtTotaldeVendas.Font = new Font("Microsoft Sans Serif", 11F, FontStyle.Bold);

            comboCliente.DropDownStyle = ComboBoxStyle.DropDownList;
            comboProduto.DropDownStyle = ComboBoxStyle.DropDownList;

            gradeItens = new DataGridView
            {
                Location = new Point(430, 22),
                Size = new Size(525, 430),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                BackgroundColor = Color.White
            };
            Controls.Add(gradeItens);
        }

        private void FrmVenda_Load(object sender, EventArgs e)
        {
            CarregarCombos();
            LimparVenda();
        }

        private void CarregarCombos()
        {
            try
            {
                DataTable clientes = new Db_loja().Listar();
                comboCliente.DataSource = clientes;
                comboCliente.DisplayMember = "Nome";
                comboCliente.ValueMember = "Cd_Cliente";

                tabelaProdutos = new Db_produto().Listar();
                comboProduto.DataSource = tabelaProdutos;
                comboProduto.DisplayMember = "Nome";
                comboProduto.ValueMember = "Cd_Produto";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Erro ao carregar clientes/produtos:\n\n" + ex.Message,
                    "Erro de banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ComboProduto_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboProduto.SelectedValue == null || comboProduto.SelectedValue is DataRowView || tabelaProdutos == null)
            {
                txtPrecoUnit.Text = "0,00";
                AtualizarSubtotal();
                return;
            }

            int idProd = Convert.ToInt32(comboProduto.SelectedValue);
            DataRow linha = tabelaProdutos.AsEnumerable()
                .FirstOrDefault(r => Convert.ToInt32(r["Cd_Produto"]) == idProd);

            decimal preco = linha != null ? Convert.ToDecimal(linha["Preco"]) : 0m;
            txtPrecoUnit.Text = preco.ToString("N2", CultureInfo.CurrentCulture);
            AtualizarSubtotal();
        }

        private void AtualizarSubtotal()
        {
            int qtd;
            decimal preco;
            int.TryParse(txtQuantidade.Text.Trim(), out qtd);
            decimal.TryParse(txtPrecoUnit.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out preco);

            decimal subtotal = qtd > 0 ? qtd * preco : 0m;
            txtSubtotal.Text = subtotal.ToString("N2", CultureInfo.CurrentCulture);
        }

        private void AtualizarGradeETotal()
        {
            gradeItens.DataSource = null;
            gradeItens.DataSource = itensCarrinho.Select(i => new
            {
                Código = i.Cd_Produto,
                Produto = i.NomeProduto,
                Qtd = i.Quantidade,
                Unitário = i.PrecoUnitario.ToString("C2"),
                Subtotal = i.Subtotal.ToString("C2")
            }).ToList();

            decimal total = itensCarrinho.Sum(i => i.Subtotal);
            txtTotaldeVendas.Text = total.ToString("C2", CultureInfo.CurrentCulture);
        }

        private void LimparVenda()
        {
            cdVenda.Clear();
            dateVenda.Value = DateTime.Now;
            comboCliente.SelectedIndex = -1;
            comboProduto.SelectedIndex = -1;
            txtQuantidade.Text = "1";
            txtPrecoUnit.Text = "0,00";
            txtSubtotal.Text = "0,00";
            itensCarrinho.Clear();
            AtualizarGradeETotal();
        }

        private void AddItem_Click(object sender, EventArgs e)
        {
            if (comboProduto.SelectedValue == null || comboProduto.SelectedValue is DataRowView)
            {
                MessageBox.Show(this, "Selecione um produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int qtd;
            if (!int.TryParse(txtQuantidade.Text.Trim(), out qtd) || qtd <= 0)
            {
                MessageBox.Show(this, "Informe uma quantidade inteira maior que zero.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantidade.Focus();
                return;
            }

            decimal preco;
            decimal.TryParse(txtPrecoUnit.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out preco);

            int idProd = Convert.ToInt32(comboProduto.SelectedValue);
            string nomeProd = comboProduto.Text;

            ItemVendaModelo existente = itensCarrinho.FirstOrDefault(i => i.Cd_Produto == idProd);
            if (existente != null)
            {
                existente.Quantidade += qtd;
            }
            else
            {
                itensCarrinho.Add(new ItemVendaModelo
                {
                    Cd_Produto = idProd,
                    NomeProduto = nomeProd,
                    Quantidade = qtd,
                    PrecoUnitario = preco
                });
            }

            AtualizarGradeETotal();
            comboProduto.SelectedIndex = -1;
            txtQuantidade.Text = "1";
        }

        private void RemItem_Click(object sender, EventArgs e)
        {
            if (gradeItens.CurrentRow == null)
            {
                MessageBox.Show(this, "Selecione um item na lista à direita para remover.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int idProd = Convert.ToInt32(gradeItens.CurrentRow.Cells["Código"].Value);
            ItemVendaModelo item = itensCarrinho.FirstOrDefault(i => i.Cd_Produto == idProd);
            if (item != null)
            {
                itensCarrinho.Remove(item);
                AtualizarGradeETotal();
            }
        }

        private void SalvVenda_Click(object sender, EventArgs e)
        {
            if (comboCliente.SelectedValue == null || comboCliente.SelectedValue is DataRowView)
            {
                MessageBox.Show(this, "Selecione o cliente da venda.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboCliente.Focus();
                return;
            }

            if (itensCarrinho.Count == 0)
            {
                MessageBox.Show(this, "Adicione pelo menos um produto antes de salvar a venda.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                Db_venda venda = new Db_venda
                {
                    DataVenda = dateVenda.Value,
                    Cd_Cliente = Convert.ToInt32(comboCliente.SelectedValue),
                    TotalVenda = itensCarrinho.Sum(i => i.Subtotal),
                    Itens = new List<ItemVendaModelo>(itensCarrinho)
                };

                if (!venda.Incluir())
                    throw new InvalidOperationException("Não foi possível registrar a venda.");

                cdVenda.Text = venda.Cd_Venda.ToString();
                MessageBox.Show(this, "Venda nº " + venda.Cd_Venda + " registrada com sucesso!\nTotal: " + venda.TotalVenda.ToString("C2"),
                    "Venda concluída", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LimparVenda();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Erro ao salvar a venda:\n\n" + ex.Message,
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dateVenda_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}