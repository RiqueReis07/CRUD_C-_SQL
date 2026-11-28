namespace projetoIndex
{
    partial class FrmVenda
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.addItem = new System.Windows.Forms.Button();
            this.remItem = new System.Windows.Forms.Button();
            this.fecharCad = new System.Windows.Forms.Button();
            this.salvVenda = new System.Windows.Forms.Button();
            this.cancelarVenda = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.comboProduto = new System.Windows.Forms.ComboBox();
            this.comboCliente = new System.Windows.Forms.ComboBox();
            this.dateVenda = new System.Windows.Forms.DateTimePicker();
            this.cdVenda = new System.Windows.Forms.TextBox();
            this.txtQuantidade = new System.Windows.Forms.TextBox();
            this.txtPrecoUnit = new System.Windows.Forms.TextBox();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.txtTotaldeVendas = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // addItem
            // 
            this.addItem.Location = new System.Drawing.Point(8, 321);
            this.addItem.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.addItem.Name = "addItem";
            this.addItem.Size = new System.Drawing.Size(103, 19);
            this.addItem.TabIndex = 12;
            this.addItem.Text = "ADICIONAR ITEM";
            this.addItem.UseVisualStyleBackColor = true;
            // 
            // remItem
            // 
            this.remItem.Location = new System.Drawing.Point(115, 321);
            this.remItem.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.remItem.Name = "remItem";
            this.remItem.Size = new System.Drawing.Size(99, 19);
            this.remItem.TabIndex = 11;
            this.remItem.Text = "REMOVER ITEM";
            this.remItem.UseVisualStyleBackColor = true;
            // 
            // fecharCad
            // 
            this.fecharCad.Location = new System.Drawing.Point(403, 320);
            this.fecharCad.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.fecharCad.Name = "fecharCad";
            this.fecharCad.Size = new System.Drawing.Size(68, 20);
            this.fecharCad.TabIndex = 10;
            this.fecharCad.Text = "FECHAR";
            this.fecharCad.UseVisualStyleBackColor = true;
            // 
            // salvVenda
            // 
            this.salvVenda.Location = new System.Drawing.Point(218, 321);
            this.salvVenda.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.salvVenda.Name = "salvVenda";
            this.salvVenda.Size = new System.Drawing.Size(94, 19);
            this.salvVenda.TabIndex = 9;
            this.salvVenda.Text = "SALVAR VENDA";
            this.salvVenda.UseVisualStyleBackColor = true;
            // 
            // cancelarVenda
            // 
            this.cancelarVenda.Location = new System.Drawing.Point(316, 320);
            this.cancelarVenda.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.cancelarVenda.Name = "cancelarVenda";
            this.cancelarVenda.Size = new System.Drawing.Size(83, 20);
            this.cancelarVenda.TabIndex = 13;
            this.cancelarVenda.Text = "CANCELAR";
            this.cancelarVenda.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.26957F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label1.Location = new System.Drawing.Point(121, 51);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(128, 20);
            this.label1.TabIndex = 14;
            this.label1.Text = "Código da venda";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.26957F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(120, 77);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(113, 20);
            this.label2.TabIndex = 15;
            this.label2.Text = "Data da venda";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.26957F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(120, 107);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(58, 20);
            this.label3.TabIndex = 16;
            this.label3.Text = "Cliente";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.26957F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label4.Location = new System.Drawing.Point(120, 136);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(65, 20);
            this.label4.TabIndex = 17;
            this.label4.Text = "Produto";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.26957F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label5.Location = new System.Drawing.Point(120, 162);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(92, 20);
            this.label5.TabIndex = 18;
            this.label5.Text = "Quantidade";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.26957F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label6.Location = new System.Drawing.Point(120, 190);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(106, 20);
            this.label6.TabIndex = 19;
            this.label6.Text = "Preço unitário";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.26957F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label7.Location = new System.Drawing.Point(120, 218);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(69, 20);
            this.label7.TabIndex = 20;
            this.label7.Text = "Subtotal";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 11.26957F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label8.Location = new System.Drawing.Point(120, 246);
            this.label8.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(113, 20);
            this.label8.TabIndex = 21;
            this.label8.Text = "Total da venda";
            // 
            // comboProduto
            // 
            this.comboProduto.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboProduto.FormattingEnabled = true;
            this.comboProduto.Location = new System.Drawing.Point(215, 133);
            this.comboProduto.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.comboProduto.Name = "comboProduto";
            this.comboProduto.Size = new System.Drawing.Size(162, 24);
            this.comboProduto.TabIndex = 22;
            // 
            // comboCliente
            // 
            this.comboCliente.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboCliente.FormattingEnabled = true;
            this.comboCliente.Location = new System.Drawing.Point(215, 104);
            this.comboCliente.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.comboCliente.Name = "comboCliente";
            this.comboCliente.Size = new System.Drawing.Size(162, 24);
            this.comboCliente.TabIndex = 23;
            // 
            // dateVenda
            // 
            this.dateVenda.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateVenda.Location = new System.Drawing.Point(232, 77);
            this.dateVenda.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.dateVenda.Name = "dateVenda";
            this.dateVenda.Size = new System.Drawing.Size(145, 23);
            this.dateVenda.TabIndex = 24;
            // 
            // cdVenda
            // 
            this.cdVenda.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cdVenda.Location = new System.Drawing.Point(255, 52);
            this.cdVenda.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.cdVenda.Name = "cdVenda";
            this.cdVenda.Size = new System.Drawing.Size(122, 23);
            this.cdVenda.TabIndex = 25;
            // 
            // txtQuantidade
            // 
            this.txtQuantidade.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtQuantidade.Location = new System.Drawing.Point(215, 162);
            this.txtQuantidade.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtQuantidade.Name = "txtQuantidade";
            this.txtQuantidade.Size = new System.Drawing.Size(162, 23);
            this.txtQuantidade.TabIndex = 26;
            // 
            // txtPrecoUnit
            // 
            this.txtPrecoUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtPrecoUnit.Location = new System.Drawing.Point(232, 190);
            this.txtPrecoUnit.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtPrecoUnit.Name = "txtPrecoUnit";
            this.txtPrecoUnit.Size = new System.Drawing.Size(145, 23);
            this.txtPrecoUnit.TabIndex = 27;
            // 
            // txtSubtotal
            // 
            this.txtSubtotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSubtotal.Location = new System.Drawing.Point(215, 218);
            this.txtSubtotal.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.Size = new System.Drawing.Size(162, 23);
            this.txtSubtotal.TabIndex = 28;
            // 
            // txtTotaldeVendas
            // 
            this.txtTotaldeVendas.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.01739F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotaldeVendas.Location = new System.Drawing.Point(239, 246);
            this.txtTotaldeVendas.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.txtTotaldeVendas.Name = "txtTotaldeVendas";
            this.txtTotaldeVendas.Size = new System.Drawing.Size(139, 23);
            this.txtTotaldeVendas.TabIndex = 29;
            // 
            // FrmVenda
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(553, 351);
            this.Controls.Add(this.txtTotaldeVendas);
            this.Controls.Add(this.txtSubtotal);
            this.Controls.Add(this.txtPrecoUnit);
            this.Controls.Add(this.txtQuantidade);
            this.Controls.Add(this.cdVenda);
            this.Controls.Add(this.dateVenda);
            this.Controls.Add(this.comboCliente);
            this.Controls.Add(this.comboProduto);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cancelarVenda);
            this.Controls.Add(this.addItem);
            this.Controls.Add(this.remItem);
            this.Controls.Add(this.fecharCad);
            this.Controls.Add(this.salvVenda);
            this.Margin = new System.Windows.Forms.Padding(2, 3, 2, 3);
            this.Name = "FrmVenda";
            this.Text = "FrmVenda";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button addItem;
        private System.Windows.Forms.Button remItem;
        private System.Windows.Forms.Button fecharCad;
        private System.Windows.Forms.Button salvVenda;
        private System.Windows.Forms.Button cancelarVenda;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.ComboBox comboProduto;
        private System.Windows.Forms.ComboBox comboCliente;
        private System.Windows.Forms.DateTimePicker dateVenda;
        private System.Windows.Forms.TextBox cdVenda;
        private System.Windows.Forms.TextBox txtQuantidade;
        private System.Windows.Forms.TextBox txtPrecoUnit;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.TextBox txtTotaldeVendas;
    }
}