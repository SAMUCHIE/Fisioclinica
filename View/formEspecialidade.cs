using System;
using System.Windows.Forms;
using Modelo;
using Negocio;

namespace View
{
    public partial class formEspecialidade : Form
    {
        private readonly EspecialidadeBLL especialidadeBLL = new EspecialidadeBLL();
        private int especialidadeSeleccionada = 0;

        public formEspecialidade()
        {
            InitializeComponent();

            Load += formEspecialidade_Load;
            btnGravar.Click += btnGravar_Click;
            btnLimpar.Click += btnLimpar_Click;
            btnEliminar.Click += btnEliminar_Click;
            txtProcura.TextChanged += txtProcura_TextChanged;
            grdEspecialidades.CellClick += grdEspecialidades_CellClick;
        }
        private void formEspecialidade_Load(object sender, EventArgs e)
        {
            CarregarGrelha();
        }

        private void CarregarGrelha()
        {
            grdEspecialidades.DataSource = especialidadeBLL.Listar(txtProcura.Text);
        }

        private void txtProcura_TextChanged(object sender, EventArgs e)
        {
            CarregarGrelha();
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                Especialidade especialidade = new Especialidade
                {
                    EspecialidadeID = especialidadeSeleccionada,
                    Nome = txtNome.Text,
                    Descricao = txtDescricao.Text
                };

                if (especialidadeSeleccionada == 0)
                    especialidadeBLL.Inserir(especialidade);
                else
                    especialidadeBLL.Actualizar(especialidade);

                MessageBox.Show("Especialidade gravada com sucesso.");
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

        private void grdEspecialidades_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = grdEspecialidades.Rows[e.RowIndex];
            especialidadeSeleccionada = Convert.ToInt32(linha.Cells["EspecialidadeID"].Value);
            txtNome.Text = Convert.ToString(linha.Cells["Nome"].Value);
            txtDescricao.Text = Convert.ToString(linha.Cells["Descricao"].Value);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Eliminar esta especialidade?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                especialidadeBLL.Eliminar(especialidadeSeleccionada);
                MessageBox.Show("Especialidade eliminada.");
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
            especialidadeSeleccionada = 0;
            txtNome.Clear();
            txtDescricao.Clear();
            txtNome.Focus();
        }
    }
}