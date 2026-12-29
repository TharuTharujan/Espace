using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient; //SQL Header


namespace Espace
{
    public partial class Form4: Form
    {
        SqlConnection con = new SqlConnection(@" Data Source=Tharujan;Initial Catalog=Espace_db;Integrated Security=True;"); //connection string
        public Form4()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet26.Colony' table. You can move, or remove it, as needed.
            this.colonyTableAdapter2.Fill(this.espace_dbDataSet26.Colony);
            // TODO: This line of code loads data into the 'espace_dbDataSet25.Colony' table. You can move, or remove it, as needed.
            this.colonyTableAdapter1.Fill(this.espace_dbDataSet25.Colony);
            // TODO: This line of code loads data into the 'espace_dbDataSet24.Trip' table. You can move, or remove it, as needed.
            this.tripTableAdapter.Fill(this.espace_dbDataSet24.Trip);
            // TODO: This line of code loads data into the 'espace_dbDataSet22.Ejet' table. You can move, or remove it, as needed.
            this.ejetTableAdapter.Fill(this.espace_dbDataSet22.Ejet);
            // TODO: This line of code loads data into the 'espace_dbDataSet21.Colonist_Contact' table. You can move, or remove it, as needed.
            this.colonist_ContactTableAdapter.Fill(this.espace_dbDataSet21.Colonist_Contact);
            // TODO: This line of code loads data into the 'espace_dbDataSet20.Colonist' table. You can move, or remove it, as needed.
            this.colonistTableAdapter.Fill(this.espace_dbDataSet20.Colonist);


        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Colonist WHERE Colonization_ID LIKE '" + TbcoloID.Text + "' ", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                Tbfname.Text = sdr["First_Name"].ToString();
                Tbmname.Text = sdr["Middle_Name"].ToString();
                Tbsname.Text = sdr["Sur_Name"].ToString();
                Tbqual.Text = sdr["Qualification"].ToString();
                Tbcivil.Text = sdr["Civil_status"].ToString();
                Tbaddress.Text = sdr["Earth_address"].ToString();
                Tbcount.Text = sdr["Family_member_count"].ToString();
                DOBpick.Text = sdr["Date_of_birth"].ToString();
                cmbjet.Text = sdr["Jet_code"].ToString();
                cmbtrip.Text = sdr["Trip_ID"].ToString();
                cmbcolony.Text = sdr["Colony_lot_number"].ToString();
                string gender = sdr["Gender"].ToString();
                if (gender == "Male")
                    radioButton1.Checked = true;
                else
                    radioButton2.Checked = true;
                sdr.Close();

                SqlCommand cmd1 = new SqlCommand("SELECT * FROM Colonist_Contact WHERE Colonization_ID LIKE '" + TbcoloID.Text + "' ", con);
                SqlDataReader sdr1 = cmd1.ExecuteReader();
                ContactNo.Items.Clear(); // Clear existing items
                while (sdr1.Read())
                {
                    ContactNo.Items.Add(sdr1["Contact_No"].ToString());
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
            string gender = radioButton1.Checked ? "Male" : radioButton2.Checked ? "Female" : "";
            if (string.IsNullOrEmpty(gender))
            {
                MessageBox.Show("Please select a gender!");
                return;
            }
           
            //Save Button Code
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Colonist(Colonization_ID,First_Name,Middle_Name,Sur_Name,Date_of_birth,Family_member_count,Civil_status,Earth_address,Gender,Qualification,Jet_code,Trip_ID,Colony_lot_number) Values('" + TbcoloID.Text + "','" + Tbfname.Text + "','" + Tbmname.Text + "','" + Tbsname.Text + "','" + DOBpick.Text + "','" + Tbcount.Text + "','" + Tbcivil.Text + "','" + Tbaddress.Text + "','"+gender+"','" + Tbqual.Text + "','" + cmbjet.Text + "','" + cmbtrip.Text + "','"+cmbcolony.Text+"')", con);
            cmd.ExecuteNonQuery();


            foreach (string contactNumber in ContactNo.Items)
            {
                SqlCommand cmd1 = new SqlCommand("INSERT INTO Colonist_Contact(Colonization_ID,Contact_No) Values('" + TbcoloID.Text + "','" + contactNumber + "')", con);
                cmd1.ExecuteNonQuery();
            }
            MessageBox.Show("Saved Successfully");
            gridview();
            gridviewUpdate();
            con.Close();
            ClearCode(); //calling clear code
            ContactNo.Items.Clear();
            // Clear other input fields

        }
        public void ClearCode()
        {
            TbcoloID.Clear();
            Tbfname.Clear();
            Tbmname.Clear();
            Tbsname.Clear();
            Tbcount.Clear();
            Tbcivil.Clear();
            Tbaddress.Clear();
            Tbqual.Clear();
            Tbno.Clear();
        }
        // Grid view Refresh code
        public void gridviewUpdate()
        {
            string select = "SELECT * from Colonist";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Colonist");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Colonist";
        }
        public void gridview()
        {
            string select = "SELECT * from Colonist_Contact";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Colonist_Contact");
            dataGridView2.DataSource = ds;
            dataGridView2.DataMember = "Colonist_Contact";
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want to Update the Data ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                string gender = radioButton1.Checked ? "Male" : radioButton2.Checked ? "Female" : "";
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Colonist SET First_Name='" + Tbfname.Text + "',Middle_Name='" + Tbmname.Text + "',Sur_Name='" + Tbsname.Text + "',Date_of_birth='" + DOBpick.Text + "',Family_member_count='" + Tbcount.Text + "',Civil_status='"+Tbcivil.Text+ "',Earth_address='"+Tbaddress.Text+ "',Gender='"+gender+ "',Qualification='"+Tbqual.Text+ "',Jet_code='"+cmbjet.Text+ "',Trip_ID='"+cmbtrip.Text+ "',Colony_lot_number='"+cmbcolony.Text+"' where Colonization_ID='" + TbcoloID.Text + "'", con);
                cmd.ExecuteNonQuery();

               
                SqlCommand cmd1 = new SqlCommand("DELETE FROM Colonist_Contact WHERE Colonization_ID LIKE '" + TbcoloID.Text + "' ", con);
                cmd1.ExecuteNonQuery();
               
                foreach (string contactNumber in ContactNo.Items)
                {
                    SqlCommand cmd2 = new SqlCommand("INSERT INTO Colonist_Contact(Colonization_ID,Contact_No) Values('" + TbcoloID.Text + "','" + contactNumber + "')", con);
                    cmd2.ExecuteNonQuery();
                }
               

                MessageBox.Show("Updated Successfully");
                gridviewUpdate();
                gridview();
                con.Close();
                ClearCode();
                ContactNo.Items.Clear();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want Delete ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd1 = new SqlCommand("DELETE FROM Colonist_Contact WHERE Colonization_ID LIKE '" + TbcoloID.Text + "' ", con);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd = new SqlCommand("DELETE FROM Colonist WHERE Colonization_ID LIKE '" + TbcoloID.Text + "' ", con);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Existing Colonist Details Deleted Successfull", "Colonist Details Deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                gridviewUpdate();
                gridview();
                con.Close();
                ClearCode();
                ContactNo.Items.Clear();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Form2 frn = new Form2();
            frn.Show();
            this.Hide();
        }

        private void textBox11_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (ContactNo.SelectedIndex != -1) // Check if an item is selected
            {
                Tbno.Text = ContactNo.SelectedItem.ToString();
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

        private void button5_Click(object sender, EventArgs e)
        {
            
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            int index = ContactNo.SelectedIndex;
            if (index != -1)
            {
                ContactNo.Items.RemoveAt(index);    
                ContactNo.Items.Insert(index, Tbno.Text);
            }

        }
    }
}
