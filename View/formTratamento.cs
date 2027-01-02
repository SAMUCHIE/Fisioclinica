using System;
using System.Globalization;
using System.Windows.Forms;
using Modelo;
using Negocio;

namespace View
{
    public partial class formTratamento : Form
    {
        private readonly TratamentoBLL tratamentoBLL = new TratamentoBLL();
        private int tratamentoSeleccionado = 0;

        public formTratamento()
        {
            InitializeComponent();

            Load += formTratamento_Load;
            btnGravar.Click += btnGravar_Click;
            btnLimpar.Click += btnLimpar_Click;
            btnEliminar.Click += btnEliminar_Click;
            txtProcura.TextChanged += txtProcura_TextChanged;
            grdTratamentos.CellClick += grdTratamentos_CellClick;
        }

        private void formTratamento_Load(object sender, EventArgs e)
        {
            CarregarGrelha();
        }

        private void CarregarGrelha()
        {
            grdTratamentos.DataSource = tratamentoBLL.Listar(txtProcura.Text);

            if (grdTratamentos.Columns.Contains("Preco"))
                grdTratamentos.Columns["Preco"].DefaultCellStyle.Format = "N2";
        }

        private void txtProcura_TextChanged(object sender, EventArgs e)
        {
            CarregarGrelha();
        }

        private void btnGravar_Click(object sender, EventArgs e)
        {
            try
            {
                decimal preco;
                string textoPreco = txtPreco.Text.Trim().Replace(',', '.');

                if (!decimal.TryParse(textoPreco, NumberStyles.Number,
                    CultureInfo.InvariantCulture, out preco))
                    throw new ArgumentException("Escreva um preço válido, por exemplo 5000 ou 5000,50.");

                Tratamento tratamento = new Tratamento
                {
                    TratamentoID = tratamentoSeleccionado,
                    Nome = txtNome.Text,
                    Descricao = txtDescricao.Text,
                    DuracaoMinutos = (int)nudDuracao.Value,
                    Preco = preco,
                    Activo = chkActivo.Checked
                };

                if (tratamentoSeleccionado == 0)
                    tratamentoBLL.Inserir(tratamento);
                else
                    tratamentoBLL.Actualizar(tratamento);

                MessageBox.Show("Tratamento gravado com sucesso.");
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

        private void grdTratamentos_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow linha = grdTratamentos.Rows[e.RowIndex];
            tratamentoSeleccionado = Convert.ToInt32(linha.Cells["TratamentoID"].Value);
            txtNome.Text = Convert.ToString(linha.Cells["Nome"].Value);
            txtDescricao.Text = Convert.ToString(linha.Cells["Descricao"].Value);
            nudDuracao.Value = Convert.ToDecimal(linha.Cells["DuracaoMinutos"].Value);
            txtPreco.Text = Convert.ToDecimal(linha.Cells["Preco"].Value)
                .ToString("0.00", CultureInfo.InvariantCulture);
            chkActivo.Checked = Convert.ToBoolean(linha.Cells["Activo"].Value);
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Eliminar este tratamento?", "Confirmar",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            try
            {
                tratamentoBLL.Eliminar(tratamentoSeleccionado);
                MessageBox.Show("Tratamento eliminado.");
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
            tratamentoSeleccionado = 0;
            txtNome.Clear();
            txtDescricao.Clear();
            nudDuracao.Value = 30;
            txtPreco.Clear();
            chkActivo.Checked = true;
            txtNome.Focus();
        }
    }
}