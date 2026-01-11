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


namespace ADMIN
{
    public partial class FormThemSVVaoLopHoc : Form
    {
        SinhVienBLL sinhVienBLL = new SinhVienBLL();
        SinhVienClass sinhVien = new SinhVienClass();
        public FormThemSVVaoLopHoc()
        {
            InitializeComponent();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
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
            if (sinhVienBLL.InsertSinhVien(sinhVien, out error))
            {
                MessageBox.Show("Thêm sinh viên thành công!");
            }
            else
            {
              
                MessageBox.Show("Thêm sinh viên thất bại: " + error);
                return;
            }
            
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
