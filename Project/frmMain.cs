using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Project
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnNhaNC_Click(object sender, EventArgs e)
        {
            frmResearcher frm = new frmResearcher();
            frm.Show();
            this.Hide();
            
        }

        private void button6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox6_TextChanged(object sender, EventArgs e)
        {

        }

        private void gpFunction_Enter(object sender, EventArgs e)
        {

        }

        private void LoadResearchData()
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string query = @"SELECT rc.CenterID, rc.CenterName, rg.GroupID, rg.GroupName
                             FROM ResearchCenter rc
                             JOIN ResearchGroup rg ON rc.CenterID = rg.CenterID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable table = new DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table; // dataGridView1 là tên DataGridView trên form
            }
        }

        // Gọi hàm này khi form load hoặc khi cần cập nhật dữ liệu
        private void frmMain_Load(object sender, EventArgs e)
        {
            LoadResearchData();
            


        }

        private void btnUpdateG_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string groupId = txtGroupID.Text.Trim();
            string groupName = txtGroupName.Text.Trim();
            string centerId = txtCenterID.Text.Trim();
            string centerName = txtCenterName.Text.Trim();

            // Kiểm tra dữ liệu nhập vào
            if (string.IsNullOrWhiteSpace(groupId) || string.IsNullOrWhiteSpace(groupName) ||
                string.IsNullOrWhiteSpace(centerId) || string.IsNullOrWhiteSpace(centerName))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin để cập nhật!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Cập nhật thông tin Research Center (nếu cần)
                string updateCenter = "UPDATE ResearchCenter SET CenterName = @CenterName WHERE CenterID = @CenterID";
                using (SqlCommand cmdCenter = new SqlCommand(updateCenter, conn))
                {
                    cmdCenter.Parameters.AddWithValue("@CenterID", centerId);
                    cmdCenter.Parameters.AddWithValue("@CenterName", centerName);
                    cmdCenter.ExecuteNonQuery();
                }

                // Cập nhật thông tin Research Group
                string updateGroup = "UPDATE ResearchGroup SET GroupName = @GroupName, CenterID = @CenterID WHERE GroupID = @GroupID";
                using (SqlCommand cmdGroup = new SqlCommand(updateGroup, conn))
                {
                    cmdGroup.Parameters.AddWithValue("@GroupID", groupId);
                    cmdGroup.Parameters.AddWithValue("@GroupName", groupName);
                    cmdGroup.Parameters.AddWithValue("@CenterID", centerId);
                    int rowsAffected = cmdGroup.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhóm với mã đã nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                LoadResearchData();
            }

            // Làm trống các ô nhập dữ liệu
            txtGroupID.Text = "";
            txtGroupName.Text = "";
            txtCenterID.Text = "";
            txtCenterName.Text = "";
        }

        private void btnDeleteG_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string groupId = txtGroupID.Text.Trim();

            // Kiểm tra dữ liệu nhập vào
            if (string.IsNullOrWhiteSpace(groupId))
            {
                MessageBox.Show("Vui lòng nhập mã nhóm cần xóa!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Xóa Research Group theo GroupID
                string deleteGroup = "DELETE FROM ResearchGroup WHERE GroupID = @GroupID";
                using (SqlCommand cmdGroup = new SqlCommand(deleteGroup, conn))
                {
                    cmdGroup.Parameters.AddWithValue("@GroupID", groupId);
                    int rowsAffected = cmdGroup.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Xóa nhóm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy nhóm với mã đã nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }

                LoadResearchData();
            }

            txtGroupID.Text = "";
            txtGroupName.Text = "";
            txtCenterID.Text = "";
            txtCenterName.Text = "";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True";
            string centerId = txtCenterID.Text.Trim();
            string centerName = txtCenterName.Text.Trim();
            string groupId = txtGroupID.Text.Trim();
            string groupName = txtGroupName.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Kiểm tra trùng GroupID
                string checkGroupId = "SELECT COUNT(*) FROM ResearchGroup WHERE GroupID = @GroupID";
                using (SqlCommand cmdCheck = new SqlCommand(checkGroupId, conn))
                {
                    cmdCheck.Parameters.AddWithValue("@GroupID", groupId);
                    int count = (int)cmdCheck.ExecuteScalar();
                    if (count > 0)
                    {
                        MessageBox.Show("Mã nhóm đã tồn tại, vui lòng nhập mã khác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Thêm Research Center nếu chưa tồn tại
                string insertCenter = "IF NOT EXISTS (SELECT 1 FROM ResearchCenter WHERE CenterID = @CenterID) " +
                                      "INSERT INTO ResearchCenter (CenterID, CenterName) VALUES (@CenterID, @CenterName)";
                using (SqlCommand cmdCenter = new SqlCommand(insertCenter, conn))
                {
                    cmdCenter.Parameters.AddWithValue("@CenterID", centerId);
                    cmdCenter.Parameters.AddWithValue("@CenterName", centerName);
                    cmdCenter.ExecuteNonQuery();
                }

                // Thêm Research Group
                string insertGroup = "INSERT INTO ResearchGroup (GroupID, GroupName, CenterID) VALUES (@GroupID, @GroupName, @CenterID)";
                using (SqlCommand cmdGroup = new SqlCommand(insertGroup, conn))
                {
                    cmdGroup.Parameters.AddWithValue("@GroupID", groupId);
                    cmdGroup.Parameters.AddWithValue("@GroupName", groupName);
                    cmdGroup.Parameters.AddWithValue("@CenterID", centerId);
                    cmdGroup.ExecuteNonQuery();
                }

                MessageBox.Show("Thêm thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadResearchData();
            }
            txtGroupID.Text = "";
            txtGroupName.Text = "";
            txtCenterID.Text = "";
            txtCenterName.Text = "";
        }    

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
            {
                e.Cancel = true;
            }
            base.OnFormClosing(e);
        }

        private void textBox7_TextChanged(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
           
            
        }

        private void btnDuAn_Click(object sender, EventArgs e)
        {
            frmProject frm = new frmProject();
            frm.Show();
            this.Hide();
        }
    }
}
