using System;
using System.Data;
using System.Web;
using System.Windows.Forms;
using Microsoft.Data.SqlClient; 

namespace Project
{
    public partial class frmProject : Form
    {
        public frmProject()
        {
            InitializeComponent();
        }

        // Nạp dữ liệu lên DataGridView dự án
        private void LoadProjectData()
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string query = @"SELECT ProjectID, ProjectName, CenterID, StartDate, EndDate, Description, Budget, LeaderID FROM Project";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dgvP.DataSource = table;
            }
        }

        private void frmProject_Load(object sender, EventArgs e)
        {
            LoadProjectData();
        }

        // Thêm dự án
        private void btnAddP_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string projectId = txtProjectID.Text.Trim();
            string projectName = txtProjectName.Text.Trim();
            string centerId = txtCenterID.Text.Trim();
            string description = txtDescription.Text.Trim();
            decimal budget;
            DateTime startDate = dtpStartDate.Value;
            DateTime endDate = dtpEndDate.Value;
            string leaderId = txtLeaderID.Text.Trim();

            // Kiểm tra dữ liệu nhập vào
            if (string.IsNullOrWhiteSpace(projectId) || string.IsNullOrWhiteSpace(projectName) ||
                string.IsNullOrWhiteSpace(centerId) || string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(txtBudget.Text.Trim()) || string.IsNullOrWhiteSpace(leaderId))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!decimal.TryParse(txtBudget.Text.Trim(), out budget))
            {
                MessageBox.Show("Ngân sách phải là số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Kiểm tra trùng mã dự án
                string checkId = "SELECT COUNT(*) FROM Project WHERE ProjectID = @ProjectID";
                using (SqlCommand cmdCheck = new SqlCommand(checkId, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@ProjectID", projectId);
                    int count = (int)cmdCheck.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Mã dự án đã tồn tại, vui lòng nhập mã khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Thêm dự án
                string insert = "INSERT INTO Project (ProjectID, ProjectName, CenterID, StartDate, EndDate, Description, Budget, LeaderID) VALUES (@ProjectID, @ProjectName, @CenterID, @StartDate, @EndDate, @Description, @Budget, @LeaderID)";
                using (SqlCommand cmd = new SqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@ProjectID", projectId);
                    cmd.Parameters.AddWithValue("@ProjectName", projectName);
                    cmd.Parameters.AddWithValue("@CenterID", centerId);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Budget", budget);
                    cmd.Parameters.AddWithValue("@LeaderID", leaderId);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadProjectData();
            }

            txtProjectID.Text = "";
            txtProjectName.Text = "";
            txtCenterID.Text = "";
            txtDescription.Text = "";
            txtBudget.Text = "";
            txtLeaderID.Text = "";
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;
        }

        // Xóa dự án
        private void btnDeleteP_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string projectId = txtProjectID.Text.Trim();

            if (string.IsNullOrWhiteSpace(projectId))
            {
                MessageBox.Show("Vui lòng nhập mã dự án cần xóa!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string delete = "DELETE FROM Project WHERE ProjectID = @ProjectID";
                using (SqlCommand cmd = new SqlCommand(delete, conn))
                {
                    cmd.Parameters.AddWithValue("@ProjectID", projectId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dự án với mã đã nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                LoadProjectData();
            }

            txtProjectID.Text = "";
            txtProjectName.Text = "";
            txtCenterID.Text = "";
            txtDescription.Text = "";
            txtBudget.Text = "";
            txtLeaderID.Text = "";
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;
        }

        // Cập nhật dự án
        private void btnUpdateP_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string projectId = txtProjectID.Text.Trim();
            string projectName = txtProjectName.Text.Trim();
            string centerId = txtCenterID.Text.Trim();
            string description = txtDescription.Text.Trim();
            decimal budget;
            DateTime startDate = dtpStartDate.Value;
            DateTime endDate = dtpEndDate.Value;
            string leaderId = txtLeaderID.Text.Trim();

            if (string.IsNullOrWhiteSpace(projectId) || string.IsNullOrWhiteSpace(projectName) ||
                string.IsNullOrWhiteSpace(centerId) || string.IsNullOrWhiteSpace(description) ||
                string.IsNullOrWhiteSpace(txtBudget.Text.Trim()) || string.IsNullOrWhiteSpace(leaderId))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin để cập nhật!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (!decimal.TryParse(txtBudget.Text.Trim(), out budget))
            {
                MessageBox.Show("Ngân sách phải là số!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string update = "UPDATE Project SET ProjectName = @ProjectName, CenterID = @CenterID, StartDate = @StartDate, EndDate = @EndDate, Description = @Description, Budget = @Budget, LeaderID = @LeaderID WHERE ProjectID = @ProjectID";
                using (SqlCommand cmd = new SqlCommand(update, conn))
                {
                    cmd.Parameters.AddWithValue("@ProjectID", projectId);
                    cmd.Parameters.AddWithValue("@ProjectName", projectName);
                    cmd.Parameters.AddWithValue("@CenterID", centerId);
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    cmd.Parameters.AddWithValue("@Description", description);
                    cmd.Parameters.AddWithValue("@Budget", budget);
                    cmd.Parameters.AddWithValue("@LeaderID", leaderId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy dự án với mã đã nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                LoadProjectData();
            }

            txtProjectID.Text = "";
            txtProjectName.Text = "";
            txtCenterID.Text = "";
            txtDescription.Text = "";
            txtBudget.Text = "";
            txtLeaderID.Text = "";
            dtpStartDate.Value = DateTime.Now;
            dtpEndDate.Value = DateTime.Now;
        }

        private void btnNhaNC_Click(object sender, EventArgs e)
        {
            frmResearcher frm = new frmResearcher();
            frm.Show();
            this.Hide();
        }

        private void btnTTNC_Click(object sender, EventArgs e)
        {
            frmMain frm = new frmMain();
            frm.Show();
            this.Hide();
        }
    }
}
