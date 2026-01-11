using BLLLib;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SinhVien
{
    public partial class FormLopHoc : Form
    {
        SinhVienBLL sinhVienBLL = new SinhVienBLL();
        public FormLopHoc(int MaSV)
        {
            InitializeComponent();
            //dataGridView1.DataSource = sinhVienBLL.GetAllStudents();
            //dataGridView1.Columns["HoTen"].HeaderText = "Họ và Tên";
            //dataGridView1.Columns["MaSV"].HeaderText = "Mã Số Sinh Viên";
            //dataGridView1.Columns["MaLH"].HeaderText = "Mã Lớp";
            //dataGridView1.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
            //dataGridView1.Columns["GioiTinh"].HeaderText = "Giới Tính";
            //dataGridView1.Columns["QueQuan"].HeaderText = "Quê Quán";
            //dataGridView1.Columns["SDT"].HeaderText = "Số Điện Thoại";
            //dataGridView1.Columns["Email"].HeaderText = "Email";
            //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            var sinhVien = sinhVienBLL.GetAllStudents().FirstOrDefault(sv => sv.MaSV == MaSV);

            // Lấy mã lớp của sinh viên
            if (sinhVien != null)
            {
                string maLop = sinhVien.MaLH;

                // Lọc danh sách sinh viên cùng lớp
                var danhSachCungLop = sinhVienBLL.GetAllStudents()
                                                 .Where(sv => sv.MaLH == maLop)
                                                 .ToList();

                dataGridView1.DataSource = danhSachCungLop;

                // Đặt tên cột
                dataGridView1.Columns["HoTen"].HeaderText = "Họ và Tên";
                dataGridView1.Columns["MaSV"].HeaderText = "Mã Số Sinh Viên";
                dataGridView1.Columns["MaLH"].HeaderText = "Mã Lớp";
                dataGridView1.Columns["NgaySinh"].HeaderText = "Ngày Sinh";
                dataGridView1.Columns["GioiTinh"].HeaderText = "Giới Tính";
                dataGridView1.Columns["QueQuan"].HeaderText = "Quê Quán";
                dataGridView1.Columns["SDT"].HeaderText = "Số Điện Thoại";
                dataGridView1.Columns["Email"].HeaderText = "Email";

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
            else
            {
                MessageBox.Show("Không tìm thấy sinh viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
