using BLLLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SinhVien
{
    public partial class FormThongTinCaNhan : Form
    {
        public FormThongTinCaNhan(int MaSV)
        {
            InitializeComponent();
            if (MaSV != null)
            {
                SinhVienBLL sinhVienBLL = new SinhVienBLL();

                // Tìm một giảng viên theo mã
                var thongtinGiangVien = sinhVienBLL.GetAllStudents().FirstOrDefault(x => x.MaSV == MaSV);

                if (thongtinGiangVien != null)
                {
                    txtMaSV.Text = thongtinGiangVien.MaSV.ToString();
                    txtHT.Text = thongtinGiangVien.HoTen;
                    txtEmail.Text = thongtinGiangVien.Email;
                    txtSDT.Text = thongtinGiangVien.SDT;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sinh viên.");
                    HienThiThongTin(); // có thể xóa nếu không cần reset
                }
            }
            else
            {
                // Nếu không có mã giáo viên thì hiển thị thông tin rỗng
                HienThiThongTin();
            }
        }
        public void HienThiThongTin()
        {
            txtMaSV.Text = "";
            txtHT.Text = "";
            txtEmail.Text = "";
            txtSDT.Text = "";
        }
    }
}
