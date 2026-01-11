using iTextSharp.text.pdf;
using iTextSharp.text;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLLLib;

namespace SinhVien
{
    public partial class FormXemDiem : Form
    {
        LopHocPhanBLL lopHocPhanBLL = new LopHocPhanBLL();
        DiemBLL diemBLL = new DiemBLL();
        private int maSinhVien; // biến lưu mã sinh viên
        SinhVienBLL sinhVienBLL = new SinhVienBLL();

        public FormXemDiem(int MaSV)
        {
            InitializeComponent();
            maSinhVien = MaSV; // lưu mã SV lại để dùng sau

            // Load dữ liệu cho combobox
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

            // Lọc và hiển thị điểm ban đầu
            LocDiemTheoNamVaKy();
        }

        private void guna2ComboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocDiemTheoNamVaKy(); // mỗi lần chọn năm học -> lọc lại
        }

        private void guna2ComboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            LocDiemTheoNamVaKy(); // mỗi lần chọn học kỳ -> lọc lại
        }

        private void LocDiemTheoNamVaKy()
        {
            string namHocChon = guna2ComboBox3.SelectedValue?.ToString();
            string hocKyChon = guna2ComboBox2.SelectedValue?.ToString();

            if (string.IsNullOrEmpty(namHocChon) || string.IsNullOrEmpty(hocKyChon))
                return;

            var danhSachDiem = (from lhp in lopHocPhanBLL.GetAllLHP()
                                join diem in diemBLL.GetALLDiem()
                                on lhp.MaLHP equals diem.MaLHP
                                where diem.MaSV == maSinhVien &&
                                      lhp.NamHoc == namHocChon &&
                                      lhp.HocKy == hocKyChon
                                select new
                                {
                                    diem.MaSV,
                                    diem.MaLHP,
                                    TenLHP = lhp.TenLHP,
                                    lhp.HocKy,
                                    lhp.NamHoc,
                                    diem.DiemQT,
                                    diem.DiemCK,
                                    diem.DiemTBHe10,
                                    diem.DiemTBHe4,
                                    diem.DiemChu,
                                    diem.TrangThai
                                }).ToList();
            dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDiem.DataSource = danhSachDiem;
            dgvDiem.Columns["MaSV"].HeaderText = "Mã Sinh Viên";
            dgvDiem.Columns["MaLHP"].HeaderText = "Mã Lớp Học Phần";
            dgvDiem.Columns["TenLHP"].HeaderText = "Tên Lớp Học Phần";
            dgvDiem.Columns["HocKy"].HeaderText = "Học Kỳ";
            dgvDiem.Columns["NamHoc"].HeaderText = "Năm Học";
            dgvDiem.Columns["DiemQT"].HeaderText = "Điểm Quá Trình";
            dgvDiem.Columns["DiemCK"].HeaderText = "Điểm Cuối Kỳ";
            dgvDiem.Columns["DiemTBHe10"].HeaderText = "Điểm TB Hệ 10";
            dgvDiem.Columns["DiemTBHe4"].HeaderText = "Điểm TB Hệ 4";
            dgvDiem.Columns["DiemChu"].HeaderText = "Điểm Chữ";
            dgvDiem.Columns["TrangThai"].HeaderText = "Trạng Thái";
            // BỔ SUNG: Tính điểm và hiển thị vào các TextBox (không thay đổi logic gốc)
            try
            {
                string error;

                // Điểm TB tích lũy Hệ 10
                var diemTBTLHe10 = sinhVienBLL.GetDiemTBTichLuy_He10(maSinhVien, out error);
                txtTinhLuy10.Text = diemTBTLHe10.HasValue ? diemTBTLHe10.Value.ToString("0.00") : "0";

                // Điểm TB tích lũy Hệ 4
                var diemTBTLHe4 = sinhVienBLL.GetDiemTBTichLuy_He4(maSinhVien, out error);
                txtTichLuy4.Text = diemTBTLHe4.HasValue ? diemTBTLHe4.Value.ToString("0.00") : "0";

                // Điểm TB học kỳ Hệ 10
                var diemHKHe10 = sinhVienBLL.GetDiemTBHocKy_He10(maSinhVien, namHocChon, hocKyChon, out error);
                txtTB10.Text = diemHKHe10.HasValue ? diemHKHe10.Value.ToString("0.00") : "0";

                // Điểm TB học kỳ Hệ 4
                var diemHKHe4 = sinhVienBLL.GetDiemTBHocKy_He4(maSinhVien, namHocChon, hocKyChon, out error);
                txtTB4.Text = diemHKHe4.HasValue ? diemHKHe4.Value.ToString("0.00") : "0";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính điểm: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }
        private void ExportDataGridViewToPDF(DataGridView dgv, string filePath)
        {
            // Tạo tài liệu PDF
            if (dgv.Rows.Count == 0)
            {
                MessageBox.Show("Không có dữ liệu để xuất PDF!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Document doc = new Document(PageSize.A4.Rotate(), 10f, 10f, 10f, 10f);
            try
            {
                PdfWriter writer = PdfWriter.GetInstance(doc, new FileStream(filePath, FileMode.Create));
                doc.Open();

                // Font hỗ trợ tiếng Việt
                BaseFont vietnameseFont = BaseFont.CreateFont(@"c:\windows\fonts\arial.ttf", BaseFont.IDENTITY_H, BaseFont.EMBEDDED);
                iTextSharp.text.Font font = new iTextSharp.text.Font(vietnameseFont, 10, iTextSharp.text.Font.NORMAL);

                // Tạo bảng theo số cột
                PdfPTable pdfTable = new PdfPTable(dgv.ColumnCount);
                pdfTable.WidthPercentage = 100;

                // Thêm tiêu đề cột
                foreach (DataGridViewColumn column in dgv.Columns)
                {
                    PdfPCell cell = new PdfPCell(new Phrase(column.HeaderText, font));
                    cell.BackgroundColor = BaseColor.LIGHT_GRAY;
                    pdfTable.AddCell(cell);
                }

                // Thêm dòng dữ liệu
                foreach (DataGridViewRow row in dgv.Rows)
                {
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            string cellText = cell.Value?.ToString() ?? string.Empty;
                            pdfTable.AddCell(new Phrase(cellText, font));
                        }
                    }
                }

                // Thêm bảng vào tài liệu
                doc.Add(pdfTable);

                MessageBox.Show("Xuất PDF thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo PDF: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                if (doc.IsOpen())
                    doc.Close();
            }
        }
        private void btnInDiem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF files (*.pdf)|*.pdf";
            sfd.FileName = "DanhSach.pdf";
            sfd.InitialDirectory = @"D:\data\Nam2HocKy2\HeQuanTriCSDL\test";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportDataGridViewToPDF(dgvDiem, sfd.FileName); // dgvDiem là tên DataGridView của bạn
            }
        }
    }
}
