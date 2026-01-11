using BLLLib;
using System;
using System.Collections;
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
   
    public partial class FormGiangVien : Form
    {
        int MaGV;
        GiangVienBLL gvBLL = new GiangVienBLL();
        public FormGiangVien(int? maGV)
        {
            InitializeComponent();
            txtMaGV.Text = maGV.ToString();
            if (maGV != null)
            {
                GiangVienBLL gvBLL = new GiangVienBLL();
                MaGV = maGV.Value; // Ép kiểu an toàn
                // Ép kiểu an toàn
                int maGVValue = maGV.Value;

                // Tìm giảng viên theo mã
                var thongtinGiangVien = gvBLL.GetALLGiangVien()
                                             .FirstOrDefault(gv => gv.MaGV == maGVValue);

                if (thongtinGiangVien != null)
                {
                    txtHoTen.Text = thongtinGiangVien.HoTen;
                    txtMaGV.Text = thongtinGiangVien.MaGV.ToString();
                    // Thêm các thông tin khác nếu cần
                }
                else
                {
                    MessageBox.Show("Không tìm thấy giảng viên.");
                }
            }

        }


        private void btnTTCN_Click(object sender, EventArgs e)
        {
            FormTTGV formTTGV = new FormTTGV(MaGV); 
            LoadFormCon(formTTGV); // Gọi form con hiển thị
        }

        
        private void LoadFormCon(Form FormIn)
        {
            panel10.Controls.Clear(); // Xóa form cũ nếu có
            FormIn.TopLevel = false;
            FormIn.FormBorderStyle = FormBorderStyle.None;
            FormIn.Dock = DockStyle.Fill;
            panel10.Controls.Add(FormIn);
            FormIn.Show();
        }
       

        private void BtnDSSV_Click_1(object sender, EventArgs e)
        {
            FormIndanhsachSV formIndanhsachSV = new FormIndanhsachSV(MaGV);
            LoadFormCon(formIndanhsachSV); // Gọi form con hiển thị
        }

        private void BtnLHP_Click(object sender, EventArgs e)
        {
            FormLopHP formLopHP = new FormLopHP(MaGV);
            LoadFormCon(formLopHP); // Gọi form con hiển thị
        }

        private void BtnND_Click(object sender, EventArgs e)
        {
            FormNhapDiem formNhapDiem = new FormNhapDiem(MaGV);
            LoadFormCon(formNhapDiem); // Gọi form con hiển thị
        }

        private void BtnTSV_Click(object sender, EventArgs e)
        {
            FormThemSVVaoLopHocPhan formThemSV = new FormThemSVVaoLopHocPhan(MaGV);
            LoadFormCon(formThemSV); // Gọi form con hiển thị
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
        }
    }
}
