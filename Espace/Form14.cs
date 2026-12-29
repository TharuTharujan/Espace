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
    public partial class Form14: Form
    {
        public Form14()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Form14_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet47.Trip' table. You can move, or remove it, as needed.
            this.tripTableAdapter.Fill(this.espace_dbDataSet47.Trip);

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form3 frn = new Form3();
            frn.Show();
            this.Hide();
        }
    }
}
