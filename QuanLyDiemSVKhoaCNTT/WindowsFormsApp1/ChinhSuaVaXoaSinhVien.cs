using BLLLib;
using DALLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class ChinhSuaVaXoaSinhVien: Form
    {
        SinhVienBLL sinhVienBLL = new SinhVienBLL();
        SinhVienClass sinhVien = new SinhVienClass();
        public ChinhSuaVaXoaSinhVien()
        {
            InitializeComponent();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string input = txtMSSV.Text.Trim();
            int maSV;

            if (int.TryParse(input, out maSV))
            {
                // Chuyển thành công, biến maSV đã là kiểu int
                sinhVien.MaSV = maSV;
            }
            else
            {
                // Chuyển thất bại
                MessageBox.Show("Mã sinh viên không hợp lệ!");
                return;
            }
            string error = string.Empty;
            if (sinhVienBLL.DeleteSinhVien(maSV, out error))
            {
                MessageBox.Show("Xóa sinh viên thành công!");
            }
            else
            {

                MessageBox.Show("Xóa sinh viên thất bại: " + error);
                return;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string input = txtMSSV.Text.Trim();
            int maSV;

            if (int.TryParse(input, out maSV))
            {
                // Chuyển thành công, biến maSV đã là kiểu int
                sinhVien.MaSV = maSV;
            }
            else
            {
                // Chuyển thất bại
                MessageBox.Show("Mã sinh viên không hợp lệ!");
                return;
            }
            sinhVien.HoTen = txtHoTen.Text.Trim();
            sinhVien.GioiTinh = txtGioiTinh.Text.Trim();
            sinhVien.NgaySinh = dtpNgaySinh.Value;
            sinhVien.Email = txtEmail.Text.Trim();
            sinhVien.SDT = txtSDT.Text.Trim();
            sinhVien.MaLH = txtMaLH.Text.Trim();
            sinhVien.QueQuan = txtQueQuan.Text.Trim();
            string error = string.Empty;
            if (sinhVienBLL.UpdateSinhVien(sinhVien, out error))
            {
                MessageBox.Show("Chỉnh sửa sinh viên thành công!");
            }
            else
            {

                MessageBox.Show("Chỉnh sửa sinh viên thất bại: " + error);
                return;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

    }
}
