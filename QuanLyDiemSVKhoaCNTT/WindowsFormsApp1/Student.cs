using BLLLib;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WindowsFormsApp1;

namespace SinhVien
{
    
    public partial class frmStudent : Form
    {
        int MaSV;
        SinhVienBLL sinhVienBLL = new SinhVienBLL();
        public frmStudent(int? maSV)
        {
            InitializeComponent();
            txtMaSV.Text = maSV.ToString();
            if (maSV != null)
            {
                MaSV = maSV.Value; // Ép kiểu an toàn
                // Ép kiểu an toàn
                int maSVValue = maSV.Value;

                // Tìm giảng viên theo mã
                var thongtinSinhVien = sinhVienBLL.GetAllStudents()
                                             .FirstOrDefault(sv => sv.MaSV == maSVValue);

                if (thongtinSinhVien != null)
                {
                    txtHoTen.Text = thongtinSinhVien.HoTen;
                    txtMaSV.Text = thongtinSinhVien.MaSV.ToString();
                    // Thêm các thông tin khác nếu cần
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sinh viên.");
                }
            }
        }
        private void LoadFormCon(Form FormIn)
        {
            panelHienThongTin.Controls.Clear(); // Xóa form cũ nếu có
            FormIn.TopLevel = false;
            FormIn.FormBorderStyle = FormBorderStyle.None;
            FormIn.Dock = DockStyle.Fill;
            panelHienThongTin.Controls.Add(FormIn);
            FormIn.Show();
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormThongTinCaNhan formTTGV = new FormThongTinCaNhan(MaSV);
            LoadFormCon(formTTGV); // Gọi form con hiển thị
        }

        private void btnLopHoc_Click(object sender, EventArgs e)
        {
            FormLopHoc formLopHoc = new FormLopHoc(MaSV);
            LoadFormCon(formLopHoc); // Gọi form con hiển thị
        }

        private void btnXemDiem_Click(object sender, EventArgs e)
        {
            FormXemDiem formXemDiem = new FormXemDiem(MaSV);
            LoadFormCon(formXemDiem); // Gọi form con hiển thị
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
        }
    }
}
