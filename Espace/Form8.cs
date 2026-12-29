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
    public partial class Form8: Form
    {
        SqlConnection con = new SqlConnection(@" Data Source=Tharujan;Initial Catalog=Espace_db;Integrated Security=True;"); //connection string
        public Form8()
        {
            InitializeComponent();
        }

        private void Form8_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'espace_dbDataSet28.Colonist' table. You can move, or remove it, as needed.
            this.colonistTableAdapter.Fill(this.espace_dbDataSet28.Colonist);
            // TODO: This line of code loads data into the 'espace_dbDataSet10.Colo_Job' table. You can move, or remove it, as needed.
            this.colo_JobTableAdapter.Fill(this.espace_dbDataSet10.Colo_Job);
            // TODO: This line of code loads data into the 'espace_dbDataSet9.Job' table. You can move, or remove it, as needed.
            this.jobTableAdapter.Fill(this.espace_dbDataSet9.Job);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Save Button Code
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO Job(Job_ID,Salary_of_job,Name) Values('" + Tbjob.Text + "','" + Tbsalary.Text + "','" + Tbname.Text + "')", con);
            cmd.ExecuteNonQuery();

            SqlCommand cmd1 = new SqlCommand("INSERT INTO Colo_Job(Colonization_ID,Job_ID) Values('"+CmbcoloID.Text+"','" + Tbjob.Text + "')", con);
            cmd1.ExecuteNonQuery();
            MessageBox.Show("Saved Successfully");
            gridviewUpdate();
            gridview();
            con.Close();
            ClearCode(); //calling clear code
        }
        public void ClearCode()
        {
            Tbjob.Clear();
            Tbname.Clear();
            Tbsalary.Clear();
        }
        // Grid view Refresh code
        public void gridviewUpdate()
        {
            string select = "SELECT * from Job";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Job");
            dataGridView1.DataSource = ds;
            dataGridView1.DataMember = "Job";
        }
        public void gridview()
        {
            string select = "SELECT * from Colo_Job";
            SqlDataAdapter da = new SqlDataAdapter(select, con);
            DataSet ds = new DataSet();
            da.Fill(ds, "Colo_Job");
            dataGridView2.DataSource = ds;
            dataGridView2.DataMember = "Colo_Job";
        }


        private void pictureBox1_Click(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("SELECT * FROM Job WHERE Job_ID LIKE '" + Tbjob.Text + "' ", con);
            con.Open();
            SqlDataReader sdr = cmd.ExecuteReader();
            if (sdr.Read())
            {
                Tbsalary.Text = sdr["Salary_of_job"].ToString();
                Tbname.Text = sdr["Name"].ToString();
                sdr.Close();

                SqlCommand cmd1 = new SqlCommand("SELECT Colonization_ID FROM Colo_Job WHERE Job_ID LIKE '" + Tbjob.Text + "' ", con);
                SqlDataReader sdr1 = cmd1.ExecuteReader();
                if (sdr1.Read())
                {
                    CmbcoloID.Text = sdr1["Colonization_ID"].ToString();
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

        private void button2_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want to Update the Data ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Job SET Salary_of_job='" + Tbsalary.Text + "',Name='" + Tbname.Text + "'where Job_ID='" + Tbjob.Text + "'", con);
                cmd.ExecuteNonQuery();

                SqlCommand cmd1 = new SqlCommand("UPDATE Colo_Job SET Colonization_ID='" + CmbcoloID.Text + "' where Job_ID='" + Tbjob.Text + "'", con);
                cmd1.ExecuteNonQuery();
                MessageBox.Show("Updated Successfully");
                gridviewUpdate();
                gridview();
                con.Close();
                ClearCode();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (DialogResult.Yes == MessageBox.Show("Do You Want Delete ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning))
            {
                con.Open();
                SqlCommand cmd1 = new SqlCommand("DELETE FROM Colo_Job WHERE Job_ID LIKE '" + Tbjob.Text + "' ", con);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd = new SqlCommand("DELETE FROM Job WHERE Job_ID LIKE '" + Tbjob.Text + "' ", con);
                cmd.ExecuteNonQuery();

               
                MessageBox.Show("Existing Job Details Deleted Successfull", "Job Details Deleted", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);
                gridviewUpdate();
                gridview();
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
