using System;
using System.Data;
using System.Windows.Forms;

namespace projetoIndex
{
    public partial class FrmCategoria : Form
    {
        private enum Rotina { Consulta, Inclusao, Alteracao }

        private Rotina modo = Rotina.Consulta;
        private bool categoriaCarregada = false;
        private Db_categoria repositorioCategoria = new Db_categoria();

        public FrmCategoria()
        {
            InitializeComponent();

            btnNovo.Click += Novo_Click;
            btnSalvar.Click += Salvar_Click;
            btnAlterar.Click += Alterar_Click;
            btnExcluir.Click += Excluir_Click;
            btnConsultar.Click += Consultar_Click;
            btnFechar.Click += (s, e) => Close();
            grade.SelectionChanged += Grade_SelectionChanged;
            Load += FrmCategoria_Load;
        }

        private void FrmCategoria_Load(object sender, EventArgs e)
        {
            CarregarGrade();
            PrepararConsulta(false);
        }

        private void PrepararConsulta(bool encontrou)
        {
            modo = Rotina.Consulta;
            categoriaCarregada = encontrou;

            txtCodigo.ReadOnly = false;
            txtNome.ReadOnly = true;
            txtDescricao.ReadOnly = true;

            btnNovo.Enabled = true;
            btnSalvar.Enabled = false;
            btnAlterar.Enabled = encontrou;
            btnExcluir.Enabled = encontrou;
            btnConsultar.Enabled = true;

            if (!encontrou)
            {
                LimparCampos();
                repositorioCategoria = new Db_categoria();
            }
        }

        private void PrepararInclusao()
        {
            modo = Rotina.Inclusao;
            categoriaCarregada = false;
            repositorioCategoria = new Db_categoria();
            LimparCampos();

            txtCodigo.ReadOnly = true;
            txtNome.ReadOnly = false;
            txtDescricao.ReadOnly = false;

            btnNovo.Enabled = false;
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnConsultar.Enabled = false;
            txtNome.Focus();
        }

        private void PrepararAlteracao()
        {
            if (!categoriaCarregada) return;
            modo = Rotina.Alteracao;
            txtCodigo.ReadOnly = true;
            txtNome.ReadOnly = false;
            txtDescricao.ReadOnly = false;

            btnNovo.Enabled = false;
            btnSalvar.Enabled = true;
            btnAlterar.Enabled = false;
            btnExcluir.Enabled = false;
            btnConsultar.Enabled = false;
            txtNome.Focus();
        }

        private void CarregarGrade()
        {
            try
            {
                grade.DataSource = repositorioCategoria.Listar();
                if (grade.Columns.Contains("Cd_Categoria")) grade.Columns["Cd_Categoria"].HeaderText = "Código";
                if (grade.Columns.Contains("Nome")) grade.Columns["Nome"].HeaderText = "Categoria";
                if (grade.Columns.Contains("Descricao")) grade.Columns["Descricao"].HeaderText = "Descrição";
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Erro ao carregar categorias:\n\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Grade_SelectionChanged(object sender, EventArgs e)
        {
            if (modo != Rotina.Consulta || grade.CurrentRow == null || grade.CurrentRow.IsNewRow || !grade.Columns.Contains("Cd_Categoria")) return;
            object codigo = grade.CurrentRow.Cells["Cd_Categoria"].Value;
            if (codigo == null || codigo == DBNull.Value) return;

            if (repositorioCategoria.Consultar(Convert.ToInt32(codigo)))
            {
                PreencherFormulario(repositorioCategoria);
                PrepararConsulta(true);
            }
        }

        private void PreencherFormulario(Db_categoria cat)
        {
            txtCodigo.Text = cat.Cd_Categoria.ToString();
            txtNome.Text = cat.Nome;
            txtDescricao.Text = cat.Descricao;
        }

        private void LimparCampos()
        {
            txtCodigo.Clear();
            txtNome.Clear();
            txtDescricao.Clear();
            grade.ClearSelection();
        }

        private void Novo_Click(object sender, EventArgs e) => PrepararInclusao();

        private void Salvar_Click(object sender, EventArgs e)
        {
            string nome = (txtNome.Text ?? string.Empty).Trim();
            string descricao = (txtDescricao.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(nome))
            {
                MessageBox.Show(this, "Informe o nome da categoria.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNome.Focus();
                return;
            }

            try
            {
                if (modo == Rotina.Inclusao)
                {
                    Db_categoria novaCat = new Db_categoria { Nome = nome, Descricao = descricao };
                    if (!novaCat.Incluir()) throw new InvalidOperationException("A categoria não foi incluída.");
                    repositorioCategoria = novaCat;
                    PreencherFormulario(repositorioCategoria);
                    PrepararConsulta(true);
                    CarregarGrade();
                    MessageBox.Show(this, "Categoria cadastrada com sucesso.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else if (modo == Rotina.Alteracao && categoriaCarregada)
                {
                    repositorioCategoria.Nome = nome;
                    repositorioCategoria.Descricao = descricao;
                    if (!repositorioCategoria.Alterar()) throw new InvalidOperationException("A categoria não foi alterada.");
                    PrepararConsulta(true);
                    CarregarGrade();
                    MessageBox.Show(this, "Categoria alterada com sucesso.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Erro ao salvar categoria:\n\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Alterar_Click(object sender, EventArgs e)
        {
            if (!categoriaCarregada) return;
            PrepararAlteracao();
        }

        private void Excluir_Click(object sender, EventArgs e)
        {
            if (!categoriaCarregada) return;
            if (MessageBox.Show(this, "Confirma a exclusão desta categoria?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

            try
            {
                if (!repositorioCategoria.Excluir()) throw new InvalidOperationException("Categoria não encontrada.");
                PrepararConsulta(false);
                CarregarGrade();
                MessageBox.Show(this, "Categoria excluída com sucesso.", "Cadastro", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "Não foi possível excluir (verifique se há produtos vinculados):\n\n" + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Consultar_Click(object sender, EventArgs e)
        {
            int id;
            if (int.TryParse(txtCodigo.Text.Trim(), out id) && repositorioCategoria.Consultar(id))
            {
                PreencherFormulario(repositorioCategoria);
                PrepararConsulta(true);
                return;
            }
            CarregarGrade();
            PrepararConsulta(false);
        }

        private void grade_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
