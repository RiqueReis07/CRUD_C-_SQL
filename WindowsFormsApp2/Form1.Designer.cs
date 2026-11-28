namespace projetoIndex
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Windows Form Designer

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.cadastrosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.clientesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.categoriasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.produtosToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.vendasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.realizarVendaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.janelasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.organizarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascataToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.horizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.verticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.fecharTodasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.listaDeJanelasAtivasToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sistemaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sobreToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.sairToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.groupCliente = new System.Windows.Forms.GroupBox();
            this.rg_mask = new System.Windows.Forms.MaskedTextBox();
            this.cpf_mask = new System.Windows.Forms.MaskedTextBox();
            this.cep_mask = new System.Windows.Forms.MaskedTextBox();
            this.uf = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.UF_RGlabel = new System.Windows.Forms.ComboBox();
            this.ComplementoCliente = new System.Windows.Forms.TextBox();
            this.NumeroCliente = new System.Windows.Forms.TextBox();
            this.RuaCliente = new System.Windows.Forms.TextBox();
            this.BairroCliente = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.TelefoneCliente = new System.Windows.Forms.TextBox();
            this.cidadeCliente = new System.Windows.Forms.TextBox();
            this.nomeCliente = new System.Windows.Forms.TextBox();
            this.codCliente = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.groupSituacao = new System.Windows.Forms.GroupBox();
            this.CreditoSituacao = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.statusSituacao = new System.Windows.Forms.ComboBox();
            this.consulCad = new System.Windows.Forms.Button();
            this.fecharCad = new System.Windows.Forms.Button();
            this.LimparCad = new System.Windows.Forms.Button();
            this.altCad = new System.Windows.Forms.Button();
            this.salvarCad = new System.Windows.Forms.Button();
            this.NovoCad = new System.Windows.Forms.Button();
            this.GroupBtn = new System.Windows.Forms.GroupBox();
            this.menuStrip1.SuspendLayout();
            this.groupCliente.SuspendLayout();
            this.groupSituacao.SuspendLayout();
            this.GroupBtn.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.SeaShell;
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(19, 19);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cadastrosToolStripMenuItem,
            this.vendasToolStripMenuItem,
            this.janelasToolStripMenuItem,
            this.sistemaToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(5, 1, 0, 1);
            this.menuStrip1.Size = new System.Drawing.Size(1266, 24);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // cadastrosToolStripMenuItem
            // 
            this.cadastrosToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.clientesToolStripMenuItem,
            this.categoriasToolStripMenuItem,
            this.produtosToolStripMenuItem});
            this.cadastrosToolStripMenuItem.Name = "cadastrosToolStripMenuItem";
            this.cadastrosToolStripMenuItem.Size = new System.Drawing.Size(71, 22);
            this.cadastrosToolStripMenuItem.Text = "Cadastros";
            // 
            // clientesToolStripMenuItem
            // 
            this.clientesToolStripMenuItem.Name = "clientesToolStripMenuItem";
            this.clientesToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.clientesToolStripMenuItem.Text = "Clientes";
            // 
            // categoriasToolStripMenuItem
            // 
            this.categoriasToolStripMenuItem.Name = "categoriasToolStripMenuItem";
            this.categoriasToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.categoriasToolStripMenuItem.Text = "Categorias";
            this.categoriasToolStripMenuItem.Click += new System.EventHandler(this.categoriasToolStripMenuItem_Click);
            // 
            // produtosToolStripMenuItem
            // 
            this.produtosToolStripMenuItem.Name = "produtosToolStripMenuItem";
            this.produtosToolStripMenuItem.Size = new System.Drawing.Size(130, 22);
            this.produtosToolStripMenuItem.Text = "Produtos";
            this.produtosToolStripMenuItem.Click += new System.EventHandler(this.produtosToolStripMenuItem_Click);
            // 
            // vendasToolStripMenuItem
            // 
            this.vendasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.realizarVendaToolStripMenuItem});
            this.vendasToolStripMenuItem.Name = "vendasToolStripMenuItem";
            this.vendasToolStripMenuItem.Size = new System.Drawing.Size(56, 22);
            this.vendasToolStripMenuItem.Text = "Vendas";
            // 
            // realizarVendaToolStripMenuItem
            // 
            this.realizarVendaToolStripMenuItem.Name = "realizarVendaToolStripMenuItem";
            this.realizarVendaToolStripMenuItem.Size = new System.Drawing.Size(149, 22);
            this.realizarVendaToolStripMenuItem.Text = "Realizar Venda";
            this.realizarVendaToolStripMenuItem.Click += new System.EventHandler(this.realizarVendaToolStripMenuItem_Click);
            // 
            // janelasToolStripMenuItem
            // 
            this.janelasToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.organizarToolStripMenuItem,
            this.listaDeJanelasAtivasToolStripMenuItem});
            this.janelasToolStripMenuItem.Name = "janelasToolStripMenuItem";
            this.janelasToolStripMenuItem.Size = new System.Drawing.Size(56, 22);
            this.janelasToolStripMenuItem.Text = "Janelas";
            // 
            // organizarToolStripMenuItem
            // 
            this.organizarToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cascataToolStripMenuItem,
            this.horizontalToolStripMenuItem,
            this.verticalToolStripMenuItem,
            this.fecharTodasToolStripMenuItem});
            this.organizarToolStripMenuItem.Name = "organizarToolStripMenuItem";
            this.organizarToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.organizarToolStripMenuItem.Text = "Organizar";
            // 
            // cascataToolStripMenuItem
            // 
            this.cascataToolStripMenuItem.Checked = true;
            this.cascataToolStripMenuItem.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cascataToolStripMenuItem.Name = "cascataToolStripMenuItem";
            this.cascataToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.cascataToolStripMenuItem.Text = "Cascata";
            this.cascataToolStripMenuItem.Click += new System.EventHandler(this.horizontalToolStripMenuItem_Click);
            // 
            // horizontalToolStripMenuItem
            // 
            this.horizontalToolStripMenuItem.Name = "horizontalToolStripMenuItem";
            this.horizontalToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.horizontalToolStripMenuItem.Text = "Horizontal";
            this.horizontalToolStripMenuItem.Click += new System.EventHandler(this.horizontalToolStripMenuItem_Click_1);
            // 
            // verticalToolStripMenuItem
            // 
            this.verticalToolStripMenuItem.Name = "verticalToolStripMenuItem";
            this.verticalToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.verticalToolStripMenuItem.Text = "Vertical";
            this.verticalToolStripMenuItem.Click += new System.EventHandler(this.verticalToolStripMenuItem_Click);
            // 
            // fecharTodasToolStripMenuItem
            // 
            this.fecharTodasToolStripMenuItem.Name = "fecharTodasToolStripMenuItem";
            this.fecharTodasToolStripMenuItem.Size = new System.Drawing.Size(144, 22);
            this.fecharTodasToolStripMenuItem.Text = "Fechar todas ";
            this.fecharTodasToolStripMenuItem.Click += new System.EventHandler(this.fecharTodasToolStripMenuItem_Click);
            // 
            // listaDeJanelasAtivasToolStripMenuItem
            // 
            this.listaDeJanelasAtivasToolStripMenuItem.Name = "listaDeJanelasAtivasToolStripMenuItem";
            this.listaDeJanelasAtivasToolStripMenuItem.Size = new System.Drawing.Size(186, 22);
            this.listaDeJanelasAtivasToolStripMenuItem.Text = "Lista de janelas ativas";
            this.listaDeJanelasAtivasToolStripMenuItem.Click += new System.EventHandler(this.listaDeJanelasAtivasToolStripMenuItem_Click);
            // 
            // sistemaToolStripMenuItem
            // 
            this.sistemaToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.sobreToolStripMenuItem,
            this.sairToolStripMenuItem});
            this.sistemaToolStripMenuItem.Name = "sistemaToolStripMenuItem";
            this.sistemaToolStripMenuItem.Size = new System.Drawing.Size(60, 22);
            this.sistemaToolStripMenuItem.Text = "Sistema";
            // 
            // sobreToolStripMenuItem
            // 
            this.sobreToolStripMenuItem.Name = "sobreToolStripMenuItem";
            this.sobreToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
            this.sobreToolStripMenuItem.Text = "Sobre";
            this.sobreToolStripMenuItem.Click += new System.EventHandler(this.sobreToolStripMenuItem_Click);
            // 
            // sairToolStripMenuItem
            // 
            this.sairToolStripMenuItem.Name = "sairToolStripMenuItem";
            this.sairToolStripMenuItem.Size = new System.Drawing.Size(104, 22);
            this.sairToolStripMenuItem.Text = "Sair";
            this.sairToolStripMenuItem.Click += new System.EventHandler(this.sairToolStripMenuItem_Click);
            // 
            // groupCliente
            // 
            this.groupCliente.Controls.Add(this.rg_mask);
            this.groupCliente.Controls.Add(this.cpf_mask);
            this.groupCliente.Controls.Add(this.cep_mask);
            this.groupCliente.Controls.Add(this.uf);
            this.groupCliente.Controls.Add(this.label14);
            this.groupCliente.Controls.Add(this.UF_RGlabel);
            this.groupCliente.Controls.Add(this.ComplementoCliente);
            this.groupCliente.Controls.Add(this.NumeroCliente);
            this.groupCliente.Controls.Add(this.RuaCliente);
            this.groupCliente.Controls.Add(this.BairroCliente);
            this.groupCliente.Controls.Add(this.label10);
            this.groupCliente.Controls.Add(this.TelefoneCliente);
            this.groupCliente.Controls.Add(this.cidadeCliente);
            this.groupCliente.Controls.Add(this.nomeCliente);
            this.groupCliente.Controls.Add(this.codCliente);
            this.groupCliente.Controls.Add(this.label12);
            this.groupCliente.Controls.Add(this.label11);
            this.groupCliente.Controls.Add(this.label9);
            this.groupCliente.Controls.Add(this.label8);
            this.groupCliente.Controls.Add(this.label7);
            this.groupCliente.Controls.Add(this.label6);
            this.groupCliente.Controls.Add(this.label5);
            this.groupCliente.Controls.Add(this.label4);
            this.groupCliente.Controls.Add(this.label3);
            this.groupCliente.Controls.Add(this.label2);
            this.groupCliente.Controls.Add(this.label1);
            this.groupCliente.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupCliente.Location = new System.Drawing.Point(9, 38);
            this.groupCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupCliente.Name = "groupCliente";
            this.groupCliente.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupCliente.Size = new System.Drawing.Size(655, 237);
            this.groupCliente.TabIndex = 1;
            this.groupCliente.TabStop = false;
            this.groupCliente.Text = "Cliente";
            // 
            // rg_mask
            // 
            this.rg_mask.Location = new System.Drawing.Point(221, 85);
            this.rg_mask.Margin = new System.Windows.Forms.Padding(2);
            this.rg_mask.Mask = "00.000.000-0";
            this.rg_mask.Name = "rg_mask";
            this.rg_mask.Size = new System.Drawing.Size(68, 20);
            this.rg_mask.TabIndex = 29;
            // 
            // cpf_mask
            // 
            this.cpf_mask.Location = new System.Drawing.Point(76, 84);
            this.cpf_mask.Margin = new System.Windows.Forms.Padding(2);
            this.cpf_mask.Mask = "000.000.000-00";
            this.cpf_mask.Name = "cpf_mask";
            this.cpf_mask.Size = new System.Drawing.Size(68, 20);
            this.cpf_mask.TabIndex = 28;
            // 
            // cep_mask
            // 
            this.cep_mask.Location = new System.Drawing.Point(76, 116);
            this.cep_mask.Margin = new System.Windows.Forms.Padding(2);
            this.cep_mask.Mask = "00000-000";
            this.cep_mask.Name = "cep_mask";
            this.cep_mask.Size = new System.Drawing.Size(68, 20);
            this.cep_mask.TabIndex = 27;
            // 
            // uf
            // 
            this.uf.FormattingEnabled = true;
            this.uf.Items.AddRange(new object[] {
            "AC",
            "AP ",
            "AM ",
            "PA",
            "RO",
            "RR",
            "TO ",
            "AL ",
            "BA ",
            "CE ",
            "MA",
            "PB ",
            "PE ",
            "PI",
            "RN",
            "SE",
            "DF",
            "GO ",
            "MT",
            "MS",
            "ES ",
            "MG",
            "RJ",
            "SP",
            "PR ",
            "RS",
            "SC "});
            this.uf.Location = new System.Drawing.Point(598, 117);
            this.uf.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.uf.Name = "uf";
            this.uf.Size = new System.Drawing.Size(44, 21);
            this.uf.TabIndex = 26;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label14.Location = new System.Drawing.Point(350, 84);
            this.label14.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(51, 17);
            this.label14.TabIndex = 25;
            this.label14.Text = "UF RG";
            // 
            // UF_RGlabel
            // 
            this.UF_RGlabel.FormattingEnabled = true;
            this.UF_RGlabel.Items.AddRange(new object[] {
            "AC",
            "AP ",
            "AM ",
            "PA",
            "RO",
            "RR",
            "TO ",
            "AL ",
            "BA ",
            "CE ",
            "MA",
            "PB ",
            "PE ",
            "PI",
            "RN",
            "SE",
            "DF",
            "GO ",
            "MT",
            "MS",
            "ES ",
            "MG",
            "RJ",
            "SP",
            "PR ",
            "RS",
            "SC "});
            this.UF_RGlabel.Location = new System.Drawing.Point(408, 84);
            this.UF_RGlabel.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.UF_RGlabel.Name = "UF_RGlabel";
            this.UF_RGlabel.Size = new System.Drawing.Size(92, 21);
            this.UF_RGlabel.TabIndex = 24;
            // 
            // ComplementoCliente
            // 
            this.ComplementoCliente.Location = new System.Drawing.Point(259, 150);
            this.ComplementoCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.ComplementoCliente.Name = "ComplementoCliente";
            this.ComplementoCliente.Size = new System.Drawing.Size(87, 20);
            this.ComplementoCliente.TabIndex = 23;
            // 
            // NumeroCliente
            // 
            this.NumeroCliente.Location = new System.Drawing.Point(79, 149);
            this.NumeroCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.NumeroCliente.Name = "NumeroCliente";
            this.NumeroCliente.Size = new System.Drawing.Size(65, 20);
            this.NumeroCliente.TabIndex = 22;
            // 
            // RuaCliente
            // 
            this.RuaCliente.Location = new System.Drawing.Point(421, 120);
            this.RuaCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.RuaCliente.Name = "RuaCliente";
            this.RuaCliente.Size = new System.Drawing.Size(126, 20);
            this.RuaCliente.TabIndex = 21;
            // 
            // BairroCliente
            // 
            this.BairroCliente.Location = new System.Drawing.Point(222, 118);
            this.BairroCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.BairroCliente.Name = "BairroCliente";
            this.BairroCliente.Size = new System.Drawing.Size(125, 20);
            this.BairroCliente.TabIndex = 20;
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label10.Location = new System.Drawing.Point(159, 151);
            this.label10.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(94, 17);
            this.label10.TabIndex = 9;
            this.label10.Text = "Complemento";
            // 
            // TelefoneCliente
            // 
            this.TelefoneCliente.Location = new System.Drawing.Point(520, 45);
            this.TelefoneCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.TelefoneCliente.Name = "TelefoneCliente";
            this.TelefoneCliente.Size = new System.Drawing.Size(115, 20);
            this.TelefoneCliente.TabIndex = 16;
            // 
            // cidadeCliente
            // 
            this.cidadeCliente.Location = new System.Drawing.Point(421, 151);
            this.cidadeCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.cidadeCliente.Name = "cidadeCliente";
            this.cidadeCliente.Size = new System.Drawing.Size(141, 20);
            this.cidadeCliente.TabIndex = 14;
            // 
            // nomeCliente
            // 
            this.nomeCliente.Location = new System.Drawing.Point(275, 44);
            this.nomeCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.nomeCliente.MaxLength = 70;
            this.nomeCliente.Name = "nomeCliente";
            this.nomeCliente.Size = new System.Drawing.Size(161, 20);
            this.nomeCliente.TabIndex = 13;
            // 
            // codCliente
            // 
            this.codCliente.Location = new System.Drawing.Point(145, 42);
            this.codCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.codCliente.Name = "codCliente";
            this.codCliente.Size = new System.Drawing.Size(65, 20);
            this.codCliente.TabIndex = 12;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label12.Location = new System.Drawing.Point(169, 83);
            this.label12.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(29, 17);
            this.label12.TabIndex = 11;
            this.label12.Text = "RG";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label11.Location = new System.Drawing.Point(166, 116);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(46, 17);
            this.label11.TabIndex = 10;
            this.label11.Text = "Bairro";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label9.Location = new System.Drawing.Point(17, 148);
            this.label9.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(58, 17);
            this.label9.TabIndex = 8;
            this.label9.Text = "Número";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Location = new System.Drawing.Point(373, 119);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(37, 17);
            this.label8.TabIndex = 7;
            this.label8.Text = "RUA";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(364, 151);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(52, 17);
            this.label7.TabIndex = 6;
            this.label7.Text = "Cidade";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(452, 44);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(64, 17);
            this.label6.TabIndex = 5;
            this.label6.Text = "Telefone";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(17, 118);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(35, 17);
            this.label5.TabIndex = 4;
            this.label5.Text = "CEP";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(17, 83);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(34, 17);
            this.label4.TabIndex = 3;
            this.label4.Text = "CPF";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(567, 119);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 17);
            this.label3.TabIndex = 2;
            this.label3.Text = "UF";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(219, 43);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(45, 17);
            this.label2.TabIndex = 1;
            this.label2.Text = "Nome";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(21, 42);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Código do Cliente";
            // 
            // groupSituacao
            // 
            this.groupSituacao.Controls.Add(this.CreditoSituacao);
            this.groupSituacao.Controls.Add(this.label13);
            this.groupSituacao.Controls.Add(this.statusSituacao);
            this.groupSituacao.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.groupSituacao.Location = new System.Drawing.Point(9, 315);
            this.groupSituacao.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupSituacao.Name = "groupSituacao";
            this.groupSituacao.Padding = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.groupSituacao.Size = new System.Drawing.Size(581, 92);
            this.groupSituacao.TabIndex = 2;
            this.groupSituacao.TabStop = false;
            this.groupSituacao.Text = "Situação";
            // 
            // CreditoSituacao
            // 
            this.CreditoSituacao.Location = new System.Drawing.Point(259, 33);
            this.CreditoSituacao.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.CreditoSituacao.Name = "CreditoSituacao";
            this.CreditoSituacao.Size = new System.Drawing.Size(115, 20);
            this.CreditoSituacao.TabIndex = 26;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label13.Location = new System.Drawing.Point(127, 34);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(114, 17);
            this.label13.TabIndex = 25;
            this.label13.Text = "Limite de Crédito";
            // 
            // statusSituacao
            // 
            this.statusSituacao.FormattingEnabled = true;
            this.statusSituacao.Location = new System.Drawing.Point(8, 32);
            this.statusSituacao.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.statusSituacao.Name = "statusSituacao";
            this.statusSituacao.Size = new System.Drawing.Size(92, 21);
            this.statusSituacao.TabIndex = 25;
            this.statusSituacao.Text = "Status";
            // 
            // consulCad
            // 
            this.consulCad.Location = new System.Drawing.Point(140, 23);
            this.consulCad.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.consulCad.Name = "consulCad";
            this.consulCad.Size = new System.Drawing.Size(83, 19);
            this.consulCad.TabIndex = 3;
            this.consulCad.Text = "CONSULTAR";
            this.consulCad.UseVisualStyleBackColor = true;
            // 
            // fecharCad
            // 
            this.fecharCad.Location = new System.Drawing.Point(392, 23);
            this.fecharCad.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.fecharCad.Name = "fecharCad";
            this.fecharCad.Size = new System.Drawing.Size(60, 19);
            this.fecharCad.TabIndex = 4;
            this.fecharCad.Text = "FECHAR";
            this.fecharCad.UseVisualStyleBackColor = true;
            // 
            // LimparCad
            // 
            this.LimparCad.Location = new System.Drawing.Point(314, 23);
            this.LimparCad.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.LimparCad.Name = "LimparCad";
            this.LimparCad.Size = new System.Drawing.Size(65, 19);
            this.LimparCad.TabIndex = 5;
            this.LimparCad.Text = "LIMPAR";
            this.LimparCad.UseVisualStyleBackColor = true;
            this.LimparCad.Click += new System.EventHandler(this.LimparCad_Click);
            // 
            // altCad
            // 
            this.altCad.Location = new System.Drawing.Point(234, 23);
            this.altCad.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.altCad.Name = "altCad";
            this.altCad.Size = new System.Drawing.Size(70, 19);
            this.altCad.TabIndex = 6;
            this.altCad.Text = "ALTERAR";
            this.altCad.UseVisualStyleBackColor = true;
            // 
            // salvarCad
            // 
            this.salvarCad.Location = new System.Drawing.Point(77, 23);
            this.salvarCad.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.salvarCad.Name = "salvarCad";
            this.salvarCad.Size = new System.Drawing.Size(56, 19);
            this.salvarCad.TabIndex = 7;
            this.salvarCad.Text = "SALVAR";
            this.salvarCad.UseVisualStyleBackColor = true;
            // 
            // NovoCad
            // 
            this.NovoCad.Location = new System.Drawing.Point(11, 23);
            this.NovoCad.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.NovoCad.Name = "NovoCad";
            this.NovoCad.Size = new System.Drawing.Size(56, 19);
            this.NovoCad.TabIndex = 8;
            this.NovoCad.Text = "NOVO";
            this.NovoCad.UseVisualStyleBackColor = true;
            // 
            // GroupBtn
            // 
            this.GroupBtn.BackColor = System.Drawing.Color.SteelBlue;
            this.GroupBtn.Controls.Add(this.altCad);
            this.GroupBtn.Controls.Add(this.salvarCad);
            this.GroupBtn.Controls.Add(this.LimparCad);
            this.GroupBtn.Controls.Add(this.fecharCad);
            this.GroupBtn.Controls.Add(this.NovoCad);
            this.GroupBtn.Controls.Add(this.consulCad);
            this.GroupBtn.Location = new System.Drawing.Point(9, 450);
            this.GroupBtn.Margin = new System.Windows.Forms.Padding(2);
            this.GroupBtn.Name = "GroupBtn";
            this.GroupBtn.Padding = new System.Windows.Forms.Padding(2);
            this.GroupBtn.Size = new System.Drawing.Size(667, 53);
            this.GroupBtn.TabIndex = 9;
            this.GroupBtn.TabStop = false;
            this.GroupBtn.Text = "groupBox1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1266, 557);
            this.Controls.Add(this.GroupBtn);
            this.Controls.Add(this.groupSituacao);
            this.Controls.Add(this.groupCliente);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.groupCliente.ResumeLayout(false);
            this.groupCliente.PerformLayout();
            this.groupSituacao.ResumeLayout(false);
            this.groupSituacao.PerformLayout();
            this.GroupBtn.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem cadastrosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem clientesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem categoriasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem produtosToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem vendasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem realizarVendaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem janelasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem organizarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascataToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sistemaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem horizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem verticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sobreToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem sairToolStripMenuItem;
        private System.Windows.Forms.GroupBox groupCliente;
        private System.Windows.Forms.GroupBox groupSituacao;
        private System.Windows.Forms.Button consulCad;
        private System.Windows.Forms.Button fecharCad;
        private System.Windows.Forms.Button LimparCad;
        private System.Windows.Forms.Button altCad;
        private System.Windows.Forms.Button salvarCad;
        private System.Windows.Forms.Button NovoCad;
        private System.Windows.Forms.ToolStripMenuItem fecharTodasToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem listaDeJanelasAtivasToolStripMenuItem;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox TelefoneCliente;
        private System.Windows.Forms.TextBox cidadeCliente;
        private System.Windows.Forms.TextBox nomeCliente;
        private System.Windows.Forms.TextBox codCliente;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox UF_RGlabel;
        private System.Windows.Forms.TextBox ComplementoCliente;
        private System.Windows.Forms.TextBox NumeroCliente;
        private System.Windows.Forms.TextBox RuaCliente;
        private System.Windows.Forms.TextBox BairroCliente;
        private System.Windows.Forms.ComboBox statusSituacao;
        private System.Windows.Forms.TextBox CreditoSituacao;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox uf;
        private System.Windows.Forms.MaskedTextBox rg_mask;
        private System.Windows.Forms.MaskedTextBox cpf_mask;
        private System.Windows.Forms.MaskedTextBox cep_mask;
        private System.Windows.Forms.GroupBox GroupBtn;
    }
}