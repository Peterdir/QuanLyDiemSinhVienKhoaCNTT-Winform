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
    public partial class FormThemSVVaoLopHocPhan : Form
    {
        LopHocPhanBLL lopHocPhanBLL = new LopHocPhanBLL();
        DiemBLL diemBLL = new DiemBLL();
        private Diem diem = new Diem();
        public FormThemSVVaoLopHocPhan(int MaGV)
        {
            InitializeComponent();
            // Lọc lớp học phần theo MaGV
            var danhSachLHPTheoGV = lopHocPhanBLL.GetAllLHP()
                .Where(lhp => lhp.MaGV == MaGV)
                .ToList();

            guna2ComboBox1.DataSource = danhSachLHPTheoGV;
            guna2ComboBox1.DisplayMember = "MaLHP";  // thuộc tính muốn hiển thị
            guna2ComboBox1.ValueMember = "MaLHP";
        }
        private void ThemSinhVien(object sender, EventArgs e)
        {
            int maSV;
            if (int.TryParse(txtNhapMSSV.Text.Trim(), out maSV))
            {
                diem.MaSV = maSV;
            }
            else
            {
                MessageBox.Show("MSSV không hợp lệ. Vui lòng nhập số nguyên!");
                return;
            }
            string errorMessage;
            bool result = diemBLL.InsertDiem(diem, out errorMessage);
            if (result)
            {
                MessageBox.Show("Thêm điểm thành công!");
            }
            else
            {
                MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedMaLop = guna2ComboBox1.SelectedValue?.ToString() ?? guna2ComboBox1.SelectedItem?.ToString();
            if (selectedMaLop != null)
            {
                diem.MaLHP = selectedMaLop;
            }
        }

        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {

            ThemSinhVien(sender, e);
        }
    }
}
