using SinhVien;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormLogin: Form
    {
        public FormLogin()
        {
            InitializeComponent();
        }
        string connectionString = "Server=.;Database=QUANLYDIEM;Integrated Security=True"; // hoặc thêm User Id/Password nếu không dùng Windows Authentication
        private void btnDangNhap_Click_1(object sender, EventArgs e)
        {
            string username = txtTenDangNhap.Text.Trim();
            string password = txtMatKhau.Text.Trim();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT * FROM TaiKhoan 
                                 WHERE TenDangNhap = @user AND MatKhau = @pass";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@user", username);
                cmd.Parameters.AddWithValue("@pass", password);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    string loaiNguoiDung = reader["LoaiNguoiDung"].ToString();
                    int? maSV = reader["MaSV"] as int?;
                    int? maGV = reader["MaGV"] as int?;

                    MessageBox.Show($"Đăng nhập thành công với vai trò: {loaiNguoiDung}", "Thông báo");

                    // Chuyển form dựa theo loại người dùng
                    this.Hide();

                    if (loaiNguoiDung == "SinhVien")
                    {
                        frmStudent f = new frmStudent(maSV);
                        f.Show();
                    }
                    else if (loaiNguoiDung == "GiangVien")
                    {
                        FormGiangVien f = new FormGiangVien(maGV);
                        f.Show();
                    }
                    else if (loaiNguoiDung == "Admin")
                    {
                        FormAdmin f = new FormAdmin();
                        f.Show();
                    }
                }
                else
                {
                    MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng", "Lỗi đăng nhập");
                }
                conn.Close();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
            Application.Exit();
        }
    }
}
