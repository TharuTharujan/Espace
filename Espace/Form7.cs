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
using System.Data.SqlClient; //SQL Header

namespace Espace
{
    public partial class Form7: Form
    {
        SqlConnection con = new SqlConnection(@" Data Source=Tharujan;Initial Catalog=Espace_db;Integrated Security=True;"); //connection string
        public Form7()
        {
            InitializeComponent();
        }

        private void Form7_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet23.Ejet' table. You can move, or remove it, as needed.
            this.ejetTableAdapter.Fill(this.espace_dbDataSet23.Ejet);
            // TODO: This line of code loads data into the 'espace_dbDataSet19.Trip' table. You can move, or remove it, as needed.
            this.tripTableAdapter.Fill(this.espace_dbDataSet19.Trip);

        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (DialogResult.Yes == MessageBox.Show("Do You Want to Update the Data ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Trip SET Return_date='" + returndate.Text + "',Launch_date='" + launchdate.Text + "',Jet_code='" + cmbjet.Text + "'where Trip_ID='" + Tbtrip.Text + "'", con);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");
                gridviewUpdate();
                con.Close();
                ClearCode();
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Trip WHERE Trip_ID LIKE '" + Tbtrip.Text + "' ", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                returndate.Text = sdr["Return_date"].ToString();
                launchdate.Text = sdr["Launch_date"].ToString();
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
            SqlCommand cmd = new SqlCommand("INSERT INTO Trip(Trip_ID,Jet_code,Return_date,Launch_date) Values('" + Tbtrip.Text + "','"+cmbjet.Text+"','" + returndate.Text + "','" + launchdate.Text + "')", con);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Saved Successfully");
            gridviewUpdate();
            con.Close();
            ClearCode(); //calling clear code
        }
        public void ClearCode()
        {
            Tbtrip.Clear();
        }
        // Grid view Refresh code
        public void gridviewUpdate()
        {
            string select = "SELECT * from Trip";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Trip");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Trip";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want Delete ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Trip WHERE Trip_ID LIKE '" + Tbtrip.Text + "' ", con);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Existing Trip Details Deleted Successfull", "Trip Details Deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                gridviewUpdate();
                con.Close();
                ClearCode();
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form2 frn = new Form2();
            frn.Show();
            this.Hide();
        }
    }
}

