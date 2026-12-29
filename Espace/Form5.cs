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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;
using System.Data.SqlClient; //SQL Header

namespace Espace
{
    public partial class Form5: Form
    {
        SqlConnection con = new SqlConnection(@"Data Source=Tharujan;Initial Catalog=Espace_db;Integrated Security=True;"); //connection string
        public Form5()
        {
            InitializeComponent();
        }

        private void label11_Click(object sender, EventArgs e)
        {

        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Dependent WHERE Colonization_ID like '" + CmbcoloID.Text + "' and First_Name like '" + Tbfname.Text + "' ", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                Tblname.Text = sdr["Last_Name"].ToString();
                Tbrealtion.Text = sdr["Relationship_to_colonist"].ToString();
                DOB.Text = sdr["Date_of_birth"].ToString();
                string gender = sdr["Gender"].ToString();
                if (gender == "Male")
                    radioButton1.Checked = true;
                else
                    radioButton2.Checked = true;
            }
            else
            {
                MessageBox.Show("Data Not Found");
            }

            con.Close();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet27.Colonist' table. You can move, or remove it, as needed.
            this.colonistTableAdapter.Fill(this.espace_dbDataSet27.Colonist);
            // TODO: This line of code loads data into the 'espace_dbDataSet2.Dependent' table. You can move, or remove it, as needed.
            this.dependentTableAdapter.Fill(this.espace_dbDataSet2.Dependent);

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
            SqlCommand cmd = new SqlCommand("INSERT INTO Dependent(Colonization_ID,First_Name,Last_Name,Relationship_to_colonist,Date_of_birth,Gender) Values('" + CmbcoloID.Text + "','" + Tbfname.Text + "','" + Tblname.Text + "','"+Tbrealtion.Text+"','"+DOB.Text+"','"+gender+"')", con);
            cmd.ExecuteNonQuery();
            MessageBox.Show("Saved Successfully");
            gridviewUpdate();
            con.Close();
            ClearCode(); //calling clear code
        }
        public void ClearCode()
        {
            Tbfname.Clear();
            Tblname.Clear();
            Tbrealtion.Clear();
        }
        // Grid view Refresh code
        public void gridviewUpdate()
        {
            string select = "SELECT * from Dependent";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Dependent");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Dependent";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            if (DialogResult.Yes == MessageBox.Show("Do You Want to Update the Data ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                string gender = radioButton1.Checked ? "Male" : radioButton2.Checked ? "Female" : "";
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Dependent SET Last_Name='" + Tblname.Text + "',Relationship_to_colonist='" + Tbrealtion.Text + "',Date_of_birth='"+DOB.Text+ "',Gender='"+gender+"'WHERE Colonization_ID LIKE '" + CmbcoloID.Text + "' and First_Name like '" + Tbfname.Text + "'", con);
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
                SqlCommand cmd = new SqlCommand("DELETE FROM Dependent WHERE Colonization_ID LIKE '" + CmbcoloID.Text + "' and First_Name like '" + Tbfname.Text + "' ", con);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Existing dependent Details Deleted Successfull", "Dependent Details Deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                gridviewUpdate();
                con.Close();
                ClearCode();
            }
        }

        private void label6_Click(object sender, EventArgs e)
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
