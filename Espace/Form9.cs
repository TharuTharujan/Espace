using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; //SQL Header

namespace Espace
{
    public partial class Form9: Form
    {
        SqlConnection con = new SqlConnection(@" Data Source=Tharujan;Initial Catalog=Espace_db;Integrated Security=True;"); //connection string
        public Form9()
        {
            InitializeComponent();
        }

        private void Form9_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet8.Colony' table. You can move, or remove it, as needed.
            this.colonyTableAdapter.Fill(this.espace_dbDataSet8.Colony);

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Colony WHERE Colony_lot_number LIKE '" + Tbcolony.Text + "' ", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                Tbfeet.Text = sdr["Square_feet"].ToString();
                Tbroom.Text = sdr["No_of_room"].ToString();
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
            SqlCommand cmd = new SqlCommand("INSERT INTO Colony(Colony_lot_number,Square_feet,No_of_room) Values('" + Tbcolony.Text + "','" + Tbfeet.Text + "','" + Tbroom.Text + "')", con);
            cmd.ExecuteNonQuery();

            MessageBox.Show("Saved Successfully");
            gridviewUpdate();
            con.Close();
            ClearCode(); //calling clear code
        }
        public void ClearCode()
        {
            Tbcolony.Clear();
            Tbfeet.Clear();
            Tbroom.Clear();
        }
        // Grid view Refresh code
        public void gridviewUpdate()
        {
            string select = "SELECT * from Colony";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Colony");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Colony";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want to Update the Data ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Colony SET Square_feet='" + Tbfeet.Text + "',No_of_room='" + Tbroom.Text + "'where Colony_lot_number='" + Tbcolony.Text + "'", con);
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
                SqlCommand cmd = new SqlCommand("DELETE FROM Colony WHERE Colony_lot_number LIKE '" + Tbcolony.Text + "' ", con);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Existing Colony Details Deleted Successfull", "Colony Details Deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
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
