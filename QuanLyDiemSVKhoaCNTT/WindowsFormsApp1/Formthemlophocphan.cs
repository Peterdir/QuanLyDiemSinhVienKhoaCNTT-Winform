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
    public partial class Formthemlophocphan : Form
    {
        LopHocPhanBLL lopHocPhanBLL = new LopHocPhanBLL();
        LopHocPhan lopHocPhan = new LopHocPhan();
        public Formthemlophocphan()
        {
            InitializeComponent();
        }

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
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
            if (lopHocPhanBLL.InsertLopHocPhan(lopHocPhan, out error))
            {
                MessageBox.Show("Thêm lớp học phần thành công!");
            }
            else
            {

                MessageBox.Show("Thêm lớp học phần thất bại: " + error);
                return;
            }
        }
    }
}
