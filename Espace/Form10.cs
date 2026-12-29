using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Espace
{
    public partial class Form10: Form
    {
        SqlConnection con = new SqlConnection(@" Data Source=Tharujan;Initial Catalog=Espace_db;Integrated Security=True;"); //connection string
        public Form10()
        {
            InitializeComponent();
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet39.Ejet' table. You can move, or remove it, as needed.
            this.ejetTableAdapter.Fill(this.espace_dbDataSet39.Ejet);
            // TODO: This line of code loads data into the 'espace_dbDataSet38.Astronomer' table. You can move, or remove it, as needed.
            this.astronomerTableAdapter.Fill(this.espace_dbDataSet38.Astronomer);
            // TODO: This line of code loads data into the 'espace_dbDataSet37.Pilot' table. You can move, or remove it, as needed.
            this.pilotTableAdapter.Fill(this.espace_dbDataSet37.Pilot);

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Pilot WHERE Pilot_id LIKE '" + Tbpilot.Text + "' ", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                cmbastronomer.Text = sdr["Astronomer_ID"].ToString();
                cmbjet.Text = sdr["Jet_code"].ToString();
            }
            else
            {
                ClearCode();
                MessageBox.Show("Data Not Found");
            }
            con.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Save Button Code
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Pilot(Pilot_id,Astronomer_ID,Jet_code) Values('" + Tbpilot.Text + "','" + cmbastronomer.Text + "','" + cmbjet.Text + "')", con);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Saved Successfully");
            gridviewUpdate();
            con.Close();
            ClearCode(); //calling clear code
        }
        public void ClearCode()
        {
            Tbpilot.Clear();
            
        }
        // Grid view Refresh code
        public void gridviewUpdate()
        {
            string select = "SELECT * from Pilot";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Pilot");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Pilot";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want to Update the Data ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Pilot SET Astronomer_ID='" + cmbastronomer.Text + "',Jet_code='" + cmbjet.Text + "'where Pilot_id='" + Tbpilot.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");
                gridviewUpdate();
                con.Close();
                ClearCode();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want Delete ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Pilot WHERE Pilot_id LIKE '" + Tbpilot.Text + "' ", con);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Existing Pilot Details Deleted Successfull", "Pilot Details Deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                gridviewUpdate();
                con.Close();
                ClearCode();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form2 frn = new Form2();
            frn.Show();
            this.Hide();
        }
    }
}
