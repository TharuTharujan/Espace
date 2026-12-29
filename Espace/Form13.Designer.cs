namespace Espace
{
    partial class Form13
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
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.espace_dbDataSet45 = new Espace.Espace_dbDataSet45();
            this.ejetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ejetTableAdapter = new Espace.Espace_dbDataSet45TableAdapters.EjetTableAdapter();
            this.jetcodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.noofpassengerseatDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.weightDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeofejetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.madeyearDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nuclearenginepowerDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.espace_dbDataSet46 = new Espace.Espace_dbDataSet46();
            this.ejetPowerBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.ejet_PowerTableAdapter = new Espace.Espace_dbDataSet46TableAdapters.Ejet_PowerTableAdapter();
            this.jetcodeDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.powersourceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet45)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ejetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet46)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.ejetPowerBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView2);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(41, 51);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(947, 384);
            this.panel1.TabIndex = 18;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.jetcodeDataGridViewTextBoxColumn1,
            this.powersourceDataGridViewTextBoxColumn});
            this.dataGridView2.DataSource = this.ejetPowerBindingSource;
            this.dataGridView2.Location = new System.Drawing.Point(513, 48);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(398, 296);
            this.dataGridView2.TabIndex = 1;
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
            this.dataGridView1.Location = new System.Drawing.Point(22, 48);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(431, 296);
            this.dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(442, 11);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(167, 32);
            this.label1.TabIndex = 17;
            this.label1.Text = "Ejet Report";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // espace_dbDataSet45
            // 
            this.espace_dbDataSet45.DataSetName = "Espace_dbDataSet45";
            this.espace_dbDataSet45.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ejetBindingSource
            // 
            this.ejetBindingSource.DataMember = "Ejet";
            this.ejetBindingSource.DataSource = this.espace_dbDataSet45;
            // 
            // ejetTableAdapter
            // 
            this.ejetTableAdapter.ClearBeforeFill = true;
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
            // espace_dbDataSet46
            // 
            this.espace_dbDataSet46.DataSetName = "Espace_dbDataSet46";
            this.espace_dbDataSet46.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // ejetPowerBindingSource
            // 
            this.ejetPowerBindingSource.DataMember = "Ejet_Power";
            this.ejetPowerBindingSource.DataSource = this.espace_dbDataSet46;
            // 
            // ejet_PowerTableAdapter
            // 
            this.ejet_PowerTableAdapter.ClearBeforeFill = true;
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
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Espace.Properties.Resources.backbutton_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(10, 458);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(79, 39);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 20;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // Form13
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Espace.Properties.Resources.space_nebula_stars_universe_wallpaper_preview1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1025, 513);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form13";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form13";
            this.Load += new System.EventHandler(this.Form13_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet45)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ejetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet46)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.ejetPowerBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label label1;
        private Espace_dbDataSet45 espace_dbDataSet45;
        private System.Windows.Forms.BindingSource ejetBindingSource;
        private Espace_dbDataSet45TableAdapters.EjetTableAdapter ejetTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn jetcodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn noofpassengerseatDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn weightDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeofejetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn madeyearDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nuclearenginepowerDataGridViewTextBoxColumn;
        private Espace_dbDataSet46 espace_dbDataSet46;
        private System.Windows.Forms.BindingSource ejetPowerBindingSource;
        private Espace_dbDataSet46TableAdapters.Ejet_PowerTableAdapter ejet_PowerTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn jetcodeDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn powersourceDataGridViewTextBoxColumn;
        private System.Windows.Forms.PictureBox pictureBox2;
    }
}