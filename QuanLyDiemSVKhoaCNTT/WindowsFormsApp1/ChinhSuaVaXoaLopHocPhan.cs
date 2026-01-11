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
    public partial class ChinhSuaVaXoaLopHocPhan: Form
    {
        LopHocPhanBLL lopHocPhanBLL = new LopHocPhanBLL();
        LopHocPhan lopHocPhan = new LopHocPhan();
        public ChinhSuaVaXoaLopHocPhan()
        {
            InitializeComponent();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string error = string.Empty;
            if (lopHocPhanBLL.DeleteLopHocPhan(txtMaLHP.Text.Trim(), out error))
            {
                MessageBox.Show("Xóa lớp học phần thành công!");
            }
            else
            {

                MessageBox.Show("Xóa lớp học phần thất bại: " + error);
                return;
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            lopHocPhan.MaLHP = txtMaLHP.Text.Trim();
            lopHocPhan.TenLHP = txtTenLHP.Text.Trim();
            string input = txtMaGV.Text.Trim();
            int maGV;

            if (int.TryParse(input, out maGV))
            {
                // Chuyển thành công, biến maSV đã là kiểu int
                lopHocPhan.MaGV = maGV;
            }
            else
            {
                // Chuyển thất bại
                MessageBox.Show("Mã giảng viên không hợp lệ!");
                return;
            }
            int soTC;
            string SoTCInput = txtSoTC.Text.Trim();
            if (int.TryParse(SoTCInput, out soTC))
            {
                // Chuyển thành công, biến soTC đã là kiểu int
                lopHocPhan.SoTC = soTC;
            }
            else
            {
                // Chuyển thất bại
                MessageBox.Show("Hãy nhập số cho số tín chỉ");
                return;
            }
            lopHocPhan.NamHoc = txtNamHoc.Text.Trim();
            lopHocPhan.HocKy = txtHocKy.Text.Trim();
            string error = string.Empty;
            if (lopHocPhanBLL.UpdateLopHocPhan(lopHocPhan, out error))
            {
                MessageBox.Show("Chỉnh sửa lớp học phần thành công!");
            }
            else
            {

                MessageBox.Show("Chỉnh sửa lớp học phần thất bại: " + error);
                return;
            }
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
