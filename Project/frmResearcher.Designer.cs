namespace Project
{
    partial class frmResearcher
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnResearcher = new System.Windows.Forms.Panel();
            this.label14 = new System.Windows.Forms.Label();
            this.dgvR = new System.Windows.Forms.DataGridView();
            this.researchProjectManagementDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.researchProjectManagementDataSet = new Project.ResearchProjectManagementDataSet();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnUpdateR = new System.Windows.Forms.Button();
            this.btnDeleteR = new System.Windows.Forms.Button();
            this.btnAddR = new System.Windows.Forms.Button();
            this.txtResearchField = new System.Windows.Forms.TextBox();
            this.txtRGroupID = new System.Windows.Forms.TextBox();
            this.txtName = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txtResearcherID = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.lblResearcher = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnTTNC = new System.Windows.Forms.Button();
            this.btnDuAn = new System.Windows.Forms.Button();
            this.btnNhaNC = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.researchProjectManagementDataSet1 = new Project.ResearchProjectManagementDataSet1();
            this.researcherBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.researcherTableAdapter = new Project.ResearchProjectManagementDataSet1TableAdapters.ResearcherTableAdapter();
            this.researcherIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.emailDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.researchFieldDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.pnResearcher.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.researcherBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // pnResearcher
            // 
            this.pnResearcher.BackColor = System.Drawing.SystemColors.Window;
            this.pnResearcher.Controls.Add(this.label14);
            this.pnResearcher.Controls.Add(this.dgvR);
            this.pnResearcher.Controls.Add(this.groupBox1);
            this.pnResearcher.Controls.Add(this.txtResearchField);
            this.pnResearcher.Controls.Add(this.txtRGroupID);
            this.pnResearcher.Controls.Add(this.txtName);
            this.pnResearcher.Controls.Add(this.txtEmail);
            this.pnResearcher.Controls.Add(this.label10);
            this.pnResearcher.Controls.Add(this.label9);
            this.pnResearcher.Controls.Add(this.label13);
            this.pnResearcher.Controls.Add(this.txtResearcherID);
            this.pnResearcher.Controls.Add(this.label11);
            this.pnResearcher.Controls.Add(this.label12);
            this.pnResearcher.Controls.Add(this.lblResearcher);
            this.pnResearcher.Dock = System.Windows.Forms.DockStyle.Right;
            this.pnResearcher.Location = new System.Drawing.Point(233, 0);
            this.pnResearcher.Name = "pnResearcher";
            this.pnResearcher.Size = new System.Drawing.Size(1017, 606);
            this.pnResearcher.TabIndex = 9;
            // 
            // label14
            // 
            this.label14.AllowDrop = true;
            this.label14.AutoSize = true;
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label14.Location = new System.Drawing.Point(452, 126);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(118, 28);
            this.label14.TabIndex = 8;
            this.label14.Text = "nghiên cứu";
            // 
            // dgvR
            // 
            this.dgvR.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvR.AutoGenerateColumns = false;
            this.dgvR.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvR.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvR.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvR.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle9;
            this.dgvR.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvR.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.researcherIDDataGridViewTextBoxColumn,
            this.nameDataGridViewTextBoxColumn,
            this.emailDataGridViewTextBoxColumn,
            this.researchFieldDataGridViewTextBoxColumn,
            this.groupIDDataGridViewTextBoxColumn});
            this.dgvR.DataSource = this.researcherBindingSource;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvR.DefaultCellStyle = dataGridViewCellStyle10;
            this.dgvR.Location = new System.Drawing.Point(11, 220);
            this.dgvR.Name = "dgvR";
            this.dgvR.RowHeadersWidth = 51;
            this.dgvR.RowTemplate.Height = 24;
            this.dgvR.Size = new System.Drawing.Size(994, 364);
            this.dgvR.TabIndex = 7;
            // 
            // researchProjectManagementDataSetBindingSource
            // 
            this.researchProjectManagementDataSetBindingSource.DataSource = this.researchProjectManagementDataSet;
            this.researchProjectManagementDataSetBindingSource.Position = 0;
            // 
            // researchProjectManagementDataSet
            // 
            this.researchProjectManagementDataSet.DataSetName = "ResearchProjectManagementDataSet";
            this.researchProjectManagementDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnUpdateR);
            this.groupBox1.Controls.Add(this.btnDeleteR);
            this.groupBox1.Controls.Add(this.btnAddR);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(796, 34);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(209, 178);
            this.groupBox1.TabIndex = 6;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Chức năng";
            // 
            // btnUpdateR
            // 
            this.btnUpdateR.BackColor = System.Drawing.Color.Orange;
            this.btnUpdateR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateR.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnUpdateR.ForeColor = System.Drawing.Color.White;
            this.btnUpdateR.Location = new System.Drawing.Point(25, 80);
            this.btnUpdateR.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdateR.Name = "btnUpdateR";
            this.btnUpdateR.Size = new System.Drawing.Size(162, 40);
            this.btnUpdateR.TabIndex = 5;
            this.btnUpdateR.Text = "Cập nhật";
            this.btnUpdateR.UseVisualStyleBackColor = false;
            this.btnUpdateR.Click += new System.EventHandler(this.btnUpdateR_Click);
            // 
            // btnDeleteR
            // 
            this.btnDeleteR.BackColor = System.Drawing.Color.Red;
            this.btnDeleteR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteR.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteR.ForeColor = System.Drawing.Color.White;
            this.btnDeleteR.Location = new System.Drawing.Point(25, 126);
            this.btnDeleteR.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteR.Name = "btnDeleteR";
            this.btnDeleteR.Size = new System.Drawing.Size(162, 40);
            this.btnDeleteR.TabIndex = 4;
            this.btnDeleteR.Text = "Xóa";
            this.btnDeleteR.UseVisualStyleBackColor = false;
            this.btnDeleteR.Click += new System.EventHandler(this.btnDeleteR_Click);
            // 
            // btnAddR
            // 
            this.btnAddR.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAddR.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddR.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddR.ForeColor = System.Drawing.Color.White;
            this.btnAddR.Location = new System.Drawing.Point(25, 34);
            this.btnAddR.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddR.Name = "btnAddR";
            this.btnAddR.Size = new System.Drawing.Size(162, 40);
            this.btnAddR.TabIndex = 3;
            this.btnAddR.Text = "Thêm";
            this.btnAddR.UseVisualStyleBackColor = false;
            this.btnAddR.Click += new System.EventHandler(this.btnAddR_Click);
            // 
            // txtResearchField
            // 
            this.txtResearchField.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtResearchField.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtResearchField.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtResearchField.Location = new System.Drawing.Point(576, 114);
            this.txtResearchField.Name = "txtResearchField";
            this.txtResearchField.Size = new System.Drawing.Size(193, 32);
            this.txtResearchField.TabIndex = 5;
            // 
            // txtRGroupID
            // 
            this.txtRGroupID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtRGroupID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtRGroupID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtRGroupID.Location = new System.Drawing.Point(576, 55);
            this.txtRGroupID.Name = "txtRGroupID";
            this.txtRGroupID.Size = new System.Drawing.Size(193, 32);
            this.txtRGroupID.TabIndex = 5;
            // 
            // txtName
            // 
            this.txtName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtName.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtName.Location = new System.Drawing.Point(202, 95);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(193, 32);
            this.txtName.TabIndex = 3;
            // 
            // txtEmail
            // 
            this.txtEmail.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtEmail.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtEmail.Location = new System.Drawing.Point(202, 133);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(193, 32);
            this.txtEmail.TabIndex = 4;
            // 
            // label10
            // 
            this.label10.AllowDrop = true;
            this.label10.AutoSize = true;
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(452, 99);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(98, 28);
            this.label10.TabIndex = 4;
            this.label10.Text = "Lĩnh vực ";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(55, 99);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(104, 28);
            this.label9.TabIndex = 4;
            this.label9.Text = "Họ và tên";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(452, 59);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(102, 28);
            this.label13.TabIndex = 4;
            this.label13.Text = "Mã nhóm";
            // 
            // txtResearcherID
            // 
            this.txtResearcherID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtResearcherID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtResearcherID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtResearcherID.Location = new System.Drawing.Point(202, 55);
            this.txtResearcherID.Name = "txtResearcherID";
            this.txtResearcherID.Size = new System.Drawing.Size(193, 32);
            this.txtResearcherID.TabIndex = 2;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label11.Location = new System.Drawing.Point(55, 137);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(64, 28);
            this.label11.TabIndex = 4;
            this.label11.Text = "Email";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label12.Location = new System.Drawing.Point(55, 59);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(141, 28);
            this.label12.TabIndex = 4;
            this.label12.Text = "Mã nhân viên";
            // 
            // lblResearcher
            // 
            this.lblResearcher.AutoSize = true;
            this.lblResearcher.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.lblResearcher.ForeColor = System.Drawing.Color.Firebrick;
            this.lblResearcher.Location = new System.Drawing.Point(6, 9);
            this.lblResearcher.Name = "lblResearcher";
            this.lblResearcher.Size = new System.Drawing.Size(292, 25);
            this.lblResearcher.TabIndex = 3;
            this.lblResearcher.Text = "THÔNG TIN NHÀ NGHIÊN CỨU";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Window;
            this.panel1.Controls.Add(this.btnDangXuat);
            this.panel1.Controls.Add(this.btnTTNC);
            this.panel1.Controls.Add(this.btnDuAn);
            this.panel1.Controls.Add(this.btnNhaNC);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(233, 606);
            this.panel1.TabIndex = 10;
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.Firebrick;
            this.btnDangXuat.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDangXuat.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDangXuat.ForeColor = System.Drawing.Color.White;
            this.btnDangXuat.Location = new System.Drawing.Point(24, 450);
            this.btnDangXuat.Margin = new System.Windows.Forms.Padding(4);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(184, 61);
            this.btnDangXuat.TabIndex = 2;
            this.btnDangXuat.Text = "Đăng Xuất";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            // 
            // btnTTNC
            // 
            this.btnTTNC.BackColor = System.Drawing.Color.Firebrick;
            this.btnTTNC.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTTNC.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnTTNC.ForeColor = System.Drawing.Color.White;
            this.btnTTNC.Location = new System.Drawing.Point(24, 343);
            this.btnTTNC.Margin = new System.Windows.Forms.Padding(4);
            this.btnTTNC.Name = "btnTTNC";
            this.btnTTNC.Size = new System.Drawing.Size(184, 99);
            this.btnTTNC.TabIndex = 2;
            this.btnTTNC.Text = "Trung Tâm / Nhóm Nghiên Cứu";
            this.btnTTNC.UseVisualStyleBackColor = false;
            this.btnTTNC.Click += new System.EventHandler(this.btnTTNC_Click);
            // 
            // btnDuAn
            // 
            this.btnDuAn.BackColor = System.Drawing.Color.Firebrick;
            this.btnDuAn.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDuAn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDuAn.ForeColor = System.Drawing.Color.White;
            this.btnDuAn.Location = new System.Drawing.Point(24, 205);
            this.btnDuAn.Margin = new System.Windows.Forms.Padding(4);
            this.btnDuAn.Name = "btnDuAn";
            this.btnDuAn.Size = new System.Drawing.Size(184, 61);
            this.btnDuAn.TabIndex = 2;
            this.btnDuAn.Text = "Dự Án";
            this.btnDuAn.UseVisualStyleBackColor = false;
            this.btnDuAn.Click += new System.EventHandler(this.btnDuAn_Click);
            // 
            // btnNhaNC
            // 
            this.btnNhaNC.BackColor = System.Drawing.Color.Firebrick;
            this.btnNhaNC.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnNhaNC.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnNhaNC.ForeColor = System.Drawing.Color.White;
            this.btnNhaNC.Location = new System.Drawing.Point(24, 274);
            this.btnNhaNC.Margin = new System.Windows.Forms.Padding(4);
            this.btnNhaNC.Name = "btnNhaNC";
            this.btnNhaNC.Size = new System.Drawing.Size(184, 61);
            this.btnNhaNC.TabIndex = 2;
            this.btnNhaNC.Text = "Nhà Nghiên Cứu";
            this.btnNhaNC.UseVisualStyleBackColor = false;
            this.btnNhaNC.Click += new System.EventHandler(this.btnNhaNC_Click);
            // 
            // pictureBox2
            // 
            this.pictureBox2.BackgroundImage = global::Project.Properties.Resources._2410523;
            this.pictureBox2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pictureBox2.Location = new System.Drawing.Point(0, 0);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(233, 181);
            this.pictureBox2.TabIndex = 0;
            this.pictureBox2.TabStop = false;
            // 
            // researchProjectManagementDataSet1
            // 
            this.researchProjectManagementDataSet1.DataSetName = "ResearchProjectManagementDataSet1";
            this.researchProjectManagementDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // researcherBindingSource
            // 
            this.researcherBindingSource.DataMember = "Researcher";
            this.researcherBindingSource.DataSource = this.researchProjectManagementDataSet1;
            // 
            // researcherTableAdapter
            // 
            this.researcherTableAdapter.ClearBeforeFill = true;
            // 
            // researcherIDDataGridViewTextBoxColumn
            // 
            this.researcherIDDataGridViewTextBoxColumn.DataPropertyName = "ResearcherID";
            this.researcherIDDataGridViewTextBoxColumn.HeaderText = "ResearcherID";
            this.researcherIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.researcherIDDataGridViewTextBoxColumn.Name = "researcherIDDataGridViewTextBoxColumn";
            // 
            // nameDataGridViewTextBoxColumn
            // 
            this.nameDataGridViewTextBoxColumn.DataPropertyName = "Name";
            this.nameDataGridViewTextBoxColumn.HeaderText = "Name";
            this.nameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.nameDataGridViewTextBoxColumn.Name = "nameDataGridViewTextBoxColumn";
            // 
            // emailDataGridViewTextBoxColumn
            // 
            this.emailDataGridViewTextBoxColumn.DataPropertyName = "Email";
            this.emailDataGridViewTextBoxColumn.HeaderText = "Email";
            this.emailDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.emailDataGridViewTextBoxColumn.Name = "emailDataGridViewTextBoxColumn";
            // 
            // researchFieldDataGridViewTextBoxColumn
            // 
            this.researchFieldDataGridViewTextBoxColumn.DataPropertyName = "ResearchField";
            this.researchFieldDataGridViewTextBoxColumn.HeaderText = "ResearchField";
            this.researchFieldDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.researchFieldDataGridViewTextBoxColumn.Name = "researchFieldDataGridViewTextBoxColumn";
            // 
            // groupIDDataGridViewTextBoxColumn
            // 
            this.groupIDDataGridViewTextBoxColumn.DataPropertyName = "GroupID";
            this.groupIDDataGridViewTextBoxColumn.HeaderText = "GroupID";
            this.groupIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.groupIDDataGridViewTextBoxColumn.Name = "groupIDDataGridViewTextBoxColumn";
            // 
            // frmResearcher
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.ClientSize = new System.Drawing.Size(1250, 606);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnResearcher);
            this.Name = "frmResearcher";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phần mềm quản lí dự án nghiên cứu";
            this.Load += new System.EventHandler(this.frmResearcher_Load);
            this.pnResearcher.ResumeLayout(false);
            this.pnResearcher.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvR)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.researcherBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnResearcher;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.DataGridView dgvR;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnUpdateR;
        private System.Windows.Forms.Button btnDeleteR;
        private System.Windows.Forms.Button btnAddR;
        private System.Windows.Forms.TextBox txtResearchField;
        private System.Windows.Forms.TextBox txtRGroupID;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.TextBox txtResearcherID;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label lblResearcher;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnTTNC;
        private System.Windows.Forms.Button btnDuAn;
        private System.Windows.Forms.Button btnNhaNC;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.BindingSource researchProjectManagementDataSetBindingSource;
        private ResearchProjectManagementDataSet researchProjectManagementDataSet;
        private ResearchProjectManagementDataSet1 researchProjectManagementDataSet1;
        private System.Windows.Forms.BindingSource researcherBindingSource;
        private ResearchProjectManagementDataSet1TableAdapters.ResearcherTableAdapter researcherTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn researcherIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn nameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn emailDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn researchFieldDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn groupIDDataGridViewTextBoxColumn;
    }
}