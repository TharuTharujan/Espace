namespace Espace
{
    partial class Form7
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
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.launchdate = new System.Windows.Forms.DateTimePicker();
            this.returndate = new System.Windows.Forms.DateTimePicker();
            this.cmbjet = new System.Windows.Forms.ComboBox();
            this.ejetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet23 = new Espace.Espace_dbDataSet23();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.tripIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.returndateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.launchdateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jetcodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tripBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet19 = new Espace.Espace_dbDataSet19();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Tbtrip = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.tripTableAdapter = new Espace.Espace_dbDataSet19TableAdapters.TripTableAdapter();
            this.ejetTableAdapter = new Espace.Espace_dbDataSet23TableAdapters.EjetTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ejetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet23)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tripBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet19)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(49, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(287, 32);
            this.label1.TabIndex = 16;
            this.label1.Text = "Manage Trip Details";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.launchdate);
            this.panel1.Controls.Add(this.returndate);
            this.panel1.Controls.Add(this.cmbjet);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Tbtrip);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(38, 55);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(786, 336);
            this.panel1.TabIndex = 17;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // launchdate
            // 
            this.launchdate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.launchdate.Location = new System.Drawing.Point(197, 153);
            this.launchdate.Name = "launchdate";
            this.launchdate.Size = new System.Drawing.Size(151, 22);
            this.launchdate.TabIndex = 43;
            // 
            // returndate
            // 
            this.returndate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.returndate.Location = new System.Drawing.Point(197, 219);
            this.returndate.Name = "returndate";
            this.returndate.Size = new System.Drawing.Size(151, 22);
            this.returndate.TabIndex = 42;
            // 
            // cmbjet
            // 
            this.cmbjet.DataSource = this.ejetBindingSource;
            this.cmbjet.DisplayMember = "Jet_code";
            this.cmbjet.FormattingEnabled = true;
            this.cmbjet.Location = new System.Drawing.Point(197, 89);
            this.cmbjet.Name = "cmbjet";
            this.cmbjet.Size = new System.Drawing.Size(151, 24);
            this.cmbjet.TabIndex = 41;
            this.cmbjet.ValueMember = "Jet_code";
            // 
            // ejetBindingSource
            // 
            this.ejetBindingSource.DataMember = "Ejet";
            this.ejetBindingSource.DataSource = this.espace_dbDataSet23;
            // 
            // espace_dbDataSet23
            // 
            this.espace_dbDataSet23.DataSetName = "Espace_dbDataSet23";
            this.espace_dbDataSet23.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Espace.Properties.Resources._2729269_200;
            this.pictureBox1.Location = new System.Drawing.Point(354, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 40;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.tripIDDataGridViewTextBoxColumn,
            this.returndateDataGridViewTextBoxColumn,
            this.launchdateDataGridViewTextBoxColumn,
            this.jetcodeDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tripBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(441, 25);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(325, 150);
            this.dataGridView1.TabIndex = 8;
            // 
            // tripIDDataGridViewTextBoxColumn
            // 
            this.tripIDDataGridViewTextBoxColumn.DataPropertyName = "Trip_ID";
            this.tripIDDataGridViewTextBoxColumn.HeaderText = "Trip_ID";
            this.tripIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tripIDDataGridViewTextBoxColumn.Name = "tripIDDataGridViewTextBoxColumn";
            this.tripIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // returndateDataGridViewTextBoxColumn
            // 
            this.returndateDataGridViewTextBoxColumn.DataPropertyName = "Return_date";
            this.returndateDataGridViewTextBoxColumn.HeaderText = "Return_date";
            this.returndateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.returndateDataGridViewTextBoxColumn.Name = "returndateDataGridViewTextBoxColumn";
            this.returndateDataGridViewTextBoxColumn.Width = 125;
            // 
            // launchdateDataGridViewTextBoxColumn
            // 
            this.launchdateDataGridViewTextBoxColumn.DataPropertyName = "Launch_date";
            this.launchdateDataGridViewTextBoxColumn.HeaderText = "Launch_date";
            this.launchdateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.launchdateDataGridViewTextBoxColumn.Name = "launchdateDataGridViewTextBoxColumn";
            this.launchdateDataGridViewTextBoxColumn.Width = 125;
            // 
            // jetcodeDataGridViewTextBoxColumn
            // 
            this.jetcodeDataGridViewTextBoxColumn.DataPropertyName = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn.HeaderText = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jetcodeDataGridViewTextBoxColumn.Name = "jetcodeDataGridViewTextBoxColumn";
            this.jetcodeDataGridViewTextBoxColumn.Width = 125;
            // 
            // tripBindingSource
            // 
            this.tripBindingSource.DataMember = "Trip";
            this.tripBindingSource.DataSource = this.espace_dbDataSet19;
            // 
            // espace_dbDataSet19
            // 
            this.espace_dbDataSet19.DataSetName = "Espace_dbDataSet19";
            this.espace_dbDataSet19.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 153);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(134, 25);
            this.label5.TabIndex = 6;
            this.label5.Text = "Launch Date";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 219);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(126, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Return Date";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Jet Code";
            // 
            // Tbtrip
            // 
            this.Tbtrip.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbtrip.Location = new System.Drawing.Point(197, 25);
            this.Tbtrip.Multiline = true;
            this.Tbtrip.Name = "Tbtrip";
            this.Tbtrip.Size = new System.Drawing.Size(151, 32);
            this.Tbtrip.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Trip Id";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Espace.Properties.Resources.backbutton_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(42, 411);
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
            this.button3.Location = new System.Drawing.Point(575, 411);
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
            this.button2.Location = new System.Drawing.Point(369, 411);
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
            this.button1.Location = new System.Drawing.Point(177, 412);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(118, 39);
            this.button1.TabIndex = 19;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // tripTableAdapter
            // 
            this.tripTableAdapter.ClearBeforeFill = true;
            // 
            // ejetTableAdapter
            // 
            this.ejetTableAdapter.ClearBeforeFill = true;
            // 
            // Form7
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Espace.Properties.Resources.space_nebula_stars_universe_wallpaper_preview1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(869, 477);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form7";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form7";
            this.Load += new System.EventHandler(this.Form7_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ejetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet23)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tripBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet19)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Tbtrip;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox cmbjet;
        private System.Windows.Forms.DateTimePicker launchdate;
        private System.Windows.Forms.DateTimePicker returndate;
        private Espace_dbDataSet19 espace_dbDataSet19;
        private System.Windows.Forms.BindingSource tripBindingSource;
        private Espace_dbDataSet19TableAdapters.TripTableAdapter tripTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn tripIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn returndateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn launchdateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jetcodeDataGridViewTextBoxColumn;
        private Espace_dbDataSet23 espace_dbDataSet23;
        private System.Windows.Forms.BindingSource ejetBindingSource;
        private Espace_dbDataSet23TableAdapters.EjetTableAdapter ejetTableAdapter;
    }
}