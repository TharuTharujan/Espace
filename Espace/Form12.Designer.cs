namespace Espace
{
    partial class Form12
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
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.espace_dbDataSet43 = new Espace.Espace_dbDataSet43();
            this.colonistBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colonistTableAdapter = new Espace.Espace_dbDataSet43TableAdapters.ColonistTableAdapter();
            this.colonizationIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.firstNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.middleNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.surNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dateofbirthDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.familymembercountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.civilstatusDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.earthaddressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.genderDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.qualificationDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.jetcodeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tripIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colonylotnumberDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridView2 = new System.Windows.Forms.DataGridView();
            this.espace_dbDataSet44 = new Espace.Espace_dbDataSet44();
            this.colonistContactBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.colonist_ContactTableAdapter = new Espace.Espace_dbDataSet44TableAdapters.Colonist_ContactTableAdapter();
            this.colonizationIDDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.contactNoDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet43)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonistBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet44)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonistContactBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(410, 18);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(225, 32);
            this.label1.TabIndex = 15;
            this.label1.Text = "Colonist Report";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.dataGridView2);
            this.panel1.Controls.Add(this.dataGridView1);
            this.panel1.Location = new System.Drawing.Point(42, 53);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(947, 384);
            this.panel1.TabIndex = 16;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colonizationIDDataGridViewTextBoxColumn,
            this.firstNameDataGridViewTextBoxColumn,
            this.middleNameDataGridViewTextBoxColumn,
            this.surNameDataGridViewTextBoxColumn,
            this.dateofbirthDataGridViewTextBoxColumn,
            this.familymembercountDataGridViewTextBoxColumn,
            this.civilstatusDataGridViewTextBoxColumn,
            this.earthaddressDataGridViewTextBoxColumn,
            this.genderDataGridViewTextBoxColumn,
            this.qualificationDataGridViewTextBoxColumn,
            this.jetcodeDataGridViewTextBoxColumn,
            this.tripIDDataGridViewTextBoxColumn,
            this.colonylotnumberDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.colonistBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(22, 48);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(431, 296);
            this.dataGridView1.TabIndex = 0;
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackColor = System.Drawing.Color.Transparent;
            this.pictureBox2.Image = global::Espace.Properties.Resources.backbutton_removebg_preview;
            this.pictureBox2.Location = new System.Drawing.Point(12, 460);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(79, 39);
            this.pictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox2.TabIndex = 19;
            this.pictureBox2.TabStop = false;
            this.pictureBox2.Click += new System.EventHandler(this.pictureBox2_Click);
            // 
            // espace_dbDataSet43
            // 
            this.espace_dbDataSet43.DataSetName = "Espace_dbDataSet43";
            this.espace_dbDataSet43.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // colonistBindingSource
            // 
            this.colonistBindingSource.DataMember = "Colonist";
            this.colonistBindingSource.DataSource = this.espace_dbDataSet43;
            // 
            // colonistTableAdapter
            // 
            this.colonistTableAdapter.ClearBeforeFill = true;
            // 
            // colonizationIDDataGridViewTextBoxColumn
            // 
            this.colonizationIDDataGridViewTextBoxColumn.DataPropertyName = "Colonization_ID";
            this.colonizationIDDataGridViewTextBoxColumn.HeaderText = "Colonization_ID";
            this.colonizationIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.colonizationIDDataGridViewTextBoxColumn.Name = "colonizationIDDataGridViewTextBoxColumn";
            this.colonizationIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // firstNameDataGridViewTextBoxColumn
            // 
            this.firstNameDataGridViewTextBoxColumn.DataPropertyName = "First_Name";
            this.firstNameDataGridViewTextBoxColumn.HeaderText = "First_Name";
            this.firstNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.firstNameDataGridViewTextBoxColumn.Name = "firstNameDataGridViewTextBoxColumn";
            this.firstNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // middleNameDataGridViewTextBoxColumn
            // 
            this.middleNameDataGridViewTextBoxColumn.DataPropertyName = "Middle_Name";
            this.middleNameDataGridViewTextBoxColumn.HeaderText = "Middle_Name";
            this.middleNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.middleNameDataGridViewTextBoxColumn.Name = "middleNameDataGridViewTextBoxColumn";
            this.middleNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // surNameDataGridViewTextBoxColumn
            // 
            this.surNameDataGridViewTextBoxColumn.DataPropertyName = "Sur_Name";
            this.surNameDataGridViewTextBoxColumn.HeaderText = "Sur_Name";
            this.surNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.surNameDataGridViewTextBoxColumn.Name = "surNameDataGridViewTextBoxColumn";
            this.surNameDataGridViewTextBoxColumn.Width = 125;
            // 
            // dateofbirthDataGridViewTextBoxColumn
            // 
            this.dateofbirthDataGridViewTextBoxColumn.DataPropertyName = "Date_of_birth";
            this.dateofbirthDataGridViewTextBoxColumn.HeaderText = "Date_of_birth";
            this.dateofbirthDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.dateofbirthDataGridViewTextBoxColumn.Name = "dateofbirthDataGridViewTextBoxColumn";
            this.dateofbirthDataGridViewTextBoxColumn.Width = 125;
            // 
            // familymembercountDataGridViewTextBoxColumn
            // 
            this.familymembercountDataGridViewTextBoxColumn.DataPropertyName = "Family_member_count";
            this.familymembercountDataGridViewTextBoxColumn.HeaderText = "Family_member_count";
            this.familymembercountDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.familymembercountDataGridViewTextBoxColumn.Name = "familymembercountDataGridViewTextBoxColumn";
            this.familymembercountDataGridViewTextBoxColumn.Width = 125;
            // 
            // civilstatusDataGridViewTextBoxColumn
            // 
            this.civilstatusDataGridViewTextBoxColumn.DataPropertyName = "Civil_status";
            this.civilstatusDataGridViewTextBoxColumn.HeaderText = "Civil_status";
            this.civilstatusDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.civilstatusDataGridViewTextBoxColumn.Name = "civilstatusDataGridViewTextBoxColumn";
            this.civilstatusDataGridViewTextBoxColumn.Width = 125;
            // 
            // earthaddressDataGridViewTextBoxColumn
            // 
            this.earthaddressDataGridViewTextBoxColumn.DataPropertyName = "Earth_address";
            this.earthaddressDataGridViewTextBoxColumn.HeaderText = "Earth_address";
            this.earthaddressDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.earthaddressDataGridViewTextBoxColumn.Name = "earthaddressDataGridViewTextBoxColumn";
            this.earthaddressDataGridViewTextBoxColumn.Width = 125;
            // 
            // genderDataGridViewTextBoxColumn
            // 
            this.genderDataGridViewTextBoxColumn.DataPropertyName = "Gender";
            this.genderDataGridViewTextBoxColumn.HeaderText = "Gender";
            this.genderDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.genderDataGridViewTextBoxColumn.Name = "genderDataGridViewTextBoxColumn";
            this.genderDataGridViewTextBoxColumn.Width = 125;
            // 
            // qualificationDataGridViewTextBoxColumn
            // 
            this.qualificationDataGridViewTextBoxColumn.DataPropertyName = "Qualification";
            this.qualificationDataGridViewTextBoxColumn.HeaderText = "Qualification";
            this.qualificationDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.qualificationDataGridViewTextBoxColumn.Name = "qualificationDataGridViewTextBoxColumn";
            this.qualificationDataGridViewTextBoxColumn.Width = 125;
            // 
            // jetcodeDataGridViewTextBoxColumn
            // 
            this.jetcodeDataGridViewTextBoxColumn.DataPropertyName = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn.HeaderText = "Jet_code";
            this.jetcodeDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.jetcodeDataGridViewTextBoxColumn.Name = "jetcodeDataGridViewTextBoxColumn";
            this.jetcodeDataGridViewTextBoxColumn.Width = 125;
            // 
            // tripIDDataGridViewTextBoxColumn
            // 
            this.tripIDDataGridViewTextBoxColumn.DataPropertyName = "Trip_ID";
            this.tripIDDataGridViewTextBoxColumn.HeaderText = "Trip_ID";
            this.tripIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tripIDDataGridViewTextBoxColumn.Name = "tripIDDataGridViewTextBoxColumn";
            this.tripIDDataGridViewTextBoxColumn.Width = 125;
            // 
            // colonylotnumberDataGridViewTextBoxColumn
            // 
            this.colonylotnumberDataGridViewTextBoxColumn.DataPropertyName = "Colony_lot_number";
            this.colonylotnumberDataGridViewTextBoxColumn.HeaderText = "Colony_lot_number";
            this.colonylotnumberDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.colonylotnumberDataGridViewTextBoxColumn.Name = "colonylotnumberDataGridViewTextBoxColumn";
            this.colonylotnumberDataGridViewTextBoxColumn.Width = 125;
            // 
            // dataGridView2
            // 
            this.dataGridView2.AutoGenerateColumns = false;
            this.dataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView2.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colonizationIDDataGridViewTextBoxColumn1,
            this.contactNoDataGridViewTextBoxColumn});
            this.dataGridView2.DataSource = this.colonistContactBindingSource;
            this.dataGridView2.Location = new System.Drawing.Point(513, 48);
            this.dataGridView2.Name = "dataGridView2";
            this.dataGridView2.RowHeadersWidth = 51;
            this.dataGridView2.RowTemplate.Height = 24;
            this.dataGridView2.Size = new System.Drawing.Size(398, 296);
            this.dataGridView2.TabIndex = 1;
            // 
            // espace_dbDataSet44
            // 
            this.espace_dbDataSet44.DataSetName = "Espace_dbDataSet44";
            this.espace_dbDataSet44.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // colonistContactBindingSource
            // 
            this.colonistContactBindingSource.DataMember = "Colonist_Contact";
            this.colonistContactBindingSource.DataSource = this.espace_dbDataSet44;
            // 
            // colonist_ContactTableAdapter
            // 
            this.colonist_ContactTableAdapter.ClearBeforeFill = true;
            // 
            // colonizationIDDataGridViewTextBoxColumn1
            // 
            this.colonizationIDDataGridViewTextBoxColumn1.DataPropertyName = "Colonization_ID";
            this.colonizationIDDataGridViewTextBoxColumn1.HeaderText = "Colonization_ID";
            this.colonizationIDDataGridViewTextBoxColumn1.MinimumWidth = 6;
            this.colonizationIDDataGridViewTextBoxColumn1.Name = "colonizationIDDataGridViewTextBoxColumn1";
            this.colonizationIDDataGridViewTextBoxColumn1.Width = 125;
            // 
            // contactNoDataGridViewTextBoxColumn
            // 
            this.contactNoDataGridViewTextBoxColumn.DataPropertyName = "Contact_No";
            this.contactNoDataGridViewTextBoxColumn.HeaderText = "Contact_No";
            this.contactNoDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.contactNoDataGridViewTextBoxColumn.Name = "contactNoDataGridViewTextBoxColumn";
            this.contactNoDataGridViewTextBoxColumn.Width = 125;
            // 
            // Form12
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::Espace.Properties.Resources.space_nebula_stars_universe_wallpaper_preview1;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(1034, 511);
            this.Controls.Add(this.pictureBox2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.label1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "Form12";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Form12";
            this.Load += new System.EventHandler(this.Form12_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet43)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonistBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.espace_dbDataSet44)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.colonistContactBindingSource)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.PictureBox pictureBox2;
        private Espace_dbDataSet43 espace_dbDataSet43;
        private System.Windows.Forms.BindingSource colonistBindingSource;
        private Espace_dbDataSet43TableAdapters.ColonistTableAdapter colonistTableAdapter;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.DataGridViewTextBoxColumn colonizationIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn firstNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn middleNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn surNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn dateofbirthDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn familymembercountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn civilstatusDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn earthaddressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn genderDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn qualificationDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn jetcodeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tripIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn colonylotnumberDataGridViewTextBoxColumn;
        private Espace_dbDataSet44 espace_dbDataSet44;
        private System.Windows.Forms.BindingSource colonistContactBindingSource;
        private Espace_dbDataSet44TableAdapters.Colonist_ContactTableAdapter colonist_ContactTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn colonizationIDDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn contactNoDataGridViewTextBoxColumn;
    }
}