using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; //SQL Header

namespace Espace
{
    public partial class Form6: Form
    {
        SqlConnection con = new SqlConnection(@" Data Source=Tharujan;Initial Catalog=Espace_db;Integrated Security=True;"); //connection string
        public Form6()
        {
            InitializeComponent();
        }

        private void textBox10_TextChanged(object sender, EventArgs e)
        {

        }

        private void Form6_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet6.Ejet_Power' table. You can move, or remove it, as needed.
            this.ejet_PowerTableAdapter.Fill(this.espace_dbDataSet6.Ejet_Power);
            // TODO: This line of code loads data into the 'espace_dbDataSet5.Ejet' table. You can move, or remove it, as needed.
            this.ejetTableAdapter.Fill(this.espace_dbDataSet5.Ejet);

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Ejet WHERE Jet_code LIKE '" + Tbjet.Text + "' ", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                Tbtype.Text = sdr["Type_of_ejet"].ToString();
                Tbweight.Text = sdr["Weight"].ToString();
                Tbyear.Text = sdr["Made_year"].ToString();               
                Tbseat.Text = sdr["No_of_passengerseat"].ToString();
                Tbengine.Text = sdr["Nuclearengine_power"].ToString();  
                sdr.Close();

                SqlCommand cmd1 = new SqlCommand("SELECT Power_source FROM Ejet_Power WHERE Jet_code LIKE '" + Tbjet.Text + "' ", con);
                SqlDataReader sdr1 = cmd1.ExecuteReader();
                Powersource.Items.Clear(); // Clear existing items
                while (sdr1.Read())
                {
                    Powersource.Items.Add(sdr1["Power_source"].ToString());
                }
                sdr1.Close();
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
            SqlCommand cmd = new SqlCommand("INSERT INTO Ejet(Jet_code,No_of_passengerseat,Weight,Type_of_ejet,Made_year,Nuclearengine_power) Values('" + Tbjet.Text + "','" + Tbseat.Text + "','" + Tbweight.Text + "','" + Tbtype.Text + "','" + Tbyear.Text + "','" + Tbengine.Text + "')", con);
            cmd.ExecuteNonQuery();

            foreach (string powersource in Powersource.Items)
            {
                SqlCommand cmd1 = new SqlCommand("INSERT INTO Ejet_Power(Jet_code,Power_source) Values('" + Tbjet.Text + "','" + powersource + "')", con);
                cmd1.ExecuteNonQuery();
            }
            MessageBox.Show("Saved Successfully");
            gridviewUpdate();
            gridview();
            con.Close();
            ClearCode(); //calling clear code
            Powersource.Items.Clear();
        }
        public void ClearCode()
        {
            Tbjet.Clear();
            Tbseat.Clear();
            Tbweight.Clear();          
            Tbyear.Clear();
            Tbengine.Clear();
            
        }
        // Grid view Refresh code
        public void gridviewUpdate()
        {
            string select = "SELECT * from Ejet";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Ejet");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Ejet";          
        }
        public void gridview()
        {
            string select = "SELECT * from Ejet_Power";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Ejet_Power");
            dataGridView2.DataSource = ds;
            dataGridView2.DataMember = "Ejet_Power";
        }




        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want to Update the Data ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Ejet SET No_of_passengerseat='" + Tbseat.Text + "',Weight='" + Tbweight.Text + "',Type_of_ejet='" + Tbtype.Text + "',Made_year='" + Tbyear.Text + "',Nuclearengine_power='" + Tbengine.Text + "'where Jet_code='" + Tbjet.Text + "'", con);
                cmd.ExecuteNonQuery();

                SqlCommand cmd1 = new SqlCommand("DELETE FROM Ejet_Power WHERE Jet_code LIKE '" + Tbjet.Text + "' ", con);
                cmd1.ExecuteNonQuery();


                foreach (string powersource in Powersource.Items)
                {
                    SqlCommand cmd2 = new SqlCommand("INSERT INTO Ejet_Power(Jet_code,Power_source) Values('" + Tbjet.Text + "','" + powersource + "')", con);
                    cmd2.ExecuteNonQuery();
                }

                MessageBox.Show("Updated Successfully");
                gridviewUpdate();
                gridview();
                con.Close();
                ClearCode();
                Powersource.Items.Clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want Delete ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd1 = new SqlCommand("DELETE FROM Ejet_Power WHERE Jet_code LIKE '" + Tbjet.Text + "' ", con);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd = new SqlCommand("DELETE FROM Ejet WHERE Jet_code LIKE '" + Tbjet.Text + "' ", con);
                cmd.ExecuteNonQuery();
              
                MessageBox.Show("Existing Ejet Details Deleted Successfull", "Ejet Details Deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                gridviewUpdate();
                gridview();
                con.Close();
                ClearCode();
                Powersource.Items.Clear();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form2 frn = new Form2();
            frn.Show();
            this.Hide();
        }

        private void Powersource_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Powersource.SelectedIndex != -1) // Check if an item is selected
            {
                Tbsource.Text = Powersource.SelectedItem.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Tbsource.Text))
            {
                Powersource.Items.Add(Tbsource.Text);
                
            }
            else
            {
                MessageBox.Show("Please enter a value before adding.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int index = Powersource.SelectedIndex;
            if (index != -1)
            {
                Powersource.Items.RemoveAt(index);
                Powersource.Items.Insert(index, Tbsource.Text);
            }
        }
    }
}
