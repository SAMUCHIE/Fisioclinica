using System;
using System.Windows.Forms;

namespace View
{
    public partial class formMain : Form
    {
        public formMain()
        {
            InitializeComponent();

            Text = "Clínica de Fisioterapia";
            WindowState = FormWindowState.Maximized;
            IsMdiContainer = true;

            MenuStrip menu = new MenuStrip();

            ToolStripMenuItem cadastros = new ToolStripMenuItem("Cadastros");
            cadastros.DropDownItems.Add("Pacientes", null, (s, e) => AbrirFormulario(new formPaciente()));
            cadastros.DropDownItems.Add("Fisioterapeutas", null, (s, e) => AbrirFormulario(new formFisioterapeuta()));
            cadastros.DropDownItems.Add("Especialidades", null, (s, e) => AbrirFormulario(new formEspecialidade()));
            cadastros.DropDownItems.Add("Tratamentos", null, (s, e) => AbrirFormulario(new formTratamento()));

            ToolStripMenuItem sair = new ToolStripMenuItem("Sair", null, (s, e) => Close());

            menu.Items.Add(cadastros);
            menu.Items.Add(sair);

            MainMenuStrip = menu;
            Controls.Add(menu);
        }

        private void AbrirFormulario(Form formulario)
        {
            foreach (Form aberto in MdiChildren)
            {
                if (aberto.GetType() == formulario.GetType())
                {
                    aberto.Activate();
                    formulario.Dispose();
                    return;
                }
            }

            formulario.MdiParent = this;
            formulario.Show();
        }
    }
}