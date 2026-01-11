using BLLLib;
using DALLib;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class FormLopHP : Form
    {
        LopHocPhanBLL lopHocPhanBLL = new LopHocPhanBLL();
        int _maGV; // Thêm trường để lưu mã giảng viên

        public FormLopHP(int MaGV)
        {
            InitializeComponent();
            _maGV = MaGV; // Gán mã giảng viên vào trường

            var danhSachNam = lopHocPhanBLL.GetAllLHP()
                .Select(lhp => new { NamHoc = lhp.NamHoc })
                .Distinct()
                .ToList();
            guna2ComboBox3.DataSource = danhSachNam;
            guna2ComboBox3.DisplayMember = "NamHoc";
            guna2ComboBox3.ValueMember = "NamHoc";

            var danhSachKy = lopHocPhanBLL.GetAllLHP()
                .Select(lhp => new { HocKy = lhp.HocKy })
                .Distinct()
                .ToList();
            guna2ComboBox2.DataSource = danhSachKy;
            guna2ComboBox2.DisplayMember = "HocKy";
            guna2ComboBox2.ValueMember = "HocKy";

            // Hiển thị tất cả lớp học phần của giảng viên
            dgvLHP.DataSource = GetLHPByMaGV(_maGV);
        }

        // Phương thức lọc lớp học phần theo MaGV
        private List<LopHocPhan> GetLHPByMaGV(int maGV)
        {
            var dsLHP = lopHocPhanBLL.GetAllLHP(); // chứa MaLHP, TenLopHocPhan
            return dsLHP.Where(lhp => lhp.MaGV == maGV).ToList();
        }

        private void guna2ComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedNamHoc = guna2ComboBox3.SelectedValue?.ToString() ?? guna2ComboBox3.SelectedItem?.ToString();
            string selectedHocKy = guna2ComboBox2.SelectedValue?.ToString() ?? guna2ComboBox2.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(selectedNamHoc) && !string.IsNullOrEmpty(selectedHocKy))
            {
                var lopHocPhan = GetLHPByMaGV(_maGV)
                    .Where(d => d.NamHoc == selectedNamHoc && d.HocKy == selectedHocKy)
                    .ToList();

                dgvLHP.DataSource = lopHocPhan;
                dgvLHP.Columns["MaLHP"].HeaderText = "Mã Lớp Học Phần";
                dgvLHP.Columns["TenLHP"].HeaderText = "Tên Lớp Học Phần";
                dgvLHP.Columns["MaGV"].HeaderText = "Mã Giảng Viên";
                dgvLHP.Columns["SoTC"].HeaderText = "Số Tín Chỉ";
                dgvLHP.Columns["NamHoc"].HeaderText = "Năm Học";
                dgvLHP.Columns["HocKy"].HeaderText = "Học Kỳ";
                dgvLHP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedHocKy = guna2ComboBox2.SelectedValue?.ToString() ?? guna2ComboBox2.SelectedItem?.ToString();
            string selectedNamHoc = guna2ComboBox3.SelectedValue?.ToString() ?? guna2ComboBox3.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(selectedHocKy) && !string.IsNullOrEmpty(selectedNamHoc))
            {
                var lopHocPhan = GetLHPByMaGV(_maGV)
                    .Where(d => d.NamHoc == selectedNamHoc && d.HocKy == selectedHocKy)
                    .ToList();

                dgvLHP.DataSource = lopHocPhan;
                dgvLHP.Columns["MaLHP"].HeaderText = "Mã Lớp Học Phần";
                dgvLHP.Columns["TenLHP"].HeaderText = "Tên Lớp Học Phần";
                dgvLHP.Columns["MaGV"].HeaderText = "Mã Giảng Viên";
                dgvLHP.Columns["SoTC"].HeaderText = "Số Tín Chỉ";
                dgvLHP.Columns["NamHoc"].HeaderText = "Năm Học";
                dgvLHP.Columns["HocKy"].HeaderText = "Học Kỳ";
                dgvLHP.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }
    }
}
