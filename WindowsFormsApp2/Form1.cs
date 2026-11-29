using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Net.Mail;
using System.Windows.Forms;
using projetoIndex;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace projetoIndex
{
    public partial class Form1 : Form
    {
        private enum Rotina
        {
            Consulta,
            Inclusao,
            Alteracao
        }

        private Rotina modo = Rotina.Consulta;
        private bool clienteCarregado = false;
        private Db_loja repositorioCliente = new Db_loja();

        private System.Windows.Forms.GroupBox groupLocalizar;
        private TextBox txtLocalizar;
        private Button btnConsultarTopo;
        private TextBox emailCliente;
        private Button excluirCliente;
        private Button cancelarCad;

        public Form1()
        {
            InitializeComponent();
            ConfigurarControlesEnunciado();

            NovoCad.Click += NovoCad_Click;
            altCad.Click += altCad_Click;
            excluirCliente.Click += excluirCad_Click;
            salvarCad.Click += salvarCad_Click;
            cancelarCad.Click += cancelarCad_Click;
            fecharCad.Click += delegate { Close(); };
            consulCad.Click += consulCad_Click;
            btnConsultarTopo.Click += consulCad_Click;
            clientesToolStripMenuItem.Click += clientesToolStripMenuItem_Click;
            FormClosing += Form1_FormClosing;
        }

        private void ConfigurarControlesEnunciado()
        {
            // 1. Posiciona "Localizar cliente" logo abaixo do menuStrip1 sem encostar no groupCliente
            groupLocalizar = new System.Windows.Forms.GroupBox
            {
                Name = "groupLocalizar",
                Text = "Localizar cliente",
                Location = new Point(groupCliente.Left, menuStrip1.Bottom + 6),
                Size = new Size(groupCliente.Width, 54),
                ForeColor = groupCliente.ForeColor
            };

            Label lblLocalizar = new Label
            {
                Text = "Código:",
                Location = new Point(15, 22),
                AutoSize = true
            };

            txtLocalizar = new TextBox
            {
                Name = "txtLocalizar",
                Location = new Point(75, 19),
                Size = new Size(120, 23),
                MaxLength = 9
            };
            txtLocalizar.KeyPress += (s, e) =>
            {
                if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
                    e.Handled = true;
            };

            btnConsultarTopo = new Button
            {
                Name = "btnConsultarTopo",
                Text = "Consultar",
                Location = new Point(205, 17),
                Size = new Size(95, 27),
                UseVisualStyleBackColor = true,
                ForeColor = Color.Black
            };

            groupLocalizar.Controls.Add(lblLocalizar);
            groupLocalizar.Controls.Add(txtLocalizar);
            groupLocalizar.Controls.Add(btnConsultarTopo);
            Controls.Add(groupLocalizar);

            // 2. Empurra groupCliente para baixo de groupLocalizar e garante altura para o E-mail
            groupCliente.Top = groupLocalizar.Bottom + 8;
            if (groupCliente.Height < 330)
                groupCliente.Height = 330;

            Label labelEmail = new Label
            {
                Name = "labelEmailCliente",
                Text = "E-mail *",
                Location = new Point(25, 276),
                AutoSize = true,
                ForeColor = SystemColors.ControlLightLight,
                Font = new Font("Microsoft Sans Serif", 10.01739F)
            };

            emailCliente = new TextBox
            {
                Name = "emailCliente",
                Location = new Point(114, 273),
                Size = new Size(340, 26),
                MaxLength = 100,
                TabIndex = 30
            };

            groupCliente.Controls.Add(labelEmail);
            groupCliente.Controls.Add(emailCliente);

            // 3. Reposiciona groupSituacao e GroupBtn proporcionalmente abaixo de groupCliente
            groupSituacao.Top = groupCliente.Bottom + 10;
            groupSituacao.Height = 95;

            GroupBtn.Top = groupSituacao.Bottom + 10;
            GroupBtn.Height = 76;
            GroupBtn.Text = "Operações de cadastro";

            // Oculta botões antigos que não pertencem à barra nova
            consulCad.Visible = false;
            LimparCad.Visible = false;

            NovoCad.Text = "Novo";
            altCad.Text = "Alterar";
            salvarCad.Text = "Salvar";
            fecharCad.Text = "Fechar";

            excluirCliente = new Button
            {
                Name = "excluirCliente",
                Text = "Excluir",
                UseVisualStyleBackColor = true,
                ForeColor = Color.Black
            };

            cancelarCad = new Button
            {
                Name = "cancelarCad",
                Text = "Cancelar",
                UseVisualStyleBackColor = true,
                ForeColor = Color.Black
            };

            GroupBtn.Controls.Add(excluirCliente);
            GroupBtn.Controls.Add(cancelarCad);

            Button[] botoesOrdenados = { NovoCad, altCad, excluirCliente, salvarCad, cancelarCad, fecharCad };
            int x = 16;
            for (int i = 0; i < botoesOrdenados.Length; i++)
            {
                botoesOrdenados[i].Location = new Point(x, 28);
                botoesOrdenados[i].Size = new Size(92, 32);
                botoesOrdenados[i].ForeColor = Color.Black;
                botoesOrdenados[i].TabIndex = i + 1;
                x += 98;
            }

            // Garante que a janela comporte todos os blocos sem cortar embaixo
            if (ClientSize.Height < GroupBtn.Bottom + 16)
                ClientSize = new Size(ClientSize.Width, GroupBtn.Bottom + 16);
        
            consulCad.Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            codCliente.ReadOnly = true;
            nomeCliente.MaxLength = 50;
            emailCliente.MaxLength = 100;
            TelefoneCliente.MaxLength = 20;
            BairroCliente.MaxLength = 30;
            RuaCliente.MaxLength = 120;
            NumeroCliente.MaxLength = 20;
            ComplementoCliente.MaxLength = 80;
            cidadeCliente.MaxLength = 80;

            statusSituacao.Items.Clear();
            statusSituacao.Items.AddRange(new object[] { "Ativo", "Inativo" });
            if (statusSituacao.Items.Count > 0) statusSituacao.SelectedIndex = 0;

            if (string.IsNullOrWhiteSpace(CreditoSituacao.Text))
                CreditoSituacao.Text = "0,00";

            PrepararConsulta(false);
        }

        private void PrepararConsulta(bool encontrouCliente)
        {
            modo = Rotina.Consulta;
            clienteCarregado = encontrouCliente;

            codCliente.ReadOnly = true;
            DefinirCamposEditaveis(false);

            txtLocalizar.Enabled = true;
            btnConsultarTopo.Enabled = true;
            consulCad.Enabled = true;

            NovoCad.Enabled = true;
            altCad.Enabled = encontrouCliente;
            excluirCliente.Enabled = encontrouCliente;
            salvarCad.Enabled = false;
            cancelarCad.Enabled = false;
            fecharCad.Enabled = true;

            if (!encontrouCliente)
            {
                LimparCamposDados();
                repositorioCliente = new Db_loja();
            }
        }

        private void PrepararInclusao()
        {
            modo = Rotina.Inclusao;
            clienteCarregado = false;
            repositorioCliente = new Db_loja();
            LimparCamposDados();

            DefinirCamposEditaveis(true);
            codCliente.ReadOnly = true;

            txtLocalizar.Enabled = false;
            btnConsultarTopo.Enabled = false;
            consulCad.Enabled = false;

            NovoCad.Enabled = false;
            altCad.Enabled = false;
            excluirCliente.Enabled = false;
            salvarCad.Enabled = true;
            cancelarCad.Enabled = true;
            fecharCad.Enabled = true;

            nomeCliente.Focus();
        }

        private void PrepararAlteracao()
        {
            if (!clienteCarregado)
                return;

            modo = Rotina.Alteracao;

            DefinirCamposEditaveis(true);
            codCliente.ReadOnly = true;

            txtLocalizar.Enabled = false;
            btnConsultarTopo.Enabled = false;
            consulCad.Enabled = false;

            NovoCad.Enabled = false;
            altCad.Enabled = false;
            excluirCliente.Enabled = false;
            salvarCad.Enabled = true;
            cancelarCad.Enabled = true;
            fecharCad.Enabled = true;

            nomeCliente.Focus();
        }

        private void DefinirCamposEditaveis(bool habilitar)
        {
            nomeCliente.ReadOnly = !habilitar;
            emailCliente.ReadOnly = !habilitar;
            TelefoneCliente.ReadOnly = !habilitar;
            cpf_mask.ReadOnly = !habilitar;
            rg_mask.ReadOnly = !habilitar;
            UF_RGlabel.Enabled = habilitar;
            cep_mask.ReadOnly = !habilitar;
            BairroCliente.ReadOnly = !habilitar;
            RuaCliente.ReadOnly = !habilitar;
            NumeroCliente.ReadOnly = !habilitar;
            ComplementoCliente.ReadOnly = !habilitar;
            cidadeCliente.ReadOnly = !habilitar;
            uf.Enabled = habilitar;
            statusSituacao.Enabled = habilitar;
            CreditoSituacao.ReadOnly = !habilitar;
        }

        private void LimparCamposDados()
        {
            codCliente.Clear();
            nomeCliente.Clear();
            emailCliente.Clear();
            TelefoneCliente.Clear();
            cpf_mask.Clear();
            rg_mask.Clear();
            cep_mask.Clear();
            BairroCliente.Clear();
            RuaCliente.Clear();
            NumeroCliente.Clear();
            ComplementoCliente.Clear();
            cidadeCliente.Clear();
            uf.SelectedIndex = -1;
            UF_RGlabel.SelectedIndex = -1;
            statusSituacao.SelectedIndex = statusSituacao.Items.Count > 0 ? 0 : -1;
            CreditoSituacao.Text = "0,00";
        }

        private void PreencherCliente(Db_loja cliente)
        {
            codCliente.Text = cliente.Cd_Cliente.ToString();
            nomeCliente.Text = cliente.Nome;
            emailCliente.Text = cliente.Email;
            TelefoneCliente.Text = cliente.Telefone;
            cpf_mask.Text = cliente.CPF;
            rg_mask.Text = cliente.RG;
            cep_mask.Text = cliente.CEP;
            BairroCliente.Text = cliente.Bairro;
            RuaCliente.Text = cliente.Rua;
            NumeroCliente.Text = cliente.Numero;
            ComplementoCliente.Text = cliente.Complemento;
            cidadeCliente.Text = cliente.Cidade;
            SelecionarCombo(uf, cliente.UF);
            SelecionarCombo(UF_RGlabel, cliente.UfRg);
            SelecionarCombo(statusSituacao, cliente.Status);
            CreditoSituacao.Text = cliente.LimiteCredito.ToString("N2", CultureInfo.CurrentCulture);
        }

        private Db_loja CriarCliente()
        {
            string nome = (nomeCliente.Text ?? string.Empty).Trim();
            string email = (emailCliente.Text ?? string.Empty).Trim();
            string telefone = (TelefoneCliente.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(nome))
            {
                MostrarAvisoValidacao("Informe o nome do cliente.", nomeCliente);
                return null;
            }
            if (nome.Length < 2)
            {
                MostrarAvisoValidacao("O nome do cliente deve ter pelo menos 2 caracteres.", nomeCliente);
                return null;
            }
            if (nome.Length > 50)
            {
                MostrarAvisoValidacao("O nome não pode ultrapassar 50 caracteres (atual: " + nome.Length + ").", nomeCliente);
                return null;
            }
            if (SomenteDigitos(nome).Length == nome.Length)
            {
                MostrarAvisoValidacao("O nome do cliente não pode conter apenas números.", nomeCliente);
                return null;
            }

            if (string.IsNullOrWhiteSpace(email))
            {
                MostrarAvisoValidacao("Informe o e-mail do cliente.", emailCliente);
                return null;
            }
            if (email.Length > 100)
            {
                MostrarAvisoValidacao("O e-mail não pode ultrapassar 100 caracteres (atual: " + email.Length + ").", emailCliente);
                return null;
            }
            if (!EmailValido(email))
            {
                MostrarAvisoValidacao("Informe um endereço de e-mail válido (ex.: nome@dominio.com).", emailCliente);
                return null;
            }

            if (telefone.Length > 20)
            {
                MostrarAvisoValidacao("O telefone não pode ultrapassar 20 caracteres.", TelefoneCliente);
                return null;
            }
            if (!string.IsNullOrEmpty(telefone))
            {
                string digitosTel = SomenteDigitos(telefone);
                if (digitosTel.Length < 8 || digitosTel.Length > 11)
                {
                    MostrarAvisoValidacao("Telefone inválido. Informe entre 8 e 15 dígitos (com DDD) ou deixe em branco.", TelefoneCliente);
                    return null;
                }
            }

            string cpf = SomenteDigitos(cpf_mask.Text);
            if (cpf.Length > 0 && !CpfValido(cpf))
            {
                MostrarAvisoValidacao("CPF inválido. Informe um CPF válido com 11 dígitos ou deixe em branco.", cpf_mask);
                return null;
            }

            string rg = SomenteDigitos(rg_mask.Text);
            if (rg.Length > 20)
            {
                MostrarAvisoValidacao("O RG não pode ultrapassar 20 caracteres.", rg_mask);
                return null;
            }

            string cep = SomenteDigitos(cep_mask.Text);
            if (cep.Length > 0 && cep.Length != 8)
            {
                MostrarAvisoValidacao("O CEP deve conter 8 dígitos ou ficar em branco.", cep_mask);
                return null;
            }

            if (!ValidarTamanhoMaximo(BairroCliente, 30, "Bairro")) return null;
            if (!ValidarTamanhoMaximo(RuaCliente, 120, "Rua")) return null;
            if (!ValidarTamanhoMaximo(NumeroCliente, 20, "Número")) return null;
            if (!ValidarTamanhoMaximo(ComplementoCliente, 80, "Complemento")) return null;
            if (!ValidarTamanhoMaximo(cidadeCliente, 80, "Cidade")) return null;

            decimal limite;
            if (!decimal.TryParse(CreditoSituacao.Text.Trim(), NumberStyles.Number, CultureInfo.CurrentCulture, out limite) || limite < 0m || limite > 9999999999.99m)
            {
                MostrarAvisoValidacao("Informe um limite de crédito válido (maior ou igual a zero).", CreditoSituacao);
                return null;
            }

            return new Db_loja
            {
                Nome = nome,
                Email = email,
                Telefone = telefone,
                CPF = cpf,
                RG = rg,
                UfRg = ValorCombo(UF_RGlabel),
                CEP = cep,
                Bairro = (BairroCliente.Text ?? string.Empty).Trim(),
                Rua = (RuaCliente.Text ?? string.Empty).Trim(),
                Numero = (NumeroCliente.Text ?? string.Empty).Trim(),
                Complemento = (ComplementoCliente.Text ?? string.Empty).Trim(),
                Cidade = (cidadeCliente.Text ?? string.Empty).Trim(),
                UF = ValorCombo(uf),
                Status = statusSituacao.SelectedItem == null ? "Ativo" : statusSituacao.SelectedItem.ToString(),
                LimiteCredito = limite
            };
        }

        private bool ValidarTamanhoMaximo(TextBox campo, int max, string nomeCampo)
        {
            string valor = (campo.Text ?? string.Empty).Trim();
            if (valor.Length > max)
            {
                MostrarAvisoValidacao("O campo " + nomeCampo + " não pode ultrapassar " + max + " caracteres.", campo);
                return false;
            }
            return true;
        }

        private void MostrarAvisoValidacao(string mensagem, Control controleFoco)
        {
            MessageBox.Show(this, mensagem, "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            controleFoco.Focus();
        }

        private static bool EmailValido(string email)
        {
            if (email.Contains(" "))
                return false;

            int arroba = email.IndexOf('@');
            if (arroba <= 0 || arroba != email.LastIndexOf('@'))
                return false;

            string dominio = email.Substring(arroba + 1);
            if (dominio.Length < 3 || !dominio.Contains(".") || dominio.StartsWith(".") || dominio.EndsWith("."))
                return false;

            try
            {
                MailAddress endereco = new MailAddress(email);
                return string.Equals(endereco.Address, email, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }
        private static bool CpfValido(string cpf)
        {
            if (string.IsNullOrEmpty(cpf) || cpf.Length != 11)
                return false;

            // Rejeita CPFs inválidos conhecidos com todos os dígitos iguais
            bool todosIguais = true;
            for (int i = 1; i < 11; i++)
            {
                if (cpf[i] != cpf[0])
                {
                    todosIguais = false;
                    break;
                }
            }
            if (todosIguais)
                return false;

            int soma = 0;
            for (int i = 0; i < 9; i++)
                soma += (cpf[i] - '0') * (10 - i);

            int resto = soma % 11;
            int digito1 = resto < 2 ? 0 : 11 - resto;

            if ((cpf[9] - '0') != digito1)
                return false;

            soma = 0;
            for (int i = 0; i < 10; i++)
                soma += (cpf[i] - '0') * (11 - i);

            resto = soma % 11;
            int digito2 = resto < 2 ? 0 : 11 - resto;

            return (cpf[10] - '0') == digito2;
        }

        private void NovoCad_Click(object sender, EventArgs e)
        {
            PrepararInclusao();
        }

        private void salvarCad_Click(object sender, EventArgs e)
        {
            if (modo == Rotina.Inclusao)
            {
                Db_loja cliente = CriarCliente();
                if (cliente == null) return;

                try
                {
                    if (!cliente.Incluir())
                        throw new InvalidOperationException("O cliente não foi cadastrado.");

                    repositorioCliente = cliente;
                    PreencherCliente(repositorioCliente);
                    PrepararConsulta(true);
                    MessageBox.Show(this, "Cliente incluído com sucesso! Código gerado: " + cliente.Cd_Cliente,
                        "Inclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ExibirErroCliente(ex);
                }
            }
            else if (modo == Rotina.Alteracao)
            {
                if (!clienteCarregado)
                {
                    MessageBox.Show(this, "Consulte um cliente antes de alterar.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Db_loja cliente = CriarCliente();
                if (cliente == null) return;
                cliente.Cd_Cliente = repositorioCliente.Cd_Cliente;

                try
                {
                    if (!cliente.Alterar())
                        throw new InvalidOperationException("O cliente não foi encontrado para alteração.");

                    repositorioCliente = cliente;
                    PreencherCliente(repositorioCliente);
                    PrepararConsulta(true);
                    MessageBox.Show(this, "Cliente alterado com sucesso!",
                        "Alteração", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    ExibirErroCliente(ex);
                }
            }
        }

        private void consulCad_Click(object sender, EventArgs e)
        {
            if (modo != Rotina.Consulta)
                return;

            string textoBusca = (txtLocalizar.Text ?? string.Empty).Trim();
            int id;

            if (textoBusca.Length == 0)
            {
                try
                {
                    DataTable clientes = repositorioCliente.Listar();
                    int? selecionado = ConsultaRegistros.Abrir("Consultar clientes", clientes, "Cd_Cliente", this);
                    if (!selecionado.HasValue) return;
                    id = selecionado.Value;
                    txtLocalizar.Text = id.ToString();
                }
                catch (Exception ex)
                {
                    ExibirErroCliente(ex);
                    return;
                }
            }
            else if (!int.TryParse(textoBusca, out id) || id <= 0)
            {
                MostrarAvisoValidacao("Informe um código numérico válido maior que zero para pesquisar.", txtLocalizar);
                return;
            }

            try
            {
                Db_loja clienteTemp = new Db_loja();
                if (!clienteTemp.Consultar(id))
                {
                    PrepararConsulta(false);
                    MessageBox.Show(this, "Cliente não encontrado.", "Consulta", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtLocalizar.Focus();
                    txtLocalizar.SelectAll();
                    return;
                }

                repositorioCliente = clienteTemp;
                PreencherCliente(repositorioCliente);
                PrepararConsulta(true);
            }
            catch (Exception ex)
            {
                ExibirErroCliente(ex);
            }
        }

        private void altCad_Click(object sender, EventArgs e)
        {
            if (!clienteCarregado)
            {
                MessageBox.Show(this, "Consulte um cliente antes de alterar.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            PrepararAlteracao();
        }

        private void cancelarCad_Click(object sender, EventArgs e)
        {
            if (modo == Rotina.Inclusao)
            {
                PrepararConsulta(false);
                txtLocalizar.Focus();
            }
            else if (modo == Rotina.Alteracao)
            {
                PreencherCliente(repositorioCliente);
                PrepararConsulta(true);
            }
        }

        private void excluirCad_Click(object sender, EventArgs e)
        {
            if (modo != Rotina.Consulta || !clienteCarregado)
            {
                MessageBox.Show(this, "Consulte um cliente antes de excluí-lo.", "Validação", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string pergunta = "Deseja excluir o cliente " + repositorioCliente.Cd_Cliente + " — " + repositorioCliente.Nome + "?";
            if (MessageBox.Show(this, pergunta, "Confirmar exclusão", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            try
            {
                if (!repositorioCliente.Excluir())
                    throw new InvalidOperationException("O cliente não foi encontrado no banco de dados.");

                txtLocalizar.Clear();
                PrepararConsulta(false);
                MessageBox.Show(this, "Cliente excluído com sucesso.", "Exclusão", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                ExibirErroCliente(ex);
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (modo == Rotina.Inclusao || modo == Rotina.Alteracao)
            {
                if (PossuiAlteracoesNaoSalvas())
                {
                    DialogResult resposta = MessageBox.Show(
                        this,
                        "Existem alterações não salvas. Deseja realmente sair e descartar essas alterações?",
                        "Alterações não salvas",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning);

                    if (resposta != DialogResult.Yes)
                    {
                        e.Cancel = true;
                    }
                }
            }
        }

        private bool PossuiAlteracoesNaoSalvas()
        {
            if (modo == Rotina.Inclusao)
            {
                return !string.IsNullOrWhiteSpace(nomeCliente.Text)
                    || !string.IsNullOrWhiteSpace(emailCliente.Text)
                    || !string.IsNullOrWhiteSpace(TelefoneCliente.Text);
            }

            if (modo == Rotina.Alteracao)
            {
                return !string.Equals((nomeCliente.Text ?? "").Trim(), repositorioCliente.Nome)
                    || !string.Equals((emailCliente.Text ?? "").Trim(), repositorioCliente.Email)
                    || !string.Equals((TelefoneCliente.Text ?? "").Trim(), repositorioCliente.Telefone);
            }

            return false;
        }

        private void categoriasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmCategoria().Show();
        }

        private void produtosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmProduto().Show();
        }

        private void realizarVendaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new FrmVenda().Show();
        }

        private void horizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (IsMdiContainer) LayoutMdi(MdiLayout.Cascade);
            else MessageBox.Show(this, "As janelas são abertas separadamente neste projeto.", "Janelas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void horizontalToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            if (IsMdiContainer) LayoutMdi(MdiLayout.TileHorizontal);
            else MessageBox.Show(this, "As janelas são abertas separadamente neste projeto.", "Janelas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void verticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (IsMdiContainer) LayoutMdi(MdiLayout.TileVertical);
            else MessageBox.Show(this, "As janelas são abertas separadamente neste projeto.", "Janelas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void fecharTodasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form child in MdiChildren) child.Close();
        }

        private void listaDeJanelasAtivasToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string janelas = string.Empty;

            foreach (Form form in Application.OpenForms)
            {
                if (form != this && form.Visible)
                {
                    janelas += form.Text + Environment.NewLine;
                }
            }

            MessageBox.Show(
                janelas.Length == 0 ? "Nenhuma janela ativa." : "Janelas abertas:" + Environment.NewLine + janelas,
                "Janelas Ativas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void sairToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void sobreToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sistema de Vendas\n\nDesenvolvido por:\n- Yuri Corrêa\n- Henrique Suarez\n Brenno Nielso\nVersão 2.0",
                "Sobre", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void clientesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Activate();
            txtLocalizar.Focus();
        }

        private static string ValorCombo(ComboBox combo)
        {
            return combo.SelectedItem == null ? string.Empty : combo.SelectedItem.ToString().Trim();
        }

        private static void SelecionarCombo(ComboBox combo, string valor)
        {
            combo.SelectedIndex = -1;
            for (int i = 0; i < combo.Items.Count; i++)
            {
                if (string.Equals(combo.Items[i].ToString().Trim(), (valor ?? string.Empty).Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    combo.SelectedIndex = i;
                    return;
                }
            }
        }

        private static string SomenteDigitos(string valor)
        {
            if (string.IsNullOrEmpty(valor)) return string.Empty;
            string resultado = string.Empty;
            foreach (char caractere in valor)
                if (char.IsDigit(caractere)) resultado += caractere;
            return resultado;
        }

        private void ExibirErroCliente(Exception ex)
        {
            MessageBox.Show(this, "Não foi possível concluir a operação no banco de dados.\n\nDetalhes: " + ex.Message,
                "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void LimparCad_Click(object sender, EventArgs e)
        {
            cancelarCad_Click(sender, e);
        }

        private void TelefoneCliente_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
