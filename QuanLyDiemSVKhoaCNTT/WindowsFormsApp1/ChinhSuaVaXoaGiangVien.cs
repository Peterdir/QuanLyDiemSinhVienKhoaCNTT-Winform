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
    public partial class ChinhSuaVaXoaGiangVien: Form
    {
        GiangVienBLL giangVienBLL = new GiangVienBLL();
        GiangVien giangVien = new GiangVien();
        public ChinhSuaVaXoaGiangVien()
        {
            InitializeComponent();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string input = txtMaGV.Text.Trim();
            int maGV;

            if (int.TryParse(input, out maGV))
            {
                // Chuyển thành công, biến maSV đã là kiểu int
                giangVien.MaGV = maGV;
            }
            else
            {
                // Chuyển thất bại
                MessageBox.Show("Mã giảng viên không hợp lệ!");
                return;
            }
            giangVien.HoTen = txtHoTen.Text.Trim();
            giangVien.Email = txtEmail.Text.Trim();
            giangVien.SDT = txtSDT.Text.Trim();


            string error = string.Empty;
            if (giangVienBLL.UpdateGiangVien(giangVien, out error))
            {
                MessageBox.Show("Chỉnh sửa giảng viên thành công!");
            }
            else
            {

                MessageBox.Show("Chỉnh sửa giảng viên thất bại: " + error);
                return;
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string input = txtMaGV.Text.Trim();
            int maGV;

            if (int.TryParse(input, out maGV))
            {
                // Chuyển thành công, biến maSV đã là kiểu int
                giangVien.MaGV = maGV;
            }
            else
            {
                // Chuyển thất bại
                MessageBox.Show("Mã giảng viên không hợp lệ!");
                return;
            }
            string error = string.Empty;
            if (giangVienBLL.DeleteGiangVien(maGV,out error))
            {
                MessageBox.Show("Xóa giảng viên thành công!");
            }
            else
            {

                MessageBox.Show("Xóa giảng viên thất bại: " + error);
                return;
            }
        }
    }
}
