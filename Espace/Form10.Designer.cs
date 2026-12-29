namespace Espace
{
    partial class Form10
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
            this.cmbjet = new System.Windows.Forms.ComboBox();
            this.ejetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet39 = new Espace.Espace_dbDataSet39();
            this.cmbastronomer = new System.Windows.Forms.ComboBox();
            this.astronomerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet38 = new Espace.Espace_dbDataSet38();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pilotidDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.astronomerIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jetcodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pilotBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet37 = new Espace.Espace_dbDataSet37();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Tbpilot = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.pilotTableAdapter = new Espace.Espace_dbDataSet37TableAdapters.PilotTableAdapter();
            this.astronomerTableAdapter = new Espace.Espace_dbDataSet38TableAdapters.AstronomerTableAdapter();
            this.ejetTableAdapter = new Espace.Espace_dbDataSet39TableAdapters.EjetTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ejetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet39)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.astronomerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet38)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pilotBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet37)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(28, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(296, 32);
            this.label1.TabIndex = 18;
            this.label1.Text = "Manage Pilot Details";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.cmbjet);
            this.panel1.Controls.Add(this.cmbastronomer);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Tbpilot);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(34, 61);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(727, 256);
            this.panel1.TabIndex = 19;
            // 
            // cmbjet
            // 
            this.cmbjet.DataSource = this.ejetBindingSource;
            this.cmbjet.DisplayMember = "Jet_code";
            this.cmbjet.FormattingEnabled = true;
            this.cmbjet.Location = new System.Drawing.Point(197, 153);
            this.cmbjet.Name = "cmbjet";
            this.cmbjet.Size = new System.Drawing.Size(151, 24);
            this.cmbjet.TabIndex = 41;
            this.cmbjet.ValueMember = "Jet_code";
            // 
            // ejetBindingSource
            // 
            this.ejetBindingSource.DataMember = "Ejet";
            this.ejetBindingSource.DataSource = this.espace_dbDataSet39;
            // 
            // espace_dbDataSet39
            // 
            this.espace_dbDataSet39.DataSetName = "Espace_dbDataSet39";
            this.espace_dbDataSet39.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // cmbastronomer
            // 
            this.cmbastronomer.DataSource = this.astronomerBindingSource;
            this.cmbastronomer.DisplayMember = "Astronomer_ID";
            this.cmbastronomer.FormattingEnabled = true;
            this.cmbastronomer.Location = new System.Drawing.Point(197, 89);
            this.cmbastronomer.Name = "cmbastronomer";
            this.cmbastronomer.Size = new System.Drawing.Size(151, 24);
            this.cmbastronomer.TabIndex = 40;
            this.cmbastronomer.ValueMember = "Astronomer_ID";
            // 
            // astronomerBindingSource
            // 
            this.astronomerBindingSource.DataMember = "Astronomer";
            this.astronomerBindingSource.DataSource = this.espace_dbDataSet38;
            // 
            // espace_dbDataSet38
            // 
            this.espace_dbDataSet38.DataSetName = "Espace_dbDataSet38";
            this.espace_dbDataSet38.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Espace.Properties.Resources._2729269_200;
            this.pictureBox1.Location = new System.Drawing.Point(354, 25);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 29);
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
            this.pilotidDataGridViewTextBoxColumn,
            this.astronomerIDDataGridViewTextBoxColumn,
            this.jetcodeDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.pilotBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(414, 25);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(293, 150);
            this.dataGridView1.TabIndex = 6;
            // 
            // pilotidDataGridViewTextBoxColumn
            // 
            this.pilotidDataGridViewTextBoxColumn.DataPropertyName = "Pilot_id";
            this.pilotidDataGridViewTextBoxColumn.HeaderText = "Pilot_id";
            this.pilotidDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.pilotidDataGridViewTextBoxColumn.Name = "pilotidDataGridViewTextBoxColumn";
            this.pilotidDataGridViewTextBoxColumn.Width = 125;
            // 
            // astronomerIDDataGridViewTextBoxColumn
            // 
            this.astronomerIDDataGridViewTextBoxColumn.DataPropertyName = "Astronomer_ID";
            this.astronomerIDDataGridViewTextBoxColumn.HeaderText = "Astronomer_ID";
            this.astronomerIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.astronomerIDDataGridViewTextBoxColumn.Name = "astronomerIDDataGridViewTextBoxColumn";
            this.astronomerIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // jetcodeDataGridViewTextBoxColumn
            // 
            this.jetcodeDataGridViewTextBoxColumn.DataPropertyName = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn.HeaderText = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jetcodeDataGridViewTextBoxColumn.Name = "jetcodeDataGridViewTextBoxColumn";
            this.jetcodeDataGridViewTextBoxColumn.Width = 125;
            // 
            // pilotBindingSource
            // 
            this.pilotBindingSource.DataMember = "Pilot";
            this.pilotBindingSource.DataSource = this.espace_dbDataSet37;
            // 
            // espace_dbDataSet37
            // 
            this.espace_dbDataSet37.DataSetName = "Espace_dbDataSet37";
            this.espace_dbDataSet37.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 152);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(95, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Jet code";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 89);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(150, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "Astronomer ID";
            // 
            // Tbpilot
            // 
            this.Tbpilot.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbpilot.Location = new System.Drawing.Point(197, 25);
            this.Tbpilot.Multiline = true;
            this.Tbpilot.Name = "Tbpilot";
            this.Tbpilot.Size = new System.Drawing.Size(151, 32);
            this.Tbpilot.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(81, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Pilot ID";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Espace.Properties.Resources.backbutton_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(34, 335);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(79, 39);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 23;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Transparent;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Microsoft YaHei UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.DodgerBlue;
            this.button3.Location = new System.Drawing.Point(577, 335);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(118, 39);
            this.button3.TabIndex = 22;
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
            this.button2.Location = new System.Drawing.Point(373, 335);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(118, 39);
            this.button2.TabIndex = 21;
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
            this.button1.Location = new System.Drawing.Point(176, 335);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(118, 39);
            this.button1.TabIndex = 20;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // pilotTableAdapter
            // 
            this.pilotTableAdapter.ClearBeforeFill = true;
            // 
            // astronomerTableAdapter
            // 
            this.astronomerTableAdapter.ClearBeforeFill = true;
            // 
            // ejetTableAdapter
            // 
            this.ejetTableAdapter.ClearBeforeFill = true;
            // 
            // Form10
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Espace.Properties.Resources.space_nebula_stars_universe_wallpaper_preview1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(795, 445);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form10";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form10";
            this.Load += new System.EventHandler(this.Form10_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ejetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet39)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.astronomerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet38)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pilotBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet37)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Tbpilot;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ComboBox cmbjet;
        private System.Windows.Forms.ComboBox cmbastronomer;
        private Espace_dbDataSet37 espace_dbDataSet37;
        private System.Windows.Forms.BindingSource pilotBindingSource;
        private Espace_dbDataSet37TableAdapters.PilotTableAdapter pilotTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn pilotidDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn astronomerIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jetcodeDataGridViewTextBoxColumn;
        private Espace_dbDataSet38 espace_dbDataSet38;
        private System.Windows.Forms.BindingSource astronomerBindingSource;
        private Espace_dbDataSet38TableAdapters.AstronomerTableAdapter astronomerTableAdapter;
        private Espace_dbDataSet39 espace_dbDataSet39;
        private System.Windows.Forms.BindingSource ejetBindingSource;
        private Espace_dbDataSet39TableAdapters.EjetTableAdapter ejetTableAdapter;
    }
}