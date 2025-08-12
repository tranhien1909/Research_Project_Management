namespace Project
{
    partial class frmMain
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnTTNC = new System.Windows.Forms.Button();
            this.btnDuAn = new System.Windows.Forms.Button();
            this.btnNhaNC = new System.Windows.Forms.Button();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pnResearchG = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.gpFunction = new System.Windows.Forms.GroupBox();
            this.btnUpdateG = new System.Windows.Forms.Button();
            this.btnDeleteG = new System.Windows.Forms.Button();
            this.btnAddG = new System.Windows.Forms.Button();
            this.txtGroupName = new System.Windows.Forms.TextBox();
            this.txtCenterName = new System.Windows.Forms.TextBox();
            this.txtGroupID = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCenterID = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.researchProjectManagementDataSet = new Project.ResearchProjectManagementDataSet();
            this.researchCenterTableAdapter = new Project.ResearchProjectManagementDataSetTableAdapters.ResearchCenterTableAdapter();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            this.pnResearchG.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.gpFunction.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet)).BeginInit();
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
            this.panel1.Size = new System.Drawing.Size(233, 606);
            this.panel1.TabIndex = 0;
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
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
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
            // pnResearchG
            // 
            this.pnResearchG.Controls.Add(this.dataGridView1);
            this.pnResearchG.Controls.Add(this.gpFunction);
            this.pnResearchG.Controls.Add(this.txtGroupName);
            this.pnResearchG.Controls.Add(this.txtCenterName);
            this.pnResearchG.Controls.Add(this.txtGroupID);
            this.pnResearchG.Controls.Add(this.label6);
            this.pnResearchG.Controls.Add(this.txtCenterID);
            this.pnResearchG.Controls.Add(this.label8);
            this.pnResearchG.Controls.Add(this.label7);
            this.pnResearchG.Controls.Add(this.label5);
            this.pnResearchG.Controls.Add(this.label4);
            this.pnResearchG.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnResearchG.Location = new System.Drawing.Point(233, 0);
            this.pnResearchG.Name = "pnResearchG";
            this.pnResearchG.Size = new System.Drawing.Size(1017, 606);
            this.pnResearchG.TabIndex = 1;
            // 
            // dataGridView1
            // 
            this.dataGridView1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.BackgroundColor = System.Drawing.SystemColors.Window;
            this.dataGridView1.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            this.dataGridView1.Location = new System.Drawing.Point(11, 230);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(994, 364);
            this.dataGridView1.TabIndex = 7;
            // 
            // gpFunction
            // 
            this.gpFunction.Controls.Add(this.btnUpdateG);
            this.gpFunction.Controls.Add(this.btnDeleteG);
            this.gpFunction.Controls.Add(this.btnAddG);
            this.gpFunction.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.gpFunction.Location = new System.Drawing.Point(796, 37);
            this.gpFunction.Name = "gpFunction";
            this.gpFunction.Size = new System.Drawing.Size(209, 178);
            this.gpFunction.TabIndex = 6;
            this.gpFunction.TabStop = false;
            this.gpFunction.Text = "Chức năng";
            this.gpFunction.Enter += new System.EventHandler(this.gpFunction_Enter);
            // 
            // btnUpdateG
            // 
            this.btnUpdateG.BackColor = System.Drawing.Color.Orange;
            this.btnUpdateG.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnUpdateG.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnUpdateG.ForeColor = System.Drawing.Color.White;
            this.btnUpdateG.Location = new System.Drawing.Point(25, 80);
            this.btnUpdateG.Margin = new System.Windows.Forms.Padding(4);
            this.btnUpdateG.Name = "btnUpdateG";
            this.btnUpdateG.Size = new System.Drawing.Size(162, 40);
            this.btnUpdateG.TabIndex = 5;
            this.btnUpdateG.Text = "Cập nhật";
            this.btnUpdateG.UseVisualStyleBackColor = false;
            this.btnUpdateG.Click += new System.EventHandler(this.btnUpdateG_Click);
            // 
            // btnDeleteG
            // 
            this.btnDeleteG.BackColor = System.Drawing.Color.Red;
            this.btnDeleteG.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnDeleteG.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnDeleteG.ForeColor = System.Drawing.Color.White;
            this.btnDeleteG.Location = new System.Drawing.Point(25, 126);
            this.btnDeleteG.Margin = new System.Windows.Forms.Padding(4);
            this.btnDeleteG.Name = "btnDeleteG";
            this.btnDeleteG.Size = new System.Drawing.Size(162, 40);
            this.btnDeleteG.TabIndex = 4;
            this.btnDeleteG.Text = "Xóa";
            this.btnDeleteG.UseVisualStyleBackColor = false;
            this.btnDeleteG.Click += new System.EventHandler(this.btnDeleteG_Click);
            // 
            // btnAddG
            // 
            this.btnAddG.BackColor = System.Drawing.Color.LimeGreen;
            this.btnAddG.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddG.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.btnAddG.ForeColor = System.Drawing.Color.White;
            this.btnAddG.Location = new System.Drawing.Point(25, 34);
            this.btnAddG.Margin = new System.Windows.Forms.Padding(4);
            this.btnAddG.Name = "btnAddG";
            this.btnAddG.Size = new System.Drawing.Size(162, 40);
            this.btnAddG.TabIndex = 3;
            this.btnAddG.Text = "Thêm";
            this.btnAddG.UseVisualStyleBackColor = false;
            this.btnAddG.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // txtGroupName
            // 
            this.txtGroupName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGroupName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGroupName.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtGroupName.Location = new System.Drawing.Point(204, 165);
            this.txtGroupName.Name = "txtGroupName";
            this.txtGroupName.Size = new System.Drawing.Size(193, 32);
            this.txtGroupName.TabIndex = 5;
            this.txtGroupName.TextChanged += new System.EventHandler(this.textBox6_TextChanged);
            // 
            // txtCenterName
            // 
            this.txtCenterName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCenterName.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtCenterName.Location = new System.Drawing.Point(204, 88);
            this.txtCenterName.Name = "txtCenterName";
            this.txtCenterName.Size = new System.Drawing.Size(193, 32);
            this.txtCenterName.TabIndex = 3;
            // 
            // txtGroupID
            // 
            this.txtGroupID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtGroupID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtGroupID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtGroupID.Location = new System.Drawing.Point(204, 127);
            this.txtGroupID.Name = "txtGroupID";
            this.txtGroupID.Size = new System.Drawing.Size(193, 32);
            this.txtGroupID.TabIndex = 4;
            this.txtGroupID.TextChanged += new System.EventHandler(this.textBox5_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(55, 92);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(146, 28);
            this.label6.TabIndex = 4;
            this.label6.Text = "Tên trung tâm";
            // 
            // txtCenterID
            // 
            this.txtCenterID.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtCenterID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCenterID.Font = new System.Drawing.Font("Segoe UI Semibold", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.txtCenterID.Location = new System.Drawing.Point(204, 50);
            this.txtCenterID.Name = "txtCenterID";
            this.txtCenterID.Size = new System.Drawing.Size(193, 32);
            this.txtCenterID.TabIndex = 2;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(55, 169);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(105, 28);
            this.label8.TabIndex = 4;
            this.label8.Text = "Tên nhóm";
            this.label8.Click += new System.EventHandler(this.label8_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(55, 131);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(102, 28);
            this.label7.TabIndex = 4;
            this.label7.Text = "Mã nhóm";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(55, 54);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(143, 28);
            this.label5.TabIndex = 4;
            this.label5.Text = "Mã trung tâm";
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
            // researchCenterTableAdapter
            // 
            this.researchCenterTableAdapter.ClearBeforeFill = true;
            // 
            // frmMain
            // 
            this.BackColor = System.Drawing.SystemColors.Window;
            this.ClientSize = new System.Drawing.Size(1250, 606);
            this.Controls.Add(this.pnResearchG);
            this.Controls.Add(this.panel1);
            this.Name = "frmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Phần mềm quản lý dự án nghiên cứu ";
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            this.pnResearchG.ResumeLayout(false);
            this.pnResearchG.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.gpFunction.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.researchProjectManagementDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnMenu;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnNNC;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtMaTT;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.Button btnTTNC;
        private System.Windows.Forms.Button btnDuAn;
        private System.Windows.Forms.Button btnNhaNC;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Panel pnResearchG;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtCenterID;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtGroupName;
        private System.Windows.Forms.TextBox txtCenterName;
        private System.Windows.Forms.TextBox txtGroupID;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox gpFunction;
        private System.Windows.Forms.Button btnAddG;
        private System.Windows.Forms.Button btnDeleteG;
        private System.Windows.Forms.Button btnUpdateG;
        private System.Windows.Forms.DataGridView dataGridView1;
        private ResearchProjectManagementDataSet researchProjectManagementDataSet;
        private ResearchProjectManagementDataSetTableAdapters.ResearchCenterTableAdapter researchCenterTableAdapter;
    }
}