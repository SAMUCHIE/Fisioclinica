using System;
using System.Windows.Forms;
using Modelo;
using Negocio;

namespace View
{
    public partial class formPaciente : Form
    {
        private readonly PacienteBLL pacienteBLL = new PacienteBLL();
        private int pacienteSeleccionado = 0;

        public formPaciente()
        {
            InitializeComponent();
        }

        private void formPaciente_Load(object sender, EventArgs e)
        {
            CarregarGrelha();
        }

        private void CarregarGrelha()
        {
            grdPacientes.DataSource = pacienteBLL.Listar(txtProcura.Text);
        }

        private void txtProcura_TextChanged(object sender, EventArgs e)
        {
            CarregarGrelha();
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                Paciente paciente = new Paciente
                {
                    PacienteID = pacienteSeleccionado,
                    Nome = txtNome.Text,
                    Telefone = txtTelefone.Text,
                    Endereco = txtEndereco.Text,
                    DataNascimento = dtpNascimento.Checked
                        ? (DateTime?)dtpNascimento.Value.Date : null,
                    Activo = chkActivo.Checked
                };

                if (pacienteSeleccionado == 0)
                    pacienteBLL.Inserir(paciente);
                else
                    pacienteBLL.Actualizar(paciente);

                MessageBox.Show("Paciente gravado com sucesso.");
                LimparFormulario();
                CarregarGrelha();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Dados inválidos");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao gravar: " + ex.Message, "Erro");
            }
        }

        private void grdPacientes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = grdPacientes.Rows[e.RowIndex];
            pacienteSeleccionado = Convert.ToInt32(linha.Cells["PacienteID"].Value);
            txtNome.Text = Convert.ToString(linha.Cells["Nome"].Value);
            txtTelefone.Text = Convert.ToString(linha.Cells["Telefone"].Value);
            txtEndereco.Text = Convert.ToString(linha.Cells["Endereco"].Value);
            chkActivo.Checked = Convert.ToBoolean(linha.Cells["Activo"].Value);

            object nascimento = linha.Cells["DataNascimento"].Value;
            if (nascimento == null || nascimento == DBNull.Value)
            {
                dtpNascimento.Checked = false;
            }
            else
            {
                dtpNascimento.Value = Convert.ToDateTime(nascimento);
                dtpNascimento.Checked = true;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Eliminar este paciente?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                pacienteBLL.Eliminar(pacienteSeleccionado);
                MessageBox.Show("Paciente eliminado.");
                LimparFormulario();
                CarregarGrelha();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Não foi possível eliminar");
            }
        }

        private void btnLimpar_Click(object sender, EventArgs e)
        {
            LimparFormulario();
        }

        private void LimparFormulario()
        {
            pacienteSeleccionado = 0;
            txtNome.Clear();
            txtTelefone.Clear();
            txtEndereco.Clear();
            dtpNascimento.Checked = false;
            chkActivo.Checked = true;
            txtNome.Focus();
        }
    }
}