using System;

namespace Project
{
    partial class frmProject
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnTTNC = new System.Windows.Forms.Button();
            this.btnDuAn = new System.Windows.Forms.Button();
            this.btnNhaNC = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pnResearchG = new System.Windows.Forms.Panel();
            this.dtpEndDate = new System.Windows.Forms.DateTimePicker();
            this.dtpStartDate = new System.Windows.Forms.DateTimePicker();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.dgvP = new System.Windows.Forms.DataGridView();
            this.projectIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.projectNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.descriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.startDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.endDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.budgetDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.centerIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.leaderIDDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.projectBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.researchProjectManagementDataSet1 = new Project.ResearchProjectManagementDataSet1();
            this.gpFunction = new System.Windows.Forms.GroupBox();
            this.btnUpdateP = new System.Windows.Forms.Button();
            this.btnDeleteP = new System.Windows.Forms.Button();
            this.btnAddP = new System.Windows.Forms.Button();
            this.txtProjectName = new System.Windows.Forms.TextBox();
            this.txtGroupID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtLeaderID = new System.Windows.Forms.TextBox();
            this.txtCenterID = new System.Windows.Forms.TextBox();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtProjectID = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.researchProjectManagementDataSet = new Project.ResearchProjectManagementDataSet();
            this.researchProjectManagementDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.projectTableAdapter = new Project.ResearchProjectManagementDataSet1TableAdapters.ProjectTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.pnResearchG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvP)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.projectBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet1)).BeginInit();
            this.gpFunction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.btnDangXuat);
            this.panel1.Controls.Add(this.btnTTNC);
            this.panel1.Controls.Add(this.btnDuAn);
            this.panel1.Controls.Add(this.btnNhaNC);
            this.panel1.Controls.Add(this.pictureBox2);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Left;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(233, 654);
            this.panel1.TabIndex = 1;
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
            // pnResearchG
            // 
            this.pnResearchG.Controls.Add(this.dtpEndDate);
            this.pnResearchG.Controls.Add(this.dtpStartDate);
            this.pnResearchG.Controls.Add(this.txtDescription);
            this.pnResearchG.Controls.Add(this.label9);
            this.pnResearchG.Controls.Add(this.dgvP);
            this.pnResearchG.Controls.Add(this.gpFunction);
            this.pnResearchG.Controls.Add(this.txtProjectName);
            this.pnResearchG.Controls.Add(this.txtGroupID);
            this.pnResearchG.Controls.Add(this.label6);
            this.pnResearchG.Controls.Add(this.txtLeaderID);
            this.pnResearchG.Controls.Add(this.txtCenterID);
            this.pnResearchG.Controls.Add(this.txtBudget);
            this.pnResearchG.Controls.Add(this.label3);
            this.pnResearchG.Controls.Add(this.txtProjectID);
            this.pnResearchG.Controls.Add(this.label2);
            this.pnResearchG.Controls.Add(this.label8);
            this.pnResearchG.Controls.Add(this.label1);
            this.pnResearchG.Controls.Add(this.label7);
            this.pnResearchG.Controls.Add(this.label5);
            this.pnResearchG.Controls.Add(this.label4);
            this.pnResearchG.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnResearchG.Location = new System.Drawing.Point(233, 0);
            this.pnResearchG.Name = "pnResearchG";
            this.pnResearchG.Size = new System.Drawing.Size(1425, 654);
            this.pnResearchG.TabIndex = 2;
            // 
            // dtpEndDate
            // 
            this.dtpEndDate.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.dtpEndDate.Location = new System.Drawing.Point(204, 169);
            this.dtpEndDate.Name = "dtpEndDate";
            this.dtpEndDate.Size = new System.Drawing.Size(307, 32);
            this.dtpEndDate.TabIndex = 11;
            // 
            // dtpStartDate
            // 
            this.dtpStartDate.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.dtpStartDate.Location = new System.Drawing.Point(204, 131);
            this.dtpStartDate.Name = "dtpStartDate";
            this.dtpStartDate.Size = new System.Drawing.Size(307, 32);
            this.dtpStartDate.TabIndex = 10;
            // 
            // txtDescription
            // 
            this.txtDescription.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDescription.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold);
            this.txtDescription.Location = new System.Drawing.Point(603, 50);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(154, 147);
            this.txtDescription.TabIndex = 9;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(529, 54);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(68, 28);
            this.label9.TabIndex = 8;
            this.label9.Text = "Mô tả";
            // 
            // dgvP
            // 
            this.dgvP.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvP.AutoGenerateColumns = false;
            this.dgvP.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvP.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dgvP.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvP.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvP.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvP.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.projectIDDataGridViewTextBoxColumn,
            this.projectNameDataGridViewTextBoxColumn,
            this.descriptionDataGridViewTextBoxColumn,
            this.startDateDataGridViewTextBoxColumn,
            this.endDateDataGridViewTextBoxColumn,
            this.budgetDataGridViewTextBoxColumn,
            this.centerIDDataGridViewTextBoxColumn,
            this.leaderIDDataGridViewTextBoxColumn});
            this.dgvP.DataSource = this.projectBindingSource;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvP.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvP.Location = new System.Drawing.Point(11, 230);
            this.dgvP.Name = "dgvP";
            this.dgvP.RowHeadersWidth = 51;
            this.dgvP.RowTemplate.Height = 24;
            this.dgvP.Size = new System.Drawing.Size(1402, 412);
            this.dgvP.TabIndex = 7;
            // 
            // projectIDDataGridViewTextBoxColumn
            // 
            this.projectIDDataGridViewTextBoxColumn.DataPropertyName = "ProjectID";
            this.projectIDDataGridViewTextBoxColumn.HeaderText = "ProjectID";
            this.projectIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.projectIDDataGridViewTextBoxColumn.Name = "projectIDDataGridViewTextBoxColumn";
            // 
            // projectNameDataGridViewTextBoxColumn
            // 
            this.projectNameDataGridViewTextBoxColumn.DataPropertyName = "ProjectName";
            this.projectNameDataGridViewTextBoxColumn.HeaderText = "ProjectName";
            this.projectNameDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.projectNameDataGridViewTextBoxColumn.Name = "projectNameDataGridViewTextBoxColumn";
            // 
            // descriptionDataGridViewTextBoxColumn
            // 
            this.descriptionDataGridViewTextBoxColumn.DataPropertyName = "Description";
            this.descriptionDataGridViewTextBoxColumn.HeaderText = "Description";
            this.descriptionDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.descriptionDataGridViewTextBoxColumn.Name = "descriptionDataGridViewTextBoxColumn";
            // 
            // startDateDataGridViewTextBoxColumn
            // 
            this.startDateDataGridViewTextBoxColumn.DataPropertyName = "StartDate";
            this.startDateDataGridViewTextBoxColumn.HeaderText = "StartDate";
            this.startDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.startDateDataGridViewTextBoxColumn.Name = "startDateDataGridViewTextBoxColumn";
            // 
            // endDateDataGridViewTextBoxColumn
            // 
            this.endDateDataGridViewTextBoxColumn.DataPropertyName = "EndDate";
            this.endDateDataGridViewTextBoxColumn.HeaderText = "EndDate";
            this.endDateDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.endDateDataGridViewTextBoxColumn.Name = "endDateDataGridViewTextBoxColumn";
            // 
            // budgetDataGridViewTextBoxColumn
            // 
            this.budgetDataGridViewTextBoxColumn.DataPropertyName = "Budget";
            this.budgetDataGridViewTextBoxColumn.HeaderText = "Budget";
            this.budgetDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.budgetDataGridViewTextBoxColumn.Name = "budgetDataGridViewTextBoxColumn";
            // 
            // centerIDDataGridViewTextBoxColumn
            // 
            this.centerIDDataGridViewTextBoxColumn.DataPropertyName = "CenterID";
            this.centerIDDataGridViewTextBoxColumn.HeaderText = "CenterID";
            this.centerIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.centerIDDataGridViewTextBoxColumn.Name = "centerIDDataGridViewTextBoxColumn";
            // 
            // leaderIDDataGridViewTextBoxColumn
            // 
            this.leaderIDDataGridViewTextBoxColumn.DataPropertyName = "LeaderID";
            this.leaderIDDataGridViewTextBoxColumn.HeaderText = "LeaderID";
            this.leaderIDDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.leaderIDDataGridViewTextBoxColumn.Name = "leaderIDDataGridViewTextBoxColumn";
            // 
            // projectBindingSource
            // 
            this.projectBindingSource.DataMember = "Project";
            this.projectBindingSource.DataSource = this.researchProjectManagementDataSet1;
            // 
            // researchProjectManagementDataSet1
            // 
            this.researchProjectManagementDataSet1.DataSetName = "ResearchProjectManagementDataSet1";
            this.researchProjectManagementDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // gpFunction
            // 
            this.gpFunction.Controls.Add(this.btnUpdateP);
            this.gpFunction.Controls.Add(this.btnDeleteP);
            this.gpFunction.Controls.Add(this.btnAddP);
            this.gpFunction.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.gpFunction.Location = new System.Drawing.Point(1204, 37);
            this.gpFunction.Name = "gpFunction";
            this.gpFunction.Size = new System.Drawing.Size(209, 178);
            this.gpFunction.TabIndex = 6;
            this.gpFunction.TabStop = false;
            this.gpFunction.Text = "Chức năng";
            this.gpFunction.Enter += new System.EventHandler(this.gpFunction_Enter);
            // 
            // btnUpdateP
            // 
            this.btnUpdateP.BackColor = System.Drawing.Color.Orange;
            this.btnUpdateP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateP.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnUpdateP.ForeColor = System.Drawing.Color.White;
            this.btnUpdateP.Location = new System.Drawing.Point(25, 80);
            this.btnUpdateP.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdateP.Name = "btnUpdateP";
            this.btnUpdateP.Size = new System.Drawing.Size(162, 40);
            this.btnUpdateP.TabIndex = 5;
            this.btnUpdateP.Text = "Cập nhật";
            this.btnUpdateP.UseVisualStyleBackColor = false;
            this.btnUpdateP.Click += new System.EventHandler(this.btnUpdateP_Click);
            // 
            // btnDeleteP
            // 
            this.btnDeleteP.BackColor = System.Drawing.Color.Red;
            this.btnDeleteP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteP.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteP.ForeColor = System.Drawing.Color.White;
            this.btnDeleteP.Location = new System.Drawing.Point(25, 126);
            this.btnDeleteP.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteP.Name = "btnDeleteP";
            this.btnDeleteP.Size = new System.Drawing.Size(162, 40);
            this.btnDeleteP.TabIndex = 4;
            this.btnDeleteP.Text = "Xóa";
            this.btnDeleteP.UseVisualStyleBackColor = false;
            this.btnDeleteP.Click += new System.EventHandler(this.btnDeleteP_Click);
            // 
            // btnAddP
            // 
            this.btnAddP.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAddP.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddP.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddP.ForeColor = System.Drawing.Color.White;
            this.btnAddP.Location = new System.Drawing.Point(25, 34);
            this.btnAddP.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddP.Name = "btnAddP";
            this.btnAddP.Size = new System.Drawing.Size(162, 40);
            this.btnAddP.TabIndex = 3;
            this.btnAddP.Text = "Thêm";
            this.btnAddP.UseVisualStyleBackColor = false;
            this.btnAddP.Click += new System.EventHandler(this.btnAddP_Click);
            // 
            // txtProjectName
            // 
            this.txtProjectName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProjectName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProjectName.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtProjectName.Location = new System.Drawing.Point(204, 88);
            this.txtProjectName.Name = "txtProjectName";
            this.txtProjectName.Size = new System.Drawing.Size(180, 32);
            this.txtProjectName.TabIndex = 3;
            // 
            // txtGroupID
            // 
            this.txtGroupID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGroupID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGroupID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtGroupID.Location = new System.Drawing.Point(204, 131);
            this.txtGroupID.Name = "txtGroupID";
            this.txtGroupID.Size = new System.Drawing.Size(0, 32);
            this.txtGroupID.TabIndex = 4;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(55, 92);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(105, 28);
            this.label6.TabIndex = 4;
            this.label6.Text = "Tên dự án";
            // 
            // txtLeaderID
            // 
            this.txtLeaderID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtLeaderID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtLeaderID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtLeaderID.Location = new System.Drawing.Point(975, 149);
            this.txtLeaderID.Name = "txtLeaderID";
            this.txtLeaderID.Size = new System.Drawing.Size(180, 32);
            this.txtLeaderID.TabIndex = 2;
            this.txtLeaderID.TextChanged += new System.EventHandler(this.txtCenterID_TextChanged);
            // 
            // txtCenterID
            // 
            this.txtCenterID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCenterID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtCenterID.Location = new System.Drawing.Point(975, 106);
            this.txtCenterID.Name = "txtCenterID";
            this.txtCenterID.Size = new System.Drawing.Size(180, 32);
            this.txtCenterID.TabIndex = 2;
            this.txtCenterID.TextChanged += new System.EventHandler(this.txtCenterID_TextChanged);
            // 
            // txtBudget
            // 
            this.txtBudget.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBudget.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtBudget.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtBudget.Location = new System.Drawing.Point(975, 68);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Size = new System.Drawing.Size(180, 32);
            this.txtBudget.TabIndex = 2;
            this.txtBudget.TextChanged += new System.EventHandler(this.txtCenterID_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(795, 149);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(174, 28);
            this.label3.TabIndex = 4;
            this.label3.Text = "Mã nhóm trưởng";
            this.label3.Click += new System.EventHandler(this.label5_Click);
            // 
            // txtProjectID
            // 
            this.txtProjectID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtProjectID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtProjectID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtProjectID.Location = new System.Drawing.Point(204, 50);
            this.txtProjectID.Name = "txtProjectID";
            this.txtProjectID.Size = new System.Drawing.Size(180, 32);
            this.txtProjectID.TabIndex = 2;
            this.txtProjectID.TextChanged += new System.EventHandler(this.txtCenterID_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(795, 110);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(143, 28);
            this.label2.TabIndex = 4;
            this.label2.Text = "Mã trung tâm";
            this.label2.Click += new System.EventHandler(this.label5_Click);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(55, 169);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(146, 28);
            this.label8.TabIndex = 4;
            this.label8.Text = "Ngày kết thúc";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(795, 72);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(111, 28);
            this.label1.TabIndex = 4;
            this.label1.Text = "Ngân sách";
            this.label1.Click += new System.EventHandler(this.label5_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(55, 131);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(141, 28);
            this.label7.TabIndex = 4;
            this.label7.Text = "Ngày bắt đầu";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(55, 54);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(102, 28);
            this.label5.TabIndex = 4;
            this.label5.Text = "Mã dự án";
            this.label5.Click += new System.EventHandler(this.label5_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Firebrick;
            this.label4.Location = new System.Drawing.Point(6, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(441, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "THÔNG TIN TRUNG TÂM / NHÓM NGHIÊN CỨU";
            // 
            // researchProjectManagementDataSet
            // 
            this.researchProjectManagementDataSet.DataSetName = "ResearchProjectManagementDataSet";
            this.researchProjectManagementDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // researchProjectManagementDataSetBindingSource
            // 
            this.researchProjectManagementDataSetBindingSource.DataSource = this.researchProjectManagementDataSet;
            this.researchProjectManagementDataSetBindingSource.Position = 0;
            // 
            // projectTableAdapter
            // 
            this.projectTableAdapter.ClearBeforeFill = true;
            // 
            // frmProject
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Inherit;
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1658, 654);
            this.Controls.Add(this.pnResearchG);
            this.Controls.Add(this.panel1);
            this.Name = "frmProject";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phần mềm quản lý dự án nghiên cứu ";
            this.Load += new System.EventHandler(this.frmProject_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.pnResearchG.ResumeLayout(false);
            this.pnResearchG.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvP)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.projectBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet1)).EndInit();
            this.gpFunction.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        private void label5_Click(object sender, EventArgs e)
        {
            
        }

        private void txtCenterID_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void gpFunction_Enter(object sender, EventArgs e)
        {
           
        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnTTNC;
        private System.Windows.Forms.Button btnDuAn;
        private System.Windows.Forms.Button btnNhaNC;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel pnResearchG;
        private System.Windows.Forms.DataGridView dgvP;
        private System.Windows.Forms.GroupBox gpFunction;
        private System.Windows.Forms.Button btnUpdateP;
        private System.Windows.Forms.Button btnDeleteP;
        private System.Windows.Forms.Button btnAddP;
        private System.Windows.Forms.TextBox txtProjectName;
        private System.Windows.Forms.TextBox txtGroupID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox txtProjectID;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtLeaderID;
        private System.Windows.Forms.TextBox txtCenterID;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.DateTimePicker dtpStartDate;
        private System.Windows.Forms.DateTimePicker dtpEndDate;
        private System.Windows.Forms.BindingSource researchProjectManagementDataSetBindingSource;
        private ResearchProjectManagementDataSet researchProjectManagementDataSet;
        private ResearchProjectManagementDataSet1 researchProjectManagementDataSet1;
        private System.Windows.Forms.BindingSource projectBindingSource;
        private ResearchProjectManagementDataSet1TableAdapters.ProjectTableAdapter projectTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn projectIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn projectNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn descriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn startDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn endDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn budgetDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn centerIDDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn leaderIDDataGridViewTextBoxColumn;
    }
}