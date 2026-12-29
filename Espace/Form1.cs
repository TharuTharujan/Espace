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
    public partial class Form1: Form
    {
        // Usename and password
        private string adminUsername = "user1";
        private string adminPassword = "123";
        private string operatorUsername = "user2";
        private string operatorPassword = "12345";

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string AccountType = AccTycmb.SelectedItem?.ToString(); // getting account type from combobox
            string Username = Tbusername.Text;
            string Password = Tbpass.Text;
           

            // if user type doesn't select 
            if (string.IsNullOrEmpty(AccountType))
            {
                MessageBox.Show("Please select account type.");
                return;
            }
            if (Tbusername.Text == "" && Tbpass.Text == "")
            {
                MessageBox.Show("Enter username and password", "Invalid Login", MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
            }
            else
            {
                // checking of account tpe and its corresponding username, password
                if (AccountType == "System Administrator")
                {
                    if (Username == adminUsername && Password == adminPassword)
                    {
                        Form3 frn = new Form3();
                        frn.Show();
                        this.Hide();
                    }
                    else
                    {
                        if (Username != (adminUsername) && Password != (adminPassword))
                        {
                            MessageBox.Show("Incorrect admin username or password.");
                        }
                        else
                        {
                            if (Username != adminUsername)
                            {
                                MessageBox.Show("Invalid username", "Invalid Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            if (Password != adminPassword)
                            {
                                MessageBox.Show("Invalid password", "Invalid Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                        Tbusername.Clear();
                        Tbpass.Clear();
                    }
                }
                else if (AccountType == "Data Entry Operator")
                {
                    if (Username == operatorUsername && Password == operatorPassword)
                    {
                        Form2 frn = new Form2();
                        frn.Show();
                        this.Hide();
                    }
                    if (Username != (operatorUsername) && Password != (operatorPassword))
                    {
                        MessageBox.Show("Incorrect operator username or password.");
                    }
                    else
                    {
                        if (Username != operatorUsername)
                        {
                            MessageBox.Show("Invalid username", "Invalid Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                        if (Password != operatorPassword)
                        {
                            MessageBox.Show("Invalid password", "Invalid Login", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    Tbusername.Clear();
                    Tbpass.Clear();
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Tbusername.Clear();
            Tbpass.Clear();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
