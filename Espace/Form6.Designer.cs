namespace Espace
{
    partial class Form6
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
            this.Tbtype = new System.Windows.Forms.ComboBox();
            this.Tbsource = new System.Windows.Forms.ComboBox();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.jetcodeDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.powersourceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ejetPowerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet6 = new Espace.Espace_dbDataSet6();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.jetcodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noofpassengerseatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.weightDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeofejetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.madeyearDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nuclearenginepowerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ejetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet5 = new Espace.Espace_dbDataSet5();
            this.Tbseat = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.Tbengine = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.Tbyear = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.Tbweight = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Tbjet = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.ejetTableAdapter = new Espace.Espace_dbDataSet5TableAdapters.EjetTableAdapter();
            this.ejet_PowerTableAdapter = new Espace.Espace_dbDataSet6TableAdapters.Ejet_PowerTableAdapter();
            this.Powersource = new System.Windows.Forms.ListBox();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ejetPowerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ejetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.button4);
            this.panel1.Controls.Add(this.Powersource);
            this.panel1.Controls.Add(this.Tbtype);
            this.panel1.Controls.Add(this.Tbsource);
            this.panel1.Controls.Add(this.dataGridView2);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.Tbseat);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.Tbengine);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.Tbyear);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.Tbweight);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Tbjet);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(41, 49);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1056, 458);
            this.panel1.TabIndex = 2;
            // 
            // Tbtype
            // 
            this.Tbtype.FormattingEnabled = true;
            this.Tbtype.Items.AddRange(new object[] {
            "Nuclear engine jet",
            "Nuclear engine &  Hydro Splitter engine jet",
            " Hydro-Nuc engine jet "});
            this.Tbtype.Location = new System.Drawing.Point(260, 89);
            this.Tbtype.Name = "Tbtype";
            this.Tbtype.Size = new System.Drawing.Size(151, 24);
            this.Tbtype.TabIndex = 42;
            // 
            // Tbsource
            // 
            this.Tbsource.FormattingEnabled = true;
            this.Tbsource.Items.AddRange(new object[] {
            "Nuclear engine ",
            "Hydro Splitter engine",
            "Hydro-Nuc engine"});
            this.Tbsource.Location = new System.Drawing.Point(260, 278);
            this.Tbsource.Name = "Tbsource";
            this.Tbsource.Size = new System.Drawing.Size(151, 24);
            this.Tbsource.TabIndex = 41;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.jetcodeDataGridViewTextBoxColumn1,
            this.powersourceDataGridViewTextBoxColumn});
            this.dataGridView2.DataSource = this.ejetPowerBindingSource;
            this.dataGridView2.Location = new System.Drawing.Point(651, 223);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(388, 150);
            this.dataGridView2.TabIndex = 40;
            // 
            // jetcodeDataGridViewTextBoxColumn1
            // 
            this.jetcodeDataGridViewTextBoxColumn1.DataPropertyName = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn1.HeaderText = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.jetcodeDataGridViewTextBoxColumn1.Name = "jetcodeDataGridViewTextBoxColumn1";
            this.jetcodeDataGridViewTextBoxColumn1.Width = 125;
            // 
            // powersourceDataGridViewTextBoxColumn
            // 
            this.powersourceDataGridViewTextBoxColumn.DataPropertyName = "Power_source";
            this.powersourceDataGridViewTextBoxColumn.HeaderText = "Power_source";
            this.powersourceDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.powersourceDataGridViewTextBoxColumn.Name = "powersourceDataGridViewTextBoxColumn";
            this.powersourceDataGridViewTextBoxColumn.Width = 125;
            // 
            // ejetPowerBindingSource
            // 
            this.ejetPowerBindingSource.DataMember = "Ejet_Power";
            this.ejetPowerBindingSource.DataSource = this.espace_dbDataSet6;
            // 
            // espace_dbDataSet6
            // 
            this.espace_dbDataSet6.DataSetName = "Espace_dbDataSet6";
            this.espace_dbDataSet6.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Espace.Properties.Resources._2729269_200;
            this.pictureBox1.Location = new System.Drawing.Point(417, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 39;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.jetcodeDataGridViewTextBoxColumn,
            this.noofpassengerseatDataGridViewTextBoxColumn,
            this.weightDataGridViewTextBoxColumn,
            this.typeofejetDataGridViewTextBoxColumn,
            this.madeyearDataGridViewTextBoxColumn,
            this.nuclearenginepowerDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.ejetBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(651, 31);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(388, 150);
            this.dataGridView1.TabIndex = 25;
            // 
            // jetcodeDataGridViewTextBoxColumn
            // 
            this.jetcodeDataGridViewTextBoxColumn.DataPropertyName = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn.HeaderText = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jetcodeDataGridViewTextBoxColumn.Name = "jetcodeDataGridViewTextBoxColumn";
            this.jetcodeDataGridViewTextBoxColumn.Width = 125;
            // 
            // noofpassengerseatDataGridViewTextBoxColumn
            // 
            this.noofpassengerseatDataGridViewTextBoxColumn.DataPropertyName = "No_of_passengerseat";
            this.noofpassengerseatDataGridViewTextBoxColumn.HeaderText = "No_of_passengerseat";
            this.noofpassengerseatDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.noofpassengerseatDataGridViewTextBoxColumn.Name = "noofpassengerseatDataGridViewTextBoxColumn";
            this.noofpassengerseatDataGridViewTextBoxColumn.Width = 125;
            // 
            // weightDataGridViewTextBoxColumn
            // 
            this.weightDataGridViewTextBoxColumn.DataPropertyName = "Weight";
            this.weightDataGridViewTextBoxColumn.HeaderText = "Weight";
            this.weightDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.weightDataGridViewTextBoxColumn.Name = "weightDataGridViewTextBoxColumn";
            this.weightDataGridViewTextBoxColumn.Width = 125;
            // 
            // typeofejetDataGridViewTextBoxColumn
            // 
            this.typeofejetDataGridViewTextBoxColumn.DataPropertyName = "Type_of_ejet";
            this.typeofejetDataGridViewTextBoxColumn.HeaderText = "Type_of_ejet";
            this.typeofejetDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.typeofejetDataGridViewTextBoxColumn.Name = "typeofejetDataGridViewTextBoxColumn";
            this.typeofejetDataGridViewTextBoxColumn.Width = 125;
            // 
            // madeyearDataGridViewTextBoxColumn
            // 
            this.madeyearDataGridViewTextBoxColumn.DataPropertyName = "Made_year";
            this.madeyearDataGridViewTextBoxColumn.HeaderText = "Made_year";
            this.madeyearDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.madeyearDataGridViewTextBoxColumn.Name = "madeyearDataGridViewTextBoxColumn";
            this.madeyearDataGridViewTextBoxColumn.Width = 125;
            // 
            // nuclearenginepowerDataGridViewTextBoxColumn
            // 
            this.nuclearenginepowerDataGridViewTextBoxColumn.DataPropertyName = "Nuclearengine_power";
            this.nuclearenginepowerDataGridViewTextBoxColumn.HeaderText = "Nuclearengine_power";
            this.nuclearenginepowerDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nuclearenginepowerDataGridViewTextBoxColumn.Name = "nuclearenginepowerDataGridViewTextBoxColumn";
            this.nuclearenginepowerDataGridViewTextBoxColumn.Width = 125;
            // 
            // ejetBindingSource
            // 
            this.ejetBindingSource.DataMember = "Ejet";
            this.ejetBindingSource.DataSource = this.espace_dbDataSet5;
            // 
            // espace_dbDataSet5
            // 
            this.espace_dbDataSet5.DataSetName = "Espace_dbDataSet5";
            this.espace_dbDataSet5.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // Tbseat
            // 
            this.Tbseat.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbseat.Location = new System.Drawing.Point(260, 341);
            this.Tbseat.Multiline = true;
            this.Tbseat.Name = "Tbseat";
            this.Tbseat.Size = new System.Drawing.Size(151, 32);
            this.Tbseat.TabIndex = 24;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(12, 408);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(221, 25);
            this.label13.TabIndex = 23;
            this.label13.Text = "Nuclear engine power";
            // 
            // Tbengine
            // 
            this.Tbengine.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbengine.Location = new System.Drawing.Point(260, 405);
            this.Tbengine.Multiline = true;
            this.Tbengine.Name = "Tbengine";
            this.Tbengine.Size = new System.Drawing.Size(151, 32);
            this.Tbengine.TabIndex = 20;
            this.Tbengine.TextChanged += new System.EventHandler(this.textBox10_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(12, 346);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(217, 25);
            this.label11.TabIndex = 19;
            this.label11.Text = "No of passenger seat";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(12, 278);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(143, 25);
            this.label6.TabIndex = 8;
            this.label6.Text = "Power source";
            // 
            // Tbyear
            // 
            this.Tbyear.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbyear.Location = new System.Drawing.Point(260, 212);
            this.Tbyear.Multiline = true;
            this.Tbyear.Name = "Tbyear";
            this.Tbyear.Size = new System.Drawing.Size(151, 32);
            this.Tbyear.TabIndex = 7;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(12, 217);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(114, 25);
            this.label5.TabIndex = 6;
            this.label5.Text = "Made year";
            // 
            // Tbweight
            // 
            this.Tbweight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbweight.Location = new System.Drawing.Point(260, 151);
            this.Tbweight.Multiline = true;
            this.Tbweight.Name = "Tbweight";
            this.Tbweight.Size = new System.Drawing.Size(151, 32);
            this.Tbweight.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(80, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Weight";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(126, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Type of ejet";
            // 
            // Tbjet
            // 
            this.Tbjet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbjet.Location = new System.Drawing.Point(260, 25);
            this.Tbjet.Multiline = true;
            this.Tbjet.Name = "Tbjet";
            this.Tbjet.Size = new System.Drawing.Size(151, 32);
            this.Tbjet.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(106, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Jet Code ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(39, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(288, 32);
            this.label1.TabIndex = 16;
            this.label1.Text = "Manage Ejet Details";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Espace.Properties.Resources.backbutton_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(43, 523);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(79, 39);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 27;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Transparent;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.DodgerBlue;
            this.button3.Location = new System.Drawing.Point(645, 523);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(118, 39);
            this.button3.TabIndex = 26;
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
            this.button2.Location = new System.Drawing.Point(435, 523);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(118, 39);
            this.button2.TabIndex = 25;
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
            this.button1.Location = new System.Drawing.Point(216, 523);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(118, 39);
            this.button1.TabIndex = 24;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // ejetTableAdapter
            // 
            this.ejetTableAdapter.ClearBeforeFill = true;
            // 
            // ejet_PowerTableAdapter
            // 
            this.ejet_PowerTableAdapter.ClearBeforeFill = true;
            // 
            // Powersource
            // 
            this.Powersource.FormattingEnabled = true;
            this.Powersource.ItemHeight = 16;
            this.Powersource.Location = new System.Drawing.Point(501, 248);
            this.Powersource.Name = "Powersource";
            this.Powersource.Size = new System.Drawing.Size(120, 84);
            this.Powersource.TabIndex = 43;
            this.Powersource.SelectedIndexChanged += new System.EventHandler(this.Powersource_SelectedIndexChanged);
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(434, 261);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(27, 23);
            this.button4.TabIndex = 44;
            this.button4.Text = "+";
            this.button4.UseVisualStyleBackColor = true;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            // 
            // button5
            // 
            this.button5.Location = new System.Drawing.Point(434, 290);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(27, 22);
            this.button5.TabIndex = 45;
            this.button5.Text = "*";
            this.button5.UseVisualStyleBackColor = true;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // Form6
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Espace.Properties.Resources.space_nebula_stars_universe_wallpaper_preview1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1130, 574);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form6";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form6";
            this.Load += new System.EventHandler(this.Form6_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ejetPowerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ejetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox Tbengine;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox Tbyear;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox Tbweight;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Tbjet;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.TextBox Tbseat;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private Espace_dbDataSet5 espace_dbDataSet5;
        private System.Windows.Forms.BindingSource ejetBindingSource;
        private Espace_dbDataSet5TableAdapters.EjetTableAdapter ejetTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn jetcodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noofpassengerseatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn weightDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeofejetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn madeyearDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nuclearenginepowerDataGridViewTextBoxColumn;
        private Espace_dbDataSet6 espace_dbDataSet6;
        private System.Windows.Forms.BindingSource ejetPowerBindingSource;
        private Espace_dbDataSet6TableAdapters.Ejet_PowerTableAdapter ejet_PowerTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn jetcodeDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn powersourceDataGridViewTextBoxColumn;
        private System.Windows.Forms.ComboBox Tbtype;
        private System.Windows.Forms.ComboBox Tbsource;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.ListBox Powersource;
    }
}