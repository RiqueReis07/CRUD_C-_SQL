using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace projetoIndex
{
    internal sealed class ConsultaRegistros : Form
    {
        private readonly DataGridView grade;
        private readonly string colunaId;
        public int? IdSelecionado { get; private set; }

        private ConsultaRegistros(string titulo, DataTable dados, string colunaId)
        {
            this.colunaId = colunaId;
            Text = titulo;
            StartPosition = FormStartPosition.CenterParent;
            MinimumSize = new Size(620, 380);
            Size = new Size(820, 520);
            FormBorderStyle = FormBorderStyle.Sizable;

            grade = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                AutoGenerateColumns = true,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                DataSource = dados
            };
            grade.CellDoubleClick += Grade_CellDoubleClick;

            Button selecionar = new Button { Text = "Selecionar", Width = 110, Height = 32, DialogResult = DialogResult.None };
            Button cancelar = new Button { Text = "Cancelar", Width = 110, Height = 32, DialogResult = DialogResult.Cancel };
            selecionar.Click += Selecionar_Click;
            FlowLayoutPanel botoes = new FlowLayoutPanel
            {
                Dock = DockStyle.Bottom,
                Height = 48,
                FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(8)
            };
            botoes.Controls.Add(cancelar);
            botoes.Controls.Add(selecionar);
            Controls.Add(grade);
            Controls.Add(botoes);
            AcceptButton = selecionar;
            CancelButton = cancelar;
        }

        public static int? Abrir(string titulo, DataTable dados, string colunaId, IWin32Window dono)
        {
            if (dados == null || dados.Rows.Count == 0)
            {
                MessageBox.Show(dono, "Não há registros cadastrados para consultar.", "Consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return null;
            }
            using (ConsultaRegistros tela = new ConsultaRegistros(titulo, dados, colunaId))
            {
                return tela.ShowDialog(dono) == DialogResult.OK ? tela.IdSelecionado : (int?)null;
            }
        }

        private void Selecionar_Click(object sender, EventArgs e)
        {
            if (grade.CurrentRow == null || !grade.Columns.Contains(colunaId))
            {
                MessageBox.Show(this, "Selecione um registro na lista.", "Consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            object valor = grade.CurrentRow.Cells[colunaId].Value;
            if (valor == null || valor == DBNull.Value) return;
            IdSelecionado = Convert.ToInt32(valor);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void Grade_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) Selecionar_Click(sender, EventArgs.Empty);
        }
    }
}