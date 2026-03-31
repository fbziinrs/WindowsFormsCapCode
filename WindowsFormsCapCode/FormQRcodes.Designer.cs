namespace WindowsFormsCapCode
{
    partial class FormQRcodes
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblNúmerodeIdentificação = new System.Windows.Forms.Label();
            this.lblDatadegeração = new System.Windows.Forms.Label();
            this.lblValidade = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.txtValidade = new System.Windows.Forms.TextBox();
            this.txtData = new System.Windows.Forms.TextBox();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.btnLimpar = new System.Windows.Forms.Button();
            this.btnCadastrar = new System.Windows.Forms.Button();
            this.btnVoltar = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblNúmerodeIdentificação
            // 
            this.lblNúmerodeIdentificação.AutoSize = true;
            this.lblNúmerodeIdentificação.ForeColor = System.Drawing.Color.White;
            this.lblNúmerodeIdentificação.Location = new System.Drawing.Point(12, 70);
            this.lblNúmerodeIdentificação.Name = "lblNúmerodeIdentificação";
            this.lblNúmerodeIdentificação.Size = new System.Drawing.Size(123, 13);
            this.lblNúmerodeIdentificação.TabIndex = 0;
            this.lblNúmerodeIdentificação.Text = "Número de Identificação";
            // 
            // lblDatadegeração
            // 
            this.lblDatadegeração.AutoSize = true;
            this.lblDatadegeração.ForeColor = System.Drawing.Color.White;
            this.lblDatadegeração.Location = new System.Drawing.Point(210, 70);
            this.lblDatadegeração.Name = "lblDatadegeração";
            this.lblDatadegeração.Size = new System.Drawing.Size(87, 13);
            this.lblDatadegeração.TabIndex = 1;
            this.lblDatadegeração.Text = "Data de geração";
            // 
            // lblValidade
            // 
            this.lblValidade.AutoSize = true;
            this.lblValidade.ForeColor = System.Drawing.Color.White;
            this.lblValidade.Location = new System.Drawing.Point(12, 158);
            this.lblValidade.Name = "lblValidade";
            this.lblValidade.Size = new System.Drawing.Size(48, 13);
            this.lblValidade.TabIndex = 2;
            this.lblValidade.Text = "Validade";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(210, 158);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(37, 13);
            this.lblStatus.TabIndex = 3;
            this.lblStatus.Text = "Status";
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(15, 86);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(157, 20);
            this.txtNumero.TabIndex = 4;
            // 
            // txtValidade
            // 
            this.txtValidade.Location = new System.Drawing.Point(15, 174);
            this.txtValidade.Name = "txtValidade";
            this.txtValidade.Size = new System.Drawing.Size(157, 20);
            this.txtValidade.TabIndex = 5;
            // 
            // txtData
            // 
            this.txtData.Location = new System.Drawing.Point(213, 86);
            this.txtData.Name = "txtData";
            this.txtData.Size = new System.Drawing.Size(158, 20);
            this.txtData.TabIndex = 6;
            // 
            // listBox1
            // 
            this.listBox1.BackColor = System.Drawing.Color.Gray;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.Location = new System.Drawing.Point(576, 0);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(226, 459);
            this.listBox1.TabIndex = 8;
            // 
            // cboStatus
            // 
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] {
            "Ativo",
            "Inativo ",
            "Expirado"});
            this.cboStatus.Location = new System.Drawing.Point(213, 172);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(158, 21);
            this.cboStatus.TabIndex = 9;
            // 
            // btnSalvar
            // 
            this.btnSalvar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnSalvar.Location = new System.Drawing.Point(296, 324);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(75, 23);
            this.btnSalvar.TabIndex = 26;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = false;
            // 
            // btnLimpar
            // 
            this.btnLimpar.Location = new System.Drawing.Point(158, 324);
            this.btnLimpar.Name = "btnLimpar";
            this.btnLimpar.Size = new System.Drawing.Size(75, 23);
            this.btnLimpar.TabIndex = 25;
            this.btnLimpar.Text = "Limpar";
            this.btnLimpar.UseVisualStyleBackColor = true;
            // 
            // btnCadastrar
            // 
            this.btnCadastrar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnCadastrar.Location = new System.Drawing.Point(15, 324);
            this.btnCadastrar.Name = "btnCadastrar";
            this.btnCadastrar.Size = new System.Drawing.Size(75, 23);
            this.btnCadastrar.TabIndex = 24;
            this.btnCadastrar.Text = "Cadastrar";
            this.btnCadastrar.UseVisualStyleBackColor = false;
            // 
            // btnVoltar
            // 
            this.btnVoltar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnVoltar.Location = new System.Drawing.Point(12, 12);
            this.btnVoltar.Name = "btnVoltar";
            this.btnVoltar.Size = new System.Drawing.Size(75, 23);
            this.btnVoltar.TabIndex = 78;
            this.btnVoltar.Text = "Voltar";
            this.btnVoltar.UseVisualStyleBackColor = false;
            this.btnVoltar.Click += new System.EventHandler(this.btnVoltar_Click);
            // 
            // FormQRcodes
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(62)))), ((int)(((byte)(84)))));
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnVoltar);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnLimpar);
            this.Controls.Add(this.btnCadastrar);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.txtData);
            this.Controls.Add(this.txtValidade);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.lblValidade);
            this.Controls.Add(this.lblDatadegeração);
            this.Controls.Add(this.lblNúmerodeIdentificação);
            this.Name = "FormQRcodes";
            this.Text = "FormQRcodes";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblNúmerodeIdentificação;
        private System.Windows.Forms.Label lblDatadegeração;
        private System.Windows.Forms.Label lblValidade;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.TextBox txtValidade;
        private System.Windows.Forms.TextBox txtData;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnSalvar;
        private System.Windows.Forms.Button btnLimpar;
        private System.Windows.Forms.Button btnCadastrar;
        private System.Windows.Forms.Button btnVoltar;
    }
}