namespace Espace
{
    partial class Form8
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.panel1 = new System.Windows.Forms.Panel();
            this.CmbcoloID = new System.Windows.Forms.ComboBox();
            this.colonistBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet28 = new Espace.Espace_dbDataSet28();
            this.label5 = new System.Windows.Forms.Label();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.colonizationIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jobIDDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.coloJobBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet10 = new Espace.Espace_dbDataSet10();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.jobIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.salaryofjobDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jobBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet9 = new Espace.Espace_dbDataSet9();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Tbsalary = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Tbname = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Tbjob = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.jobTableAdapter = new Espace.Espace_dbDataSet9TableAdapters.JobTableAdapter();
            this.colo_JobTableAdapter = new Espace.Espace_dbDataSet10TableAdapters.Colo_JobTableAdapter();
            this.colonistTableAdapter = new Espace.Espace_dbDataSet28TableAdapters.ColonistTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.colonistBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet28)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.coloJobBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.CmbcoloID);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.dataGridView2);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.Tbsalary);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.Tbname);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Tbjob);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(27, 54);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(820, 407);
            this.panel1.TabIndex = 3;
            // 
            // CmbcoloID
            // 
            this.CmbcoloID.DataSource = this.colonistBindingSource;
            this.CmbcoloID.DisplayMember = "Colonization_ID";
            this.CmbcoloID.FormattingEnabled = true;
            this.CmbcoloID.Location = new System.Drawing.Point(197, 226);
            this.CmbcoloID.Name = "CmbcoloID";
            this.CmbcoloID.Size = new System.Drawing.Size(151, 24);
            this.CmbcoloID.TabIndex = 45;
            this.CmbcoloID.ValueMember = "Colonization_ID";
            // 
            // colonistBindingSource
            // 
            this.colonistBindingSource.DataMember = "Colonist";
            this.colonistBindingSource.DataSource = this.espace_dbDataSet28;
            // 
            // espace_dbDataSet28
            // 
            this.espace_dbDataSet28.DataSetName = "Espace_dbDataSet28";
            this.espace_dbDataSet28.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 226);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(118, 25);
            this.label5.TabIndex = 44;
            this.label5.Text = "Colonist ID";
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colonizationIDDataGridViewTextBoxColumn,
            this.jobIDDataGridViewTextBoxColumn1});
            this.dataGridView2.DataSource = this.coloJobBindingSource;
            this.dataGridView2.Location = new System.Drawing.Point(426, 211);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(354, 150);
            this.dataGridView2.TabIndex = 43;
            // 
            // colonizationIDDataGridViewTextBoxColumn
            // 
            this.colonizationIDDataGridViewTextBoxColumn.DataPropertyName = "Colonization_ID";
            this.colonizationIDDataGridViewTextBoxColumn.HeaderText = "Colonization_ID";
            this.colonizationIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.colonizationIDDataGridViewTextBoxColumn.Name = "colonizationIDDataGridViewTextBoxColumn";
            this.colonizationIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // jobIDDataGridViewTextBoxColumn1
            // 
            this.jobIDDataGridViewTextBoxColumn1.DataPropertyName = "Job_ID";
            this.jobIDDataGridViewTextBoxColumn1.HeaderText = "Job_ID";
            this.jobIDDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.jobIDDataGridViewTextBoxColumn1.Name = "jobIDDataGridViewTextBoxColumn1";
            this.jobIDDataGridViewTextBoxColumn1.Width = 125;
            // 
            // coloJobBindingSource
            // 
            this.coloJobBindingSource.DataMember = "Colo_Job";
            this.coloJobBindingSource.DataSource = this.espace_dbDataSet10;
            // 
            // espace_dbDataSet10
            // 
            this.espace_dbDataSet10.DataSetName = "Espace_dbDataSet10";
            this.espace_dbDataSet10.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.jobIDDataGridViewTextBoxColumn,
            this.salaryofjobDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.jobBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(426, 25);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(354, 150);
            this.dataGridView1.TabIndex = 42;
            // 
            // jobIDDataGridViewTextBoxColumn
            // 
            this.jobIDDataGridViewTextBoxColumn.DataPropertyName = "Job_ID";
            this.jobIDDataGridViewTextBoxColumn.HeaderText = "Job_ID";
            this.jobIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jobIDDataGridViewTextBoxColumn.Name = "jobIDDataGridViewTextBoxColumn";
            this.jobIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // salaryofjobDataGridViewTextBoxColumn
            // 
            this.salaryofjobDataGridViewTextBoxColumn.DataPropertyName = "Salary_of_job";
            this.salaryofjobDataGridViewTextBoxColumn.HeaderText = "Salary_of_job";
            this.salaryofjobDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.salaryofjobDataGridViewTextBoxColumn.Name = "salaryofjobDataGridViewTextBoxColumn";
            this.salaryofjobDataGridViewTextBoxColumn.Width = 125;
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            this.nameDataGridViewTextBoxColumn.Width = 125;
            // 
            // jobBindingSource
            // 
            this.jobBindingSource.DataMember = "Job";
            this.jobBindingSource.DataSource = this.espace_dbDataSet9;
            // 
            // espace_dbDataSet9
            // 
            this.espace_dbDataSet9.DataSetName = "Espace_dbDataSet9";
            this.espace_dbDataSet9.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Espace.Properties.Resources._2729269_200;
            this.pictureBox1.Location = new System.Drawing.Point(354, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 41;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Tbsalary
            // 
            this.Tbsalary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbsalary.Location = new System.Drawing.Point(197, 149);
            this.Tbsalary.Multiline = true;
            this.Tbsalary.Name = "Tbsalary";
            this.Tbsalary.Size = new System.Drawing.Size(151, 32);
            this.Tbsalary.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(140, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Salary of Job";
            // 
            // Tbname
            // 
            this.Tbname.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbname.Location = new System.Drawing.Point(197, 86);
            this.Tbname.Multiline = true;
            this.Tbname.Name = "Tbname";
            this.Tbname.Size = new System.Drawing.Size(151, 32);
            this.Tbname.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Name";
            // 
            // Tbjob
            // 
            this.Tbjob.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbjob.Location = new System.Drawing.Point(197, 25);
            this.Tbjob.Multiline = true;
            this.Tbjob.Name = "Tbjob";
            this.Tbjob.Size = new System.Drawing.Size(151, 32);
            this.Tbjob.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(75, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Job ID";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(16, 19);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(283, 32);
            this.label1.TabIndex = 17;
            this.label1.Text = "Manage Job Details";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Espace.Properties.Resources.backbutton_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(22, 484);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(79, 39);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 22;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Transparent;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.DodgerBlue;
            this.button3.Location = new System.Drawing.Point(607, 484);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(118, 39);
            this.button3.TabIndex = 21;
            this.button3.Text = "Delete";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Transparent;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.button2.Location = new System.Drawing.Point(405, 484);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(118, 39);
            this.button2.TabIndex = 20;
            this.button2.Text = "Update";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Transparent;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.DodgerBlue;
            this.button1.Location = new System.Drawing.Point(203, 484);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(118, 39);
            this.button1.TabIndex = 19;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // jobTableAdapter
            // 
            this.jobTableAdapter.ClearBeforeFill = true;
            // 
            // colo_JobTableAdapter
            // 
            this.colo_JobTableAdapter.ClearBeforeFill = true;
            // 
            // colonistTableAdapter
            // 
            this.colonistTableAdapter.ClearBeforeFill = true;
            // 
            // Form8
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Espace.Properties.Resources.space_nebula_stars_universe_wallpaper_preview1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(880, 575);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form8";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form8";
            this.Load += new System.EventHandler(this.Form8_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.colonistBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet28)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.coloJobBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.jobBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox Tbsalary;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Tbname;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Tbjob;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private Espace_dbDataSet9 espace_dbDataSet9;
        private System.Windows.Forms.BindingSource jobBindingSource;
        private Espace_dbDataSet9TableAdapters.JobTableAdapter jobTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn jobIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn salaryofjobDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private Espace_dbDataSet10 espace_dbDataSet10;
        private System.Windows.Forms.BindingSource coloJobBindingSource;
        private Espace_dbDataSet10TableAdapters.Colo_JobTableAdapter colo_JobTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colonizationIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jobIDDataGridViewTextBoxColumn1;
        private System.Windows.Forms.ComboBox CmbcoloID;
        private System.Windows.Forms.Label label5;
        private Espace_dbDataSet28 espace_dbDataSet28;
        private System.Windows.Forms.BindingSource colonistBindingSource;
        private Espace_dbDataSet28TableAdapters.ColonistTableAdapter colonistTableAdapter;
    }
}