using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Espace
{
    public partial class Form13: Form
    {
        public Form13()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form13_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet46.Ejet_Power' table. You can move, or remove it, as needed.
            this.ejet_PowerTableAdapter.Fill(this.espace_dbDataSet46.Ejet_Power);
            // TODO: This line of code loads data into the 'espace_dbDataSet45.Ejet' table. You can move, or remove it, as needed.
            this.ejetTableAdapter.Fill(this.espace_dbDataSet45.Ejet);

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form3 frn = new Form3();
            frn.Show();
            this.Hide();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
