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
    public partial class Form11: Form
    {
        SqlConnection con = new SqlConnection(@" Data Source=Tharujan;Initial Catalog=Espace_db;Integrated Security=True;"); //connection string
        public Form11()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form11_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet42.Astronomer_Qualification' table. You can move, or remove it, as needed.
            this.astronomer_QualificationTableAdapter.Fill(this.espace_dbDataSet42.Astronomer_Qualification);
            // TODO: This line of code loads data into the 'espace_dbDataSet41.Astronomer_Contact' table. You can move, or remove it, as needed.
            this.astronomer_ContactTableAdapter.Fill(this.espace_dbDataSet41.Astronomer_Contact);
            // TODO: This line of code loads data into the 'espace_dbDataSet40.Astronomer' table. You can move, or remove it, as needed.
            this.astronomerTableAdapter.Fill(this.espace_dbDataSet40.Astronomer);


        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Astronomer WHERE Astronomer_ID LIKE '" + TbastID.Text + "' ", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                Tbfname.Text = sdr["First_Name"].ToString();
                Tblname.Text = sdr["Last_Name"].ToString();
                Tbage.Text = sdr["Age"].ToString();
                string gender = sdr["Gender"].ToString();
                if (gender == "Male")
                    radioButton1.Checked = true;
                else
                    radioButton2.Checked = true;
               
                Tbadd.Text = sdr["Earth_address"].ToString();
                tbspacehrs.Text = sdr["No_of_space_hour"].ToString();
                Tbposition.Text = sdr["Position"].ToString();
                Tbexplevel.Text = sdr["Experience_level"].ToString();
                sdr.Close();

                SqlCommand cmd1 = new SqlCommand("SELECT * FROM Astronomer_Contact WHERE Astronomer_ID LIKE '" + TbastID.Text + "' ", con);
                SqlDataReader sdr1 = cmd1.ExecuteReader();
                ContactNo.Items.Clear(); // Clear existing items
                while (sdr1.Read())
                {
                    ContactNo.Items.Add(sdr1["Contact_No"].ToString());
                }
                sdr1.Close();

                SqlCommand cmd2 = new SqlCommand("SELECT * FROM Astronomer_Qualification WHERE Astronomer_ID LIKE '" + TbastID.Text + "' ", con);
                SqlDataReader sdr2 = cmd2.ExecuteReader();
                Qualification.Items.Clear(); // Clear existing items
                while (sdr2.Read())
                {
                    Qualification.Items.Add(sdr1["Qualification"].ToString());
                }
                sdr2.Close();
            }
            else
            {
                ClearCode();
                MessageBox.Show("Data Not Found");
            }
            con.Close();
        }
        
        public void ClearCode()
        {
            TbastID.Clear();
            Tbfname.Clear();
            Tblname.Clear();
            Tbage.Clear();
            Tbadd.Clear();
            tbspacehrs.Clear();
            Tbposition.Clear();
            Tbexplevel.Clear();
            Tbqual.Clear();
            Tbno.Clear();
        }
        // Grid view Refresh code
        public void gridviewUpdate()
        {
            string select = "SELECT * from Astronomer";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Astronomer");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Astronomer";

            string select1 = "SELECT * from Astronomer_Contact";
            SqlDataAdapter da1 = new SqlDataAdapter(select1, con);
            DataSet ds1 = new DataSet();
            da1.Fill(ds1, "Astronomer_Contact");
            dataGridView2.DataSource = ds1;
            dataGridView2.DataMember = "Astronomer_Contact";

            string select2 = "SELECT * from Astronomer_Qualification";
            SqlDataAdapter da2 = new SqlDataAdapter(select2, con);
            DataSet ds2 = new DataSet();
            da2.Fill(ds2, "Astronomer_Qualification");
            dataGridView3.DataSource = ds2;
            dataGridView3.DataMember = "Astronomer_Qualification";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string gender = radioButton1.Checked ? "Male" : radioButton2.Checked ? "Female" : "";
            if (string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Please select a gender!");
                return;
            }
            //Save Button Code
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Astronomer(Astronomer_ID,First_Name,Last_Name,Age,Gender,Earth_address,No_of_space_hour,Position,Experience_level) Values('" + TbastID.Text + "','" + Tbfname.Text + "','" + Tblname.Text + "','" + Tbage.Text + "','" + gender + "','" + Tbadd.Text + "','" + tbspacehrs.Text + "','" + Tbposition.Text + "','" + Tbexplevel.Text + "')", con);
            cmd.ExecuteNonQuery();

            foreach (string contactNumber in ContactNo.Items)
            {
                SqlCommand cmd1 = new SqlCommand("INSERT INTO Astronomer_Contact(Astronomer_ID,Contact_No) Values('" + TbastID.Text + "','" + contactNumber + "')", con);
                cmd1.ExecuteNonQuery();
            }

            foreach (string qualification in Qualification.Items)
            {
                SqlCommand cmd2 = new SqlCommand("INSERT INTO Astronomer_Qualification(Astronomer_ID,Qualification) Values('" + TbastID.Text + "','" + qualification + "')", con);
                cmd2.ExecuteNonQuery();
            }

            MessageBox.Show("Saved Successfully");
            gridviewUpdate();
            con.Close();
            ClearCode(); //calling clear code
            ContactNo.Items.Clear();
            Qualification.Items.Clear();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string gender = radioButton1.Checked ? "Male" : radioButton2.Checked ? "Female" : "";
            if (DialogResult.Yes == MessageBox.Show("Do You Want to Update the Data ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Astronomer SET First_Name='" + Tbfname.Text + "',Last_Name='" + Tblname.Text + "',Age='" + Tbage.Text + "',Gender='" + gender + "',Earth_address='" + Tbadd.Text + "',No_of_space_hour='" + tbspacehrs.Text + "',Position='" + Tbposition.Text + "',Experience_level='" + Tbexplevel.Text + "'where Astronomer_ID='" + TbastID.Text + "'", con);
                cmd.ExecuteNonQuery();

                SqlCommand cmd1 = new SqlCommand("DELETE FROM Astronomer_Contact WHERE Astronomer_ID LIKE '" + TbastID.Text + "' ", con);
                cmd1.ExecuteNonQuery();

                foreach (string contactNumber in ContactNo.Items)
                {
                    SqlCommand cmd2 = new SqlCommand("INSERT INTO Astronomer_Contact(Astronomer_ID,Contact_No) Values('" + TbastID.Text + "','" + contactNumber + "')", con);
                    cmd2.ExecuteNonQuery();
                }

                SqlCommand cmd3 = new SqlCommand("DELETE FROM Astronomer_Qualification WHERE Astronomer_ID LIKE '" + TbastID.Text + "' ", con);
                cmd3.ExecuteNonQuery();

                foreach (string qualification in Qualification.Items)
                {
                    SqlCommand cmd4 = new SqlCommand("INSERT INTO Astronomer_Qualification(Astronomer_ID,Qualification) Values('" + TbastID.Text + "','" + qualification + "')", con);
                    cmd4.ExecuteNonQuery();
                }

                MessageBox.Show("Updated Successfully");
                gridviewUpdate();
                con.Close();
                ClearCode();
                ContactNo.Items.Clear();
                Qualification.Items.Clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want Delete ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("DELETE FROM Astronomer_Qualification WHERE Astronomer_ID LIKE '" + TbastID.Text + "' ", con);
                cmd.ExecuteNonQuery();

                SqlCommand cmd1 = new SqlCommand("DELETE FROM Astronomer_Contact WHERE Astronomer_ID LIKE '" + TbastID.Text + "' ", con);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand("DELETE FROM Astronomer WHERE Astronomer_ID LIKE '" + TbastID.Text + "' ", con);
                cmd2.ExecuteNonQuery();

                MessageBox.Show("Existing Astronomer Details Deleted Successfull", "Astronomer Details Deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                gridviewUpdate();
                con.Close();
                ClearCode();
                ContactNo.Items.Clear();
                Qualification.Items.Clear();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form2 frn = new Form2();
            frn.Show();
            this.Hide();
        }

        private void ContactNo_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ContactNo.SelectedIndex != -1) // Check if an item is selected
            {
                Tbno.Text = ContactNo.SelectedItem.ToString();
            }
        }

        private void Qualification_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Qualification.SelectedIndex != -1) // Check if an item is selected
            {
                Tbqual.Text = Qualification.SelectedItem.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Tbno.Text))
            {
                ContactNo.Items.Add(Tbno.Text);
                Tbno.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a value before adding.");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Tbqual.Text))
            {
                Qualification.Items.Add(Tbqual.Text);
                Tbqual.Clear();
            }
            else
            {
                MessageBox.Show("Please enter a value before adding.");
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int index = ContactNo.SelectedIndex;
            if (index != -1)
            {
                ContactNo.Items.RemoveAt(index);
                ContactNo.Items.Insert(index, Tbno.Text);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            int index = Qualification.SelectedIndex;
            if (index != -1)
            {
                Qualification.Items.RemoveAt(index);
                Qualification.Items.Insert(index, Tbqual.Text);
            }
        }
    }
}
