using BLLLib;
using DALLib;
using Guna.UI2.WinForms;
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
    public partial class FormNhapDiem : Form
    {
        LopHocPhanBLL lopHocPhanBLL = new LopHocPhanBLL();
        DiemBLL diemBLL = new DiemBLL();
        private Diem diemSua = new Diem();
        public FormNhapDiem(int MaGV)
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
        private void NhapDiem()
        {
            int maSV;
            if (int.TryParse(txtMSSV.Text.Trim(), out maSV))
            {
                diemSua.MaSV = maSV;
            }
            else
            {
                MessageBox.Show("MSSV không hợp lệ. Vui lòng nhập số nguyên!");
                return;
            }
            decimal diemQT, diemCK;

            if (!decimal.TryParse(txtQuaTrinh.Text.Trim(), out diemQT))
            {
                MessageBox.Show("Điểm quá trình không hợp lệ. Vui lòng nhập số thập phân.");
                return;
            }

            if (!decimal.TryParse(txtCuoiKy.Text.Trim(), out diemCK))
            {
                MessageBox.Show("Điểm cuối kỳ không hợp lệ. Vui lòng nhập số thập phân.");
                return;
            }

            diemSua.DiemQT = diemQT;
            diemSua.DiemCK = diemCK;
            string errorMessage;
            bool result = diemBLL.UpdateDiem(diemSua, out errorMessage);
            if (result)
            {
                MessageBox.Show("Cập nhật điểm thành công!");
            }
            else
            {
                MessageBox.Show(errorMessage, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void guna2ComboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string selectedMaLHP = guna2ComboBox1.SelectedValue?.ToString() ?? guna2ComboBox1.SelectedItem?.ToString();
            if (!string.IsNullOrEmpty(selectedMaLHP))
            {
                diemSua.MaLHP = selectedMaLHP;
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            NhapDiem();
        }
    }
}

