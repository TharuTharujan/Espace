namespace Espace
{
    partial class Form9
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.colonylotnumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.squarefeetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noofroomDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colonyBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.espace_dbDataSet8 = new Espace.Espace_dbDataSet8();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.Tbfeet = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.Tbroom = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.Tbcolony = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.colonyTableAdapter = new Espace.Espace_dbDataSet8TableAdapters.ColonyTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonyBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.Tbfeet);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.Tbroom);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.Tbcolony);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Location = new System.Drawing.Point(34, 62);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(791, 247);
            this.panel1.TabIndex = 4;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colonylotnumberDataGridViewTextBoxColumn,
            this.squarefeetDataGridViewTextBoxColumn,
            this.noofroomDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.colonyBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(476, 27);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(286, 150);
            this.dataGridView1.TabIndex = 42;
            // 
            // colonylotnumberDataGridViewTextBoxColumn
            // 
            this.colonylotnumberDataGridViewTextBoxColumn.DataPropertyName = "Colony_lot_number";
            this.colonylotnumberDataGridViewTextBoxColumn.HeaderText = "Colony_lot_number";
            this.colonylotnumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.colonylotnumberDataGridViewTextBoxColumn.Name = "colonylotnumberDataGridViewTextBoxColumn";
            this.colonylotnumberDataGridViewTextBoxColumn.Width = 125;
            // 
            // squarefeetDataGridViewTextBoxColumn
            // 
            this.squarefeetDataGridViewTextBoxColumn.DataPropertyName = "Square_feet";
            this.squarefeetDataGridViewTextBoxColumn.HeaderText = "Square_feet";
            this.squarefeetDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.squarefeetDataGridViewTextBoxColumn.Name = "squarefeetDataGridViewTextBoxColumn";
            this.squarefeetDataGridViewTextBoxColumn.Width = 125;
            // 
            // noofroomDataGridViewTextBoxColumn
            // 
            this.noofroomDataGridViewTextBoxColumn.DataPropertyName = "No_of_room";
            this.noofroomDataGridViewTextBoxColumn.HeaderText = "No_of_room";
            this.noofroomDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.noofroomDataGridViewTextBoxColumn.Name = "noofroomDataGridViewTextBoxColumn";
            this.noofroomDataGridViewTextBoxColumn.Width = 125;
            // 
            // colonyBindingSource
            // 
            this.colonyBindingSource.DataMember = "Colony";
            this.colonyBindingSource.DataSource = this.espace_dbDataSet8;
            // 
            // espace_dbDataSet8
            // 
            this.espace_dbDataSet8.DataSetName = "Espace_dbDataSet8";
            this.espace_dbDataSet8.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::Espace.Properties.Resources._2729269_200;
            this.pictureBox1.Location = new System.Drawing.Point(392, 28);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(44, 32);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 41;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Click += new System.EventHandler(this.pictureBox1_Click);
            // 
            // Tbfeet
            // 
            this.Tbfeet.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbfeet.Location = new System.Drawing.Point(235, 145);
            this.Tbfeet.Multiline = true;
            this.Tbfeet.Name = "Tbfeet";
            this.Tbfeet.Size = new System.Drawing.Size(151, 32);
            this.Tbfeet.TabIndex = 5;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(12, 150);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(131, 25);
            this.label4.TabIndex = 4;
            this.label4.Text = "Square Feet";
            // 
            // Tbroom
            // 
            this.Tbroom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbroom.Location = new System.Drawing.Point(235, 82);
            this.Tbroom.Multiline = true;
            this.Tbroom.Name = "Tbroom";
            this.Tbroom.Size = new System.Drawing.Size(151, 32);
            this.Tbroom.TabIndex = 3;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(12, 88);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(124, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "No of Room";
            // 
            // Tbcolony
            // 
            this.Tbcolony.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Tbcolony.Location = new System.Drawing.Point(235, 28);
            this.Tbcolony.Multiline = true;
            this.Tbcolony.Name = "Tbcolony";
            this.Tbcolony.Size = new System.Drawing.Size(151, 32);
            this.Tbcolony.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(12, 28);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(197, 25);
            this.label2.TabIndex = 0;
            this.label2.Text = "Colony Lot Number";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(28, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(329, 32);
            this.label1.TabIndex = 18;
            this.label1.Text = "Manage Colony Details";
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Espace.Properties.Resources.backbutton_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(42, 329);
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
            this.button3.Location = new System.Drawing.Point(598, 329);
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
            this.button2.Location = new System.Drawing.Point(398, 329);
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
            this.button1.Location = new System.Drawing.Point(185, 329);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(118, 39);
            this.button1.TabIndex = 19;
            this.button1.Text = "Add";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // colonyTableAdapter
            // 
            this.colonyTableAdapter.ClearBeforeFill = true;
            // 
            // Form9
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Espace.Properties.Resources.space_nebula_stars_universe_wallpaper_preview1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(866, 426);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form9";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form9";
            this.Load += new System.EventHandler(this.Form9_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonyBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox Tbfeet;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox Tbroom;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox Tbcolony;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private Espace_dbDataSet8 espace_dbDataSet8;
        private System.Windows.Forms.BindingSource colonyBindingSource;
        private Espace_dbDataSet8TableAdapters.ColonyTableAdapter colonyTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colonylotnumberDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn squarefeetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noofroomDataGridViewTextBoxColumn;
    }
}