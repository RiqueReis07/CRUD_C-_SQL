namespace projetoIndex
{
    partial class FrmProduto
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.NovoCad = new System.Windows.Forms.Button();
            this.salvarCad = new System.Windows.Forms.Button();
            this.altCad = new System.Windows.Forms.Button();
            this.excluirCad = new System.Windows.Forms.Button();
            this.fecharCad = new System.Windows.Forms.Button();
            this.consulCad = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.grade = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.grade)).BeginInit();
            this.SuspendLayout();
            // 
            // NovoCad
            // 
            this.NovoCad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.NovoCad.Location = new System.Drawing.Point(24, 594);
            this.NovoCad.Name = "NovoCad";
            this.NovoCad.Size = new System.Drawing.Size(94, 32);
            this.NovoCad.TabIndex = 5;
            this.NovoCad.Text = "NOVO";
            this.NovoCad.UseVisualStyleBackColor = true;
            // 
            // salvarCad
            // 
            this.salvarCad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.salvarCad.Location = new System.Drawing.Point(130, 594);
            this.salvarCad.Name = "salvarCad";
            this.salvarCad.Size = new System.Drawing.Size(94, 32);
            this.salvarCad.TabIndex = 6;
            this.salvarCad.Text = "SALVAR";
            this.salvarCad.UseVisualStyleBackColor = true;
            // 
            // altCad
            // 
            this.altCad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.altCad.Location = new System.Drawing.Point(386, 594);
            this.altCad.Name = "altCad";
            this.altCad.Size = new System.Drawing.Size(105, 32);
            this.altCad.TabIndex = 8;
            this.altCad.Text = "ALTERAR";
            this.altCad.UseVisualStyleBackColor = true;
            // 
            // excluirCad
            // 
            this.excluirCad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.excluirCad.Location = new System.Drawing.Point(501, 594);
            this.excluirCad.Name = "excluirCad";
            this.excluirCad.Size = new System.Drawing.Size(105, 32);
            this.excluirCad.TabIndex = 9;
            this.excluirCad.Text = "EXCLUIR";
            this.excluirCad.UseVisualStyleBackColor = true;
            // 
            // fecharCad
            // 
            this.fecharCad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.fecharCad.Location = new System.Drawing.Point(616, 594);
            this.fecharCad.Name = "fecharCad";
            this.fecharCad.Size = new System.Drawing.Size(94, 32);
            this.fecharCad.TabIndex = 10;
            this.fecharCad.Text = "FECHAR";
            this.fecharCad.UseVisualStyleBackColor = true;
            // 
            // consulCad
            // 
            this.consulCad.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.consulCad.Location = new System.Drawing.Point(236, 594);
            this.consulCad.Name = "consulCad";
            this.consulCad.Size = new System.Drawing.Size(144, 32);
            this.consulCad.TabIndex = 7;
            this.consulCad.Text = "CONSULTAR";
            this.consulCad.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(24, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(191, 25);
            this.label1.TabIndex = 8;
            this.label1.Text = "Código do Produto";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(24, 65);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(68, 25);
            this.label2.TabIndex = 7;
            this.label2.Text = "Nome";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(24, 106);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 25);
            this.label3.TabIndex = 6;
            this.label3.Text = "Preço";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(24, 148);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(105, 25);
            this.label4.TabIndex = 5;
            this.label4.Text = "Categoria";
            // 
            // textBox1
            // 
            this.textBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.textBox1.Location = new System.Drawing.Point(219, 20);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(120, 31);
            this.textBox1.TabIndex = 1;
            // 
            // textBox2
            // 
            this.textBox2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.textBox2.Location = new System.Drawing.Point(120, 62);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(420, 31);
            this.textBox2.TabIndex = 2;
            // 
            // textBox3
            // 
            this.textBox3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.textBox3.Location = new System.Drawing.Point(120, 103);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(160, 31);
            this.textBox3.TabIndex = 3;
            // 
            // comboBox1
            // 
            this.comboBox1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.5F);
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(130, 145);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(320, 33);
            this.comboBox1.TabIndex = 4;
            // 
            // grade
            // 
            this.grade.AllowUserToAddRows = false;
            this.grade.AllowUserToDeleteRows = false;
            this.grade.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grade.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grade.BackgroundColor = System.Drawing.Color.White;
            this.grade.ColumnHeadersHeight = 34;
            this.grade.Location = new System.Drawing.Point(29, 203);
            this.grade.MultiSelect = false;
            this.grade.Name = "grade";
            this.grade.ReadOnly = true;
            this.grade.RowHeadersWidth = 62;
            this.grade.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grade.Size = new System.Drawing.Size(1066, 320);
            this.grade.TabIndex = 11;
            // 
            // FrmProduto
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(1231, 650);
            this.Controls.Add(this.grade);
            this.Controls.Add(this.comboBox1);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.NovoCad);
            this.Controls.Add(this.salvarCad);
            this.Controls.Add(this.altCad);
            this.Controls.Add(this.excluirCad);
            this.Controls.Add(this.fecharCad);
            this.Controls.Add(this.consulCad);
            this.Name = "FrmProduto";
            this.Text = "Cadastro de Produtos";
            ((System.ComponentModel.ISupportInitialize)(this.grade)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button NovoCad;
        private System.Windows.Forms.Button salvarCad;
        private System.Windows.Forms.Button altCad;
        private System.Windows.Forms.Button excluirCad;
        private System.Windows.Forms.Button fecharCad;
        private System.Windows.Forms.Button consulCad;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.DataGridView grade;
    }
}