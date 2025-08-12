using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Text.RegularExpressions;
using System.Windows.Forms;


namespace Project
{
    public partial class frmSignIU : Form
    {
        SqlConnection connect = new SqlConnection("Data Source=NqPao\\sqlexpress;Initial Catalog=ResearchProjectManagement;Integrated Security=True;Trust Server Certificate=True");

        public frmSignIU()
        {
            InitializeComponent();

        }

        private void frmSignIU_Load(object sender, EventArgs e)
        {
            if (chbHienThiMK.Checked || chbHienThidkMK.Checked)
            {
                txtMatKhauDN.PasswordChar = '\0';
                txtMatkhauDK.PasswordChar = '\0';
                txtXnmkDK.PasswordChar = '\0';
            }
            else
            {
                txtMatKhauDN.PasswordChar = '*';
                txtMatkhauDK.PasswordChar = '*';
                txtXnmkDK.PasswordChar = '*';
            }

        }

        private void chbHienThiMK_CheckedChanged(object sender, EventArgs e)
        {
            txtMatKhauDN.PasswordChar = chbHienThiMK.Checked ? '\0' : '*';
        }

        private void btnDangNhap_Click_1(object sender, EventArgs e)
        {
            if (txtTenDangNhapDN.Text == "" || txtMatKhauDN.Text == "")
            {
                MessageBox.Show("Please fill all blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                try
                {
                    connect.Open();

                    String selectData = "SELECT * FROM [User] WHERE Username = @username AND Password = @password";

                    using (SqlCommand cmd = new SqlCommand(selectData, connect))
                    {
                        cmd.Parameters.AddWithValue("@username", txtTenDangNhapDN.Text.Trim());
                        cmd.Parameters.AddWithValue("@password", txtMatKhauDN.Text.Trim());
                        SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        if (table.Rows.Count >= 1)
                        {
                            MessageBox.Show("Đăng nhập thành công!", "", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            frmMain mainForm = new frmMain();   
                            mainForm.Show();
                            this.Hide(); // Hide the login form
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu hoặc tên đăng nhập không chính xác", "", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        }
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối với cơ sở dữ liệu: " + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
                finally
                {
                    connect.Close();
                }


            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn thoát không?", "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }

        }

        private void label18_Click(object sender, EventArgs e)
        {

        }

        private void lblDangNhap_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnDangKy.Visible = false;
            pnDN.Visible = true;
        }

        private void btnDangKy_Click(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ các textbox
            string username = txtTendangnhapDK.Text.Trim();
            string password = txtMatkhauDK.Text.Trim();
            string confirmPassword = txtXnmkDK.Text.Trim();
            string email = txtEmailDK.Text.Trim();

            // Kiểm tra dữ liệu đầu vào
            if (username == "" || password == "" || confirmPassword == "" || email == "")
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (password != confirmPassword)
            {
                MessageBox.Show("Mật khẩu xác nhận không trùng khớp!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            string emailPattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            if (!Regex.IsMatch(email, emailPattern))
            {
                MessageBox.Show("Email không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                connect.Open();

                // Kiểm tra trùng tên đăng nhập
                string checkUser = "SELECT COUNT(*) FROM [User] WHERE Username = @username";
                using (SqlCommand cmdCheck = new SqlCommand(checkUser, connect))
                {
                    cmdCheck.Parameters.AddWithValue("@username", username);
                    int userExists = (int)cmdCheck.ExecuteScalar();
                    if (userExists > 0)
                    {
                        MessageBox.Show("Tên đăng nhập đã tồn tại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                // Thêm tài khoản mới
                string insertUser = "INSERT INTO [User] (Username, Password, Email) VALUES (@username, @password, @email)";
                using (SqlCommand cmdInsert = new SqlCommand(insertUser, connect))
                {
                    cmdInsert.Parameters.AddWithValue("@username", username);
                    cmdInsert.Parameters.AddWithValue("@password", password);
                    cmdInsert.Parameters.AddWithValue("@email", email);

                    int rows = cmdInsert.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Đăng ký thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        pnDangKy.Visible = false;
                        pnDN.Visible = true;
                    }
                    else
                    {
                        MessageBox.Show("Đăng ký thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối với cơ sở dữ liệu: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connect.Close();
            }
        }

        private void txtXnmkDK_TextChanged(object sender, EventArgs e)
        {
            if (txtMatkhauDK.Text != txtXnmkDK.Text)
            {
                errorProvider1.SetError(txtXnmkDK, "Mật khẩu không trùng khớp!!");
                timer1.Stop();
                timer1.Start();
            }
            else
            {
                errorProvider1.SetError(txtXnmkDK, string.Empty);
                timer1.Stop();
            }
        }

        private void txtMatkhauDK_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmailDK_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblDangKy_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            pnDangKy.Visible = true;
            pnDN.Visible = false;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            timer1.Stop();
            errorProvider1.SetError(txtXnmkDK, string.Empty);
        }

        private void txtTendangnhapDK_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmailDK_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                return;
            }

            // Cho phép chữ, số, @, ., _, -, và phím Back
            if (!char.IsLetterOrDigit(e.KeyChar) &&
                e.KeyChar != '@' &&
                e.KeyChar != '.' &&
                e.KeyChar != '_' &&
                e.KeyChar != '-' &&
                e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MessageBox.Show("Kí tự bạn nhập không hợp lệ! Vui lòng nhập lại.");
            }
        }

        private void txtMatkhauDK_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
            }
        }

        private void txtXnmkDK_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
            }
        }

        private void txtTendangnhapDK_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
            }
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MessageBox.Show("Kí tự bạn nhập không hợp lệ! Vui lòng nhập lại.");
            }
        }

        private void txtTenDangNhapDN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
            }
            if (!char.IsLetterOrDigit(e.KeyChar) && e.KeyChar != (char)Keys.Back)
            {
                e.Handled = true;
                MessageBox.Show("Kí tự bạn nhập không hợp lệ! Vui lòng nhập lại.");
            }
        }

        private void txtMatKhauDN_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
            }
        }

        private void chbHienThidkMK_CheckedChanged(object sender, EventArgs e)
        {
            // Nếu checkbox được chọn thì hiển thị mật khẩu, ngược lại thì ẩn
            if (chbHienThidkMK.Checked)
            {
                txtMatkhauDK.PasswordChar = '\0';
                txtXnmkDK.PasswordChar = '\0';
            }
            else
            {
                txtMatkhauDK.PasswordChar = '*';
                txtXnmkDK.PasswordChar = '*';
            }
        }
    }
}