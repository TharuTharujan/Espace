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
    public partial class Form12: Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet44.Colonist_Contact' table. You can move, or remove it, as needed.
            this.colonist_ContactTableAdapter.Fill(this.espace_dbDataSet44.Colonist_Contact);
            // TODO: This line of code loads data into the 'espace_dbDataSet43.Colonist' table. You can move, or remove it, as needed.
            this.colonistTableAdapter.Fill(this.espace_dbDataSet43.Colonist);

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form3 frn = new Form3();
            frn.Show();
            this.Hide();
        }
    }
}
