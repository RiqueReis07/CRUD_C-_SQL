using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace projetoIndex
{
    public partial class FrmProduto : Form
    {
        private enum Rotina
        {
            Consulta,
            Inclusao,
            Alteracao
        }

        private Rotina modo = Rotina.Consulta;
        private bool produtoCarregado = false;
        private Db_produto repositorioProduto = new Db_produto();

        public FrmProduto()
        {
            InitializeComponent();
            Text = "Cadastro de Produtos";
            StartPosition = FormStartPosition.CenterParent;

            textBox1.ReadOnly = true;
            textBox1.TabStop = false;
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            NovoCad.Click += NovoCad_Click;
            salvarCad.Click += salvarCad_Click;
            consulCad.Click += consulCad_Click;
            altCad.Click += altCad_Click;
            excluirCad.Click += excluirCad_Click;
            fecharCad.Click += delegate { Close(); };
            Load += FrmProduto_Load;
        }

        private void FrmProduto_Load(object sender, EventArgs e)
        {
            CarregarCategorias();
            CarregarProdutos();
            PrepararConsulta(false);
        }

        private void PrepararConsulta(bool encontrou)
        {
            modo = Rotina.Consulta;
            produtoCarregado = encontrou;

            textBox1.ReadOnly = false;
            textBox2.ReadOnly = true;
            textBox3.ReadOnly = true;
            comboBox1.Enabled = false;

            NovoCad.Enabled = true;
            salvarCad.Enabled = false;
            altCad.Enabled = encontrou;
            excluirCad.Enabled = encontrou;
            consulCad.Enabled = true;

            if (!encontrou)
            {
                LimparCampos();
                repositorioProduto = new Db_produto();
            }
        }

        private void PrepararInclusao()
        {
            modo = Rotina.Inclusao;
            produtoCarregado = false;
            repositorioProduto = new Db_produto();
            LimparCampos();

            textBox1.ReadOnly = true;
            textBox2.ReadOnly = false;
            textBox3.ReadOnly = false;
            comboBox1.Enabled = true;

            NovoCad.Enabled = false;
            salvarCad.Enabled = true;
            altCad.Enabled = false;
            excluirCad.Enabled = false;
            consulCad.Enabled = false;

            textBox2.Focus();
        }

        private void PrepararAlteracao()
        {
            if (!produtoCarregado) return;

            modo = Rotina.Alteracao;
            textBox1.ReadOnly = true;
            textBox2.ReadOnly = false;
            textBox3.ReadOnly = false;
            comboBox1.Enabled = true;

            NovoCad.Enabled = false;
            salvarCad.Enabled = true;
            altCad.Enabled = false;
            excluirCad.Enabled = false;
            consulCad.Enabled = false;

            textBox2.Focus();
        }

        private void CarregarCategorias()
        {
            try
            {
                DataTable categorias = new Db_categoria().Listar();
                comboBox1.DataSource = categorias;
                comboBox1.DisplayMember = "Nome";
                comboBox1.ValueMember = "Cd_Categoria";
                comboBox1.SelectedIndex = categorias.Rows.Count == 0 ? -1 : 0;
            }
            catch (Exception ex)
            {
                comboBox1.DataSource = null;
                MessageBox.Show(this, "Não foi possível carregar as categorias.\n\nDetalhes: " + ex.Message,
                    "Erro de banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CarregarProdutos()
        {
            try
            {
                DataTable tabelaProdutos = repositorioProduto.Listar();

                DataGridView grade = Controls.Find("gradeProdutos", true).Length > 0
                    ? (DataGridView)Controls.Find("gradeProdutos", true)[0]
                    : CriarGradeDinamica();

                grade.DataSource = tabelaProdutos;
                if (grade.Columns.Contains("Cd_Produto")) grade.Columns["Cd_Produto"].HeaderText = "Código";
                if (grade.Columns.Contains("Nome")) grade.Columns["Nome"].HeaderText = "Produto";
                if (grade.Columns.Contains("Preco"))
                {
                    grade.Columns["Preco"].HeaderText = "Preço";
                    grade.Columns["Preco"].DefaultCellStyle.Format = "C2";
                }
                if (grade.Columns.Contains("Cd_Categoria")) grade.Columns["Cd_Categoria"].Visible = false;
                if (grade.Columns.Contains("Categoria")) grade.Columns["Categoria"].HeaderText = "Categoria";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Não foi possível carregar os produtos.\n\nDetalhes: " + ex.Message,
                    "Erro de banco de dados", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private DataGridView CriarGradeDinamica()
        {
            DataGridView novaGrade = new DataGridView
            {
                Name = "gradeProdutos",
                Location = new Point(24, 195),
                Size = new Size(830, 280),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                BackgroundColor = Color.White
            };
            novaGrade.SelectionChanged += GradeProdutos_SelectionChanged;
            Controls.Add(novaGrade);
            return novaGrade;
        }

        private void GradeProdutos_SelectionChanged(object sender, EventArgs e)
        {
            DataGridView grade = sender as DataGridView;
            if (modo != Rotina.Consulta || grade == null || grade.CurrentRow == null || grade.CurrentRow.IsNewRow || !grade.Columns.Contains("Cd_Produto")) return;
            object codigo = grade.CurrentRow.Cells["Cd_Produto"].Value;
            if (codigo == null || codigo == DBNull.Value) return;

            int id = Convert.ToInt32(codigo);
            if (repositorioProduto.Consultar(id))
            {
                PreencherFormulario(repositorioProduto);
                PrepararConsulta(true);
            }
        }

        private void PreencherFormulario(Db_produto prod)
        {
            textBox1.Text = prod.Cd_Produto.ToString();
            textBox2.Text = prod.Nome;
            textBox3.Text = prod.Preco.ToString("N2", CultureInfo.CurrentCulture);
            if (comboBox1.DataSource != null)
                comboBox1.SelectedValue = prod.Cd_Categoria;
        }

        private void LimparCampos()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            if (comboBox1.Items.Count > 0) comboBox1.SelectedIndex = 0;

            DataGridView grade = Controls.Find("gradeProdutos", true).Length > 0
                ? (DataGridView)Controls.Find("gradeProdutos", true)[0]
                : null;
            if (grade != null) grade.ClearSelection();
        }

        private void NovoCad_Click(object sender, EventArgs e)
        {
            PrepararInclusao();
        }

        private void salvarCad_Click(object sender, EventArgs e)
        {
            decimal preco;
            if (!Validar(out preco)) return;

            try
            {
                if (modo == Rotina.Inclusao)
                {
                    Db_produto novoProduto = new Db_produto
                    {
                        Nome = textBox2.Text.Trim(),
                        Preco = preco,
                        Cd_Categoria = Convert.ToInt32(comboBox1.SelectedValue)
                    };

                    if (!novoProduto.Incluir()) throw new InvalidOperationException("O produto não foi incluído.");

                    repositorioProduto = novoProduto;
                    PreencherFormulario(repositorioProduto);
                    PrepararConsulta(true);
                    CarregarProdutos();
                    MessageBox.Show(this, "Produto cadastrado com sucesso.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (modo == Rotina.Alteracao)
                {
                    if (!produtoCarregado) return;

                    repositorioProduto.Nome = textBox2.Text.Trim();
                    repositorioProduto.Preco = preco;
                    repositorioProduto.Cd_Categoria = Convert.ToInt32(comboBox1.SelectedValue);

                    if (!repositorioProduto.Alterar()) throw new InvalidOperationException("O produto não foi encontrado para alteração.");

                    PrepararConsulta(true);
                    CarregarProdutos();
                    MessageBox.Show(this, "Produto alterado com sucesso.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                ExibirErro(ex);
            }
        }

        private void consulCad_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(textBox1.Text.Trim(), out id))
            {
                if (repositorioProduto.Consultar(id))
                {
                    PreencherFormulario(repositorioProduto);
                    PrepararConsulta(true);
                    MessageBox.Show(this, "Produto encontrado.", "Consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
            }
            CarregarProdutos();
            PrepararConsulta(false);
        }

        private void altCad_Click(object sender, EventArgs e)
        {
            if (!produtoCarregado)
            {
                MessageBox.Show(this, "Selecione um produto na lista antes de alterar.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PrepararAlteracao();
        }

        private void excluirCad_Click(object sender, EventArgs e)
        {
            if (!produtoCarregado)
            {
                MessageBox.Show(this, "Selecione um produto na lista antes de excluir.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(this, "Confirma a exclusão deste produto?", "Confirmar exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!repositorioProduto.Excluir()) throw new InvalidOperationException("O produto não foi encontrado.");
                PrepararConsulta(false);
                CarregarProdutos();
                MessageBox.Show(this, "Produto excluído com sucesso.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ExibirErro(ex);
            }
        }

        private bool Validar(out decimal preco)
        {
            preco = 0m;
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show(this, "Informe o nome do produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox2.Focus();
                return false;
            }
            if (!decimal.TryParse(textBox3.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out preco) || preco < 0m)
            {
                MessageBox.Show(this, "Informe um preço válido (ex: 19,90).", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox3.Focus();
                return false;
            }
            if (comboBox1.SelectedValue == null || comboBox1.SelectedValue == DBNull.Value)
            {
                MessageBox.Show(this, "Selecione uma categoria para o produto.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void ExibirErro(Exception ex)
        {
            MessageBox.Show(this, "Não foi possível concluir a operação.\n\nDetalhes: " + ex.Message,
                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
