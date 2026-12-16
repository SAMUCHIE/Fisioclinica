using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace View
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string cs = System.Configuration.ConfigurationManager
                    .ConnectionStrings["ClinicaFisio"].ConnectionString;
                using (System.Data.SqlClient.SqlConnection ligacao =
                       new System.Data.SqlClient.SqlConnection(cs))
                {
                    ligacao.Open();
                    MessageBox.Show("Ligação ao SQL Server estabelecida.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Falha na ligação: " + ex.Message);
            }
        }

        private void Testar_Load(object sender, EventArgs e)
        {

        }
    }
}
