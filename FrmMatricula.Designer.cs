namespace AcademiaDoZe
{
    partial class FrmMatricula
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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

        private void InitializeComponent()
        {
            this.lblAlunoId = new System.Windows.Forms.Label();
            this.txtAlunoId = new System.Windows.Forms.TextBox();
            this.lblPlano = new System.Windows.Forms.Label();
            this.cmbPlano = new System.Windows.Forms.ComboBox();
            this.lblInicio = new System.Windows.Forms.Label();
            this.dtInicio = new System.Windows.Forms.DateTimePicker();
            this.lblFim = new System.Windows.Forms.Label();
            this.dtFim = new System.Windows.Forms.DateTimePicker();
            this.lblObjetivo = new System.Windows.Forms.Label();
            this.txtObjetivo = new System.Windows.Forms.TextBox();
            this.grpRestricoes = new System.Windows.Forms.GroupBox();
            this.chkMedicacao = new System.Windows.Forms.CheckBox();
            this.chkRespiratorio = new System.Windows.Forms.CheckBox();
            this.chkAlergias = new System.Windows.Forms.CheckBox();
            this.chkLabirintite = new System.Windows.Forms.CheckBox();
            this.chkPressaoAlta = new System.Windows.Forms.CheckBox();
            this.chkDiabetes = new System.Windows.Forms.CheckBox();
            this.lblObservacoes = new System.Windows.Forms.Label();
            this.txtObservacoes = new System.Windows.Forms.TextBox();
            this.lblLaudo = new System.Windows.Forms.Label();
            this.txtLaudoPath = new System.Windows.Forms.TextBox();
            this.btnSelecionarLaudo = new System.Windows.Forms.Button();
            this.btnSalvar = new System.Windows.Forms.Button();
            this.grpRestricoes.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblAlunoId
            // 
            this.lblAlunoId.AutoSize = true;
            this.lblAlunoId.Location = new System.Drawing.Point(12, 15);
            this.lblAlunoId.Name = "lblAlunoId";
            this.lblAlunoId.Size = new System.Drawing.Size(57, 15);
            this.lblAlunoId.TabIndex = 0;
            this.lblAlunoId.Text = "Aluno ID:";
            // 
            // txtAlunoId
            // 
            this.txtAlunoId.Location = new System.Drawing.Point(90, 12);
            this.txtAlunoId.Name = "txtAlunoId";
            this.txtAlunoId.Size = new System.Drawing.Size(120, 23);
            this.txtAlunoId.TabIndex = 1;
            // 
            // lblPlano
            // 
            this.lblPlano.AutoSize = true;
            this.lblPlano.Location = new System.Drawing.Point(12, 50);
            this.lblPlano.Name = "lblPlano";
            this.lblPlano.Size = new System.Drawing.Size(38, 15);
            this.lblPlano.TabIndex = 2;
            this.lblPlano.Text = "Plano:";
            // 
            // cmbPlano
            // 
            this.cmbPlano.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPlano.FormattingEnabled = true;
            this.cmbPlano.Location = new System.Drawing.Point(90, 47);
            this.cmbPlano.Name = "cmbPlano";
            this.cmbPlano.Size = new System.Drawing.Size(150, 23);
            this.cmbPlano.TabIndex = 3;
            // 
            // lblInicio
            // 
            this.lblInicio.AutoSize = true;
            this.lblInicio.Location = new System.Drawing.Point(12, 85);
            this.lblInicio.Name = "lblInicio";
            this.lblInicio.Size = new System.Drawing.Size(36, 15);
            this.lblInicio.TabIndex = 4;
            this.lblInicio.Text = "Início:";
            // 
            // dtInicio
            // 
            this.dtInicio.Location = new System.Drawing.Point(90, 81);
            this.dtInicio.Name = "dtInicio";
            this.dtInicio.Size = new System.Drawing.Size(200, 23);
            this.dtInicio.TabIndex = 5;
            // 
            // lblFim
            // 
            this.lblFim.AutoSize = true;
            this.lblFim.Location = new System.Drawing.Point(12, 120);
            this.lblFim.Name = "lblFim";
            this.lblFim.Size = new System.Drawing.Size(27, 15);
            this.lblFim.TabIndex = 6;
            this.lblFim.Text = "Fim:";
            // 
            // dtFim
            // 
            this.dtFim.Location = new System.Drawing.Point(90, 116);
            this.dtFim.Name = "dtFim";
            this.dtFim.Size = new System.Drawing.Size(200, 23);
            this.dtFim.TabIndex = 7;
            // 
            // lblObjetivo
            // 
            this.lblObjetivo.AutoSize = true;
            this.lblObjetivo.Location = new System.Drawing.Point(12, 155);
            this.lblObjetivo.Name = "lblObjetivo";
            this.lblObjetivo.Size = new System.Drawing.Size(53, 15);
            this.lblObjetivo.TabIndex = 8;
            this.lblObjetivo.Text = "Objetivo:";
            // 
            // txtObjetivo
            // 
            this.txtObjetivo.Location = new System.Drawing.Point(90, 152);
            this.txtObjetivo.Name = "txtObjetivo";
            this.txtObjetivo.Size = new System.Drawing.Size(300, 23);
            this.txtObjetivo.TabIndex = 9;
            // 
            // grpRestricoes
            // 
            this.grpRestricoes.Controls.Add(this.chkMedicacao);
            this.grpRestricoes.Controls.Add(this.chkRespiratorio);
            this.grpRestricoes.Controls.Add(this.chkAlergias);
            this.grpRestricoes.Controls.Add(this.chkLabirintite);
            this.grpRestricoes.Controls.Add(this.chkPressaoAlta);
            this.grpRestricoes.Controls.Add(this.chkDiabetes);
            this.grpRestricoes.Location = new System.Drawing.Point(12, 190);
            this.grpRestricoes.Name = "grpRestricoes";
            this.grpRestricoes.Size = new System.Drawing.Size(380, 110);
            this.grpRestricoes.TabIndex = 10;
            this.grpRestricoes.TabStop = false;
            this.grpRestricoes.Text = "Restrições Médicas";
            // 
            // chkMedicacao
            // 
            this.chkMedicacao.AutoSize = true;
            this.chkMedicacao.Location = new System.Drawing.Point(200, 70);
            this.chkMedicacao.Name = "chkMedicacao";
            this.chkMedicacao.Size = new System.Drawing.Size(167, 19);
            this.chkMedicacao.TabIndex = 5;
            this.chkMedicacao.Text = "Uso contínuo de medicamentos";
            this.chkMedicacao.UseVisualStyleBackColor = true;
            // 
            // chkRespiratorio
            // 
            this.chkRespiratorio.AutoSize = true;
            this.chkRespiratorio.Location = new System.Drawing.Point(200, 45);
            this.chkRespiratorio.Name = "chkRespiratorio";
            this.chkRespiratorio.Size = new System.Drawing.Size(160, 19);
            this.chkRespiratorio.TabIndex = 4;
            this.chkRespiratorio.Text = "Problemas Respiratórios";
            this.chkRespiratorio.UseVisualStyleBackColor = true;
            // 
            // chkAlergias
            // 
            this.chkAlergias.AutoSize = true;
            this.chkAlergias.Location = new System.Drawing.Point(200, 20);
            this.chkAlergias.Name = "chkAlergias";
            this.chkAlergias.Size = new System.Drawing.Size(67, 19);
            this.chkAlergias.TabIndex = 3;
            this.chkAlergias.Text = "Alergias";
            this.chkAlergias.UseVisualStyleBackColor = true;
            // 
            // chkLabirintite
            // 
            this.chkLabirintite.AutoSize = true;
            this.chkLabirintite.Location = new System.Drawing.Point(10, 70);
            this.chkLabirintite.Name = "chkLabirintite";
            this.chkLabirintite.Size = new System.Drawing.Size(82, 19);
            this.chkLabirintite.TabIndex = 2;
            this.chkLabirintite.Text = "Labirintite";
            this.chkLabirintite.UseVisualStyleBackColor = true;
            // 
            // chkPressaoAlta
            // 
            this.chkPressaoAlta.AutoSize = true;
            this.chkPressaoAlta.Location = new System.Drawing.Point(10, 45);
            this.chkPressaoAlta.Name = "chkPressaoAlta";
            this.chkPressaoAlta.Size = new System.Drawing.Size(94, 19);
            this.chkPressaoAlta.TabIndex = 1;
            this.chkPressaoAlta.Text = "Pressão Alta";
            this.chkPressaoAlta.UseVisualStyleBackColor = true;
            // 
            // chkDiabetes
            // 
            this.chkDiabetes.AutoSize = true;
            this.chkDiabetes.Location = new System.Drawing.Point(10, 20);
            this.chkDiabetes.Name = "chkDiabetes";
            this.chkDiabetes.Size = new System.Drawing.Size(73, 19);
            this.chkDiabetes.TabIndex = 0;
            this.chkDiabetes.Text = "Diabetes";
            this.chkDiabetes.UseVisualStyleBackColor = true;
            // 
            // lblObservacoes
            // 
            this.lblObservacoes.AutoSize = true;
            this.lblObservacoes.Location = new System.Drawing.Point(12, 310);
            this.lblObservacoes.Name = "lblObservacoes";
            this.lblObservacoes.Size = new System.Drawing.Size(73, 15);
            this.lblObservacoes.TabIndex = 11;
            this.lblObservacoes.Text = "Observações:";
            // 
            // txtObservacoes
            // 
            this.txtObservacoes.Location = new System.Drawing.Point(90, 307);
            this.txtObservacoes.Multiline = true;
            this.txtObservacoes.Name = "txtObservacoes";
            this.txtObservacoes.Size = new System.Drawing.Size(380, 60);
            this.txtObservacoes.TabIndex = 12;
            // 
            // lblLaudo
            // 
            this.lblLaudo.AutoSize = true;
            this.lblLaudo.Location = new System.Drawing.Point(12, 380);
            this.lblLaudo.Name = "lblLaudo";
            this.lblLaudo.Size = new System.Drawing.Size(40, 15);
            this.lblLaudo.TabIndex = 13;
            this.lblLaudo.Text = "Laudo:";
            // 
            // txtLaudoPath
            // 
            this.txtLaudoPath.Location = new System.Drawing.Point(90, 377);
            this.txtLaudoPath.Name = "txtLaudoPath";
            this.txtLaudoPath.ReadOnly = true;
            this.txtLaudoPath.Size = new System.Drawing.Size(300, 23);
            this.txtLaudoPath.TabIndex = 14;
            // 
            // btnSelecionarLaudo
            // 
            this.btnSelecionarLaudo.Location = new System.Drawing.Point(400, 376);
            this.btnSelecionarLaudo.Name = "btnSelecionarLaudo";
            this.btnSelecionarLaudo.Size = new System.Drawing.Size(70, 25);
            this.btnSelecionarLaudo.TabIndex = 15;
            this.btnSelecionarLaudo.Text = "Selecionar";
            this.btnSelecionarLaudo.UseVisualStyleBackColor = true;
            this.btnSelecionarLaudo.Click += new System.EventHandler(this.btnSelecionarLaudo_Click);
            // 
            // btnSalvar
            // 
            this.btnSalvar.Location = new System.Drawing.Point(390, 450);
            this.btnSalvar.Name = "btnSalvar";
            this.btnSalvar.Size = new System.Drawing.Size(80, 30);
            this.btnSalvar.TabIndex = 16;
            this.btnSalvar.Text = "Salvar";
            this.btnSalvar.UseVisualStyleBackColor = true;
            this.btnSalvar.Click += new System.EventHandler(this.btnSalvar_Click);
            // 
            // FrmMatricula
            // 
            this.ClientSize = new System.Drawing.Size(494, 492);
            this.Controls.Add(this.btnSalvar);
            this.Controls.Add(this.btnSelecionarLaudo);
            this.Controls.Add(this.txtLaudoPath);
            this.Controls.Add(this.lblLaudo);
            this.Controls.Add(this.txtObservacoes);
            this.Controls.Add(this.lblObservacoes);
            this.Controls.Add(this.grpRestricoes);
            this.Controls.Add(this.txtObjetivo);
            this.Controls.Add(this.lblObjetivo);
            this.Controls.Add(this.dtFim);
            this.Controls.Add(this.lblFim);
            this.Controls.Add(this.dtInicio);
            this.Controls.Add(this.lblInicio);
            this.Controls.Add(this.cmbPlano);
            this.Controls.Add(this.lblPlano);
            this.Controls.Add(this.txtAlunoId);
            this.Controls.Add(this.lblAlunoId);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "FrmMatricula";
            this.Text = "Cadastro de Matrícula - Academia do Zé";
            this.grpRestricoes.ResumeLayout(false);
            this.grpRestricoes.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblAlunoId;
        private System.Windows.Forms.TextBox txtAlunoId;
        private System.Windows.Forms.Label lblPlano;
        private System.Windows.Forms.ComboBox cmbPlano;
        private System.Windows.Forms.Label lblInicio;
        private System.Windows.Forms.DateTimePicker dtInicio;
        private System.Windows.Forms.Label lblFim;
        private System.Windows.Forms.DateTimePicker dtFim;
        private System.Windows.Forms.Label lblObjetivo;
        private System.Windows.Forms.TextBox txtObjetivo;
        private System.Windows.Forms.GroupBox grpRestricoes;
        private System.Windows.Forms.CheckBox chkMedicacao;
        private System.Windows.Forms.CheckBox chkRespiratorio;
        private System.Windows.Forms.CheckBox chkAlergias;
        private System.Windows.Forms.CheckBox chkLabirintite;
        private System.Windows.Forms.CheckBox chkPressaoAlta;
        private System.Windows.Forms.CheckBox chkDiabetes;
        private System.Windows.Forms.Label lblObservacoes;
        private System.Windows.Forms.TextBox txtObservacoes;
        private System.Windows.Forms.Label lblLaudo;
        private System.Windows.Forms.TextBox txtLaudoPath;
        private System.Windows.Forms.Button btnSelecionarLaudo;
        private System.Windows.Forms.Button btnSalvar;
    }
}
