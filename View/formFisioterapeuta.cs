using System;
using System.Windows.Forms;
using Modelo;
using Negocio;

namespace View
{
    public partial class formFisioterapeuta : Form
    {
        private readonly FisioterapeutaBLL fisioterapeutaBLL = new FisioterapeutaBLL();
        private readonly EspecialidadeBLL especialidadeBLL = new EspecialidadeBLL();
        private int fisioterapeutaSeleccionado = 0;

        public formFisioterapeuta()
        {
            InitializeComponent();
            grdFisioterapeutas.CellClick += grdFisioterapeutas_CellClick;
        }

        private void formFisioterapeuta_Load(object sender, EventArgs e)
        {
            CarregarEspecialidades();
            CarregarGrelha();
        }

        private void CarregarEspecialidades()
        {
            cmbEspecialidade.DisplayMember = "Nome";
            cmbEspecialidade.ValueMember = "EspecialidadeID";
            cmbEspecialidade.DataSource = especialidadeBLL.Listar("");
            cmbEspecialidade.SelectedIndex = -1;
        }

        private void CarregarGrelha()
        {
            grdFisioterapeutas.DataSource = fisioterapeutaBLL.Listar(txtProcura.Text);

            if (grdFisioterapeutas.Columns.Contains("EspecialidadeID"))
                grdFisioterapeutas.Columns["EspecialidadeID"].Visible = false;
        }

        private void txtProcura_TextChanged(object sender, EventArgs e)
        {
            CarregarGrelha();
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                Fisioterapeuta fisio = new Fisioterapeuta
                {
                    FisioterapeutaID = fisioterapeutaSeleccionado,
                    Nome = txtNome.Text,
                    Telefone = txtTelefone.Text,
                    EspecialidadeID = cmbEspecialidade.SelectedValue == null
                        ? 0 : Convert.ToInt32(cmbEspecialidade.SelectedValue),
                    Activo = chkActivo.Checked
                };

                if (fisioterapeutaSeleccionado == 0)
                    fisioterapeutaBLL.Inserir(fisio);
                else
                    fisioterapeutaBLL.Actualizar(fisio);

                MessageBox.Show("Fisioterapeuta gravado com sucesso.");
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

        private void grdFisioterapeutas_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = grdFisioterapeutas.Rows[e.RowIndex];
            fisioterapeutaSeleccionado = Convert.ToInt32(linha.Cells["FisioterapeutaID"].Value);
            txtNome.Text = Convert.ToString(linha.Cells["Nome"].Value);
            txtTelefone.Text = Convert.ToString(linha.Cells["Telefone"].Value);
            cmbEspecialidade.SelectedValue = Convert.ToInt32(linha.Cells["EspecialidadeID"].Value);
            chkActivo.Checked = Convert.ToBoolean(linha.Cells["Activo"].Value);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Eliminar este fisioterapeuta?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                fisioterapeutaBLL.Eliminar(fisioterapeutaSeleccionado);
                MessageBox.Show("Fisioterapeuta eliminado.");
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
            fisioterapeutaSeleccionado = 0;
            txtNome.Clear();
            txtTelefone.Clear();
            cmbEspecialidade.SelectedIndex = -1;
            chkActivo.Checked = true;
            txtNome.Focus();
        }
    }
}