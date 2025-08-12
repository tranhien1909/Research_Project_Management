using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Project
{
    public partial class frmResearcher : Form
    {
        public frmResearcher()
        {
            InitializeComponent();
        }
        // Nạp dữ liệu lên DataGridView nhà nghiên cứu
        private void LoadResearcherData()
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string query = @"SELECT ResearcherID, Name, Email, GroupID, ResearchField FROM Researcher";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dgvR.DataSource = table; // Nạp dữ liệu mới
            }
        }

        private void frmResearcher_Load(object sender, EventArgs e)
        {
            
            LoadResearcherData();
        }

        // Thêm nhà nghiên cứu
        private void btnAddR_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string researcherId = txtResearcherID.Text.Trim();
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string groupId = txtRGroupID.Text.Trim();
            string researchField = txtResearchField.Text.Trim();

            // Kiểm tra dữ liệu nhập vào
            if (string.IsNullOrWhiteSpace(researcherId) || string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(groupId) || string.IsNullOrWhiteSpace(researchField))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Kiểm tra trùng mã nhà nghiên cứu
                string checkId = "SELECT COUNT(*) FROM Researcher WHERE ResearcherID = @ResearcherID";
                using (SqlCommand cmdCheck = new SqlCommand(checkId, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@ResearcherID", researcherId);
                    int count = (int)cmdCheck.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Mã nhà nghiên cứu đã tồn tại, vui lòng nhập mã khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Thêm nhà nghiên cứu
                string insert = "INSERT INTO Researcher (ResearcherID, Name, Email, GroupID, ResearchField) VALUES (@ResearcherID, @Name, @Email, @GroupID, @ResearchField)";
                using (SqlCommand cmd = new SqlCommand(insert, conn))
                {
                    cmd.Parameters.AddWithValue("@ResearcherID", researcherId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@GroupID", groupId);
                    cmd.Parameters.AddWithValue("@ResearchField", researchField);
                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadResearcherData();
            }

            txtResearcherID.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtRGroupID.Text = "";
            txtResearchField.Text = "";
        }

        // Xóa nhà nghiên cứu
        private void btnDeleteR_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string researcherId = txtResearcherID.Text.Trim();

            if (string.IsNullOrWhiteSpace(researcherId))
            {
                MessageBox.Show("Vui lòng nhập mã nhà nghiên cứu cần xóa!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string delete = "DELETE FROM Researcher WHERE ResearcherID = @ResearcherID";
                using (SqlCommand cmd = new SqlCommand(delete, conn))
                {
                    cmd.Parameters.AddWithValue("@ResearcherID", researcherId);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhà nghiên cứu với mã đã nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                LoadResearcherData();
            }

            txtResearcherID.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtRGroupID.Text = "";
            txtResearchField.Text = "";
        }

        // Cập nhật nhà nghiên cứu
        private void btnUpdateR_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string researcherId = txtResearcherID.Text.Trim();
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string groupId = txtRGroupID.Text.Trim();
            string researchField = txtResearchField.Text.Trim();

            if (string.IsNullOrWhiteSpace(researcherId) || string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(groupId) || string.IsNullOrWhiteSpace(researchField))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin để cập nhật!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string update = "UPDATE Researcher SET Name = @Name, Email = @Email, GroupID = @GroupID, ResearchField = @ResearchField WHERE ResearcherID = @ResearcherID";
                using (SqlCommand cmd = new SqlCommand(update, conn))
                {
                    cmd.Parameters.AddWithValue("@ResearcherID", researcherId);
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@Email", email);
                    cmd.Parameters.AddWithValue("@GroupID", groupId);
                    cmd.Parameters.AddWithValue("@ResearchField", researchField);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhà nghiên cứu với mã đã nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                LoadResearcherData();
            }

            txtResearcherID.Text = "";
            txtName.Text = "";
            txtEmail.Text = "";
            txtRGroupID.Text = "";
            txtResearchField.Text = "";
        }

        private void btnDuAn_Click(object sender, EventArgs e)
        {
            frmProject frmProject = new frmProject();
            frmProject.Show();
            this.Hide();
        }

        private void btnNhaNC_Click(object sender, EventArgs e)
        {

        }

        private void btnTTNC_Click(object sender, EventArgs e)
        {
            frmMain frmMain = new frmMain();
            frmMain.Show();
            this.Hide();
        }
    }
}
