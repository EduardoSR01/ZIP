using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Windows.Forms;

namespace AcademiaDoZe
{
    public partial class FrmMatricula : Form
    {
        public FrmMatricula()
        {
            InitializeComponent();
            LoadPlanos();
        }

        private void LoadPlanos()
        {
            cmbPlano.Items.Clear();
            cmbPlano.Items.Add("Mensal");
            cmbPlano.Items.Add("Trimestral");
            cmbPlano.Items.Add("Semestral");
            cmbPlano.Items.Add("Anual");
            cmbPlano.SelectedIndex = 0;
        }

        private void btnSalvar_Click(object sender, EventArgs e)
        {
            // basic validations
            if (string.IsNullOrWhiteSpace(txtAlunoId.Text))
            {
                MessageBox.Show("Informe o ID do aluno.");
                return;
            }

            if (dtInicio.Value.Date > dtFim.Value.Date)
            {
                MessageBox.Show("Data de início não pode ser maior que a data final.");
                return;
            }

            int alunoId;
            if (!int.TryParse(txtAlunoId.Text, out alunoId))
            {
                MessageBox.Show("ID do aluno inválido.");
                return;
            }

            // check active matricula
            try
            {
                using (var db = DatabaseHelper.CreateConnection())
                {
                    db.Open();

                    using (var cmd = new SqlCommand("SELECT COUNT(1) FROM Matriculas WHERE AlunoId = @AlunoId AND DataFim >= GETDATE()", db))
                    {
                        cmd.Parameters.AddWithValue("@AlunoId", alunoId);
                        var count = (int)cmd.ExecuteScalar();
                        if (count > 0)
                        {
                            MessageBox.Show("Já existe uma matrícula ativa para este aluno. Não é possível cadastrar uma nova matrícula.");
                            return;
                        }
                    }

                    // get birthdate to validate age rules
                    DateTime? birth = null;
                    using (var cmd = new SqlCommand("SELECT BirthDate FROM Students WHERE Id = @AlunoId", db))
                    {
                        cmd.Parameters.AddWithValue("@AlunoId", alunoId);
                        var result = cmd.ExecuteScalar();
                        if (result != DBNull.Value && result != null)
                            birth = Convert.ToDateTime(result);
                    }

                    int age = -1;
                    if (birth.HasValue)
                    {
                        var today = DateTime.Today;
                        age = today.Year - birth.Value.Year;
                        if (birth.Value.Date > today.AddYears(-age)) age--;
                    }

                    // collect restrictions
                    List<string> restricoes = new List<string>();
                    if (chkDiabetes.Checked) restricoes.Add("Diabetes");
                    if (chkPressaoAlta.Checked) restricoes.Add("Pressão Alta");
                    if (chkLabirintite.Checked) restricoes.Add("Labirintite");
                    if (chkAlergias.Checked) restricoes.Add("Alergias");
                    if (chkRespiratorio.Checked) restricoes.Add("Problemas Respiratórios");
                    if (chkMedicacao.Checked) restricoes.Add("Uso contínuo de medicamentos");

                    bool hasRestrictions = restricoes.Count > 0 || !string.IsNullOrWhiteSpace(txtObservacoes.Text);

                    // age rule: 12-16 must have laudo
                    if (age >= 12 && age <= 16 && string.IsNullOrWhiteSpace(txtLaudoPath.Text))
                    {
                        MessageBox.Show("Alunos entre 12 e 16 anos devem apresentar um laudo médico.");
                        return;
                    }

                    // students with health restrictions must present laudo
                    if (hasRestrictions && string.IsNullOrWhiteSpace(txtLaudoPath.Text))
                    {
                        MessageBox.Show("Aluno com restrições de saúde deve apresentar um laudo médico.");
                        return;
                    }

                    string sql = @"
INSERT INTO Matriculas 
(AlunoId, Plano, DataInicio, DataFim, Objetivo, Restricoes, Observacoes, LaudoPath, CreatedAt) 
VALUES 
(@AlunoId, @Plano, @DataInicio, @DataFim, @Objetivo, @Restricoes, @Observacoes, @LaudoPath, GETDATE());
";
                    using (var cmd = new SqlCommand(sql, db))
                    {
                        cmd.Parameters.AddWithValue("@AlunoId", alunoId);
                        cmd.Parameters.AddWithValue("@Plano", cmbPlano.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@DataInicio", dtInicio.Value.Date);
                        cmd.Parameters.AddWithValue("@DataFim", dtFim.Value.Date);
                        cmd.Parameters.AddWithValue("@Objetivo", txtObjetivo.Text ?? string.Empty);
                        cmd.Parameters.AddWithValue("@Restricoes", string.Join(", ", restricoes));
                        cmd.Parameters.AddWithValue("@Observacoes", txtObservacoes.Text ?? string.Empty);
                        cmd.Parameters.AddWithValue("@LaudoPath", txtLaudoPath.Text ?? string.Empty);

                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Matrícula cadastrada com sucesso!");
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            txtAlunoId.Text = "";
            cmbPlano.SelectedIndex = 0;
            dtInicio.Value = DateTime.Today;
            dtFim.Value = DateTime.Today.AddMonths(1);
            txtObjetivo.Text = "";
            chkDiabetes.Checked = chkPressaoAlta.Checked = chkLabirintite.Checked = chkAlergias.Checked = chkRespiratorio.Checked = chkMedicacao.Checked = false;
            txtObservacoes.Text = "";
            txtLaudoPath.Text = "";
        }

        private void btnSelecionarLaudo_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "PDF|*.pdf|Imagens|*.png;*.jpg;*.jpeg|Todos|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtLaudoPath.Text = ofd.FileName;
                }
            }
        }
    }
}
