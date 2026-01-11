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
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using System.Drawing;

namespace WindowsFormsApp1
{
    public partial class FormIndanhsachSV : Form
    {
        SinhVienBLL sinhVienBLL = new SinhVienBLL();
        LopHocPhanBLL lopHocPhanBLL = new LopHocPhanBLL();
        DiemBLL diemBLL = new DiemBLL();
        public FormIndanhsachSV(int MaGV)
        {
            InitializeComponent();

            // Hiển thị toàn bộ danh sách sinh viên (tuỳ vào yêu cầu có thể lọc sau)
            dataGridView1.DataSource = sinhVienBLL.GetAllStudents();

            // Lọc lớp học phần theo MaGV
            var danhSachLHPTheoGV = lopHocPhanBLL.GetAllLHP()
                .Where(lhp => lhp.MaGV == MaGV)
                .ToList();

            guna2ComboBox1.DataSource = danhSachLHPTheoGV;
            guna2ComboBox1.DisplayMember = "MaLHP";  // thuộc tính muốn hiển thị
            guna2ComboBox1.ValueMember = "MaLHP";
        }


        private void guna2ComboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            string selectedMaLop = guna2ComboBox1.SelectedValue?.ToString() ?? guna2ComboBox1.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(selectedMaLop))
            {
                var dsDiem = diemBLL.GetALLDiem(); // chứa MaSV, MaLHP
                var dsSV = sinhVienBLL.GetAllStudents();   // chứa MaSV, HoTen
                var dsLHP = lopHocPhanBLL.GetAllLHP(); // chứa MaLHP, TenLopHocPhan

                // Lọc danh sách sinh viên theo lớp
                var svTheoLop = dsDiem.Where(d => d.MaLHP == selectedMaLop).Join(dsSV, d => d.MaSV, sv => sv.MaSV, (d, sv) => new { d, sv })
                    .Join(dsLHP, temp => temp.d.MaLHP, lhp => lhp.MaLHP, (temp, lhp) => new
     {
         TenLopHocPhan = lhp.TenLHP,
         MaLopHocPhan = lhp.MaLHP,
         MaSV = temp.d.MaSV,
         HoTen = temp.sv.HoTen
     })
     .ToList();

                dataGridView1.DataSource = svTheoLop;
                dataGridView1.Columns["TenLopHocPhan"].HeaderText = "Tên Lớp Học Phần";
                dataGridView1.Columns["MaLopHocPhan"].HeaderText = "Mã Lớp Học Phần";
                dataGridView1.Columns["MaSV"].HeaderText = "Mã Số Sinh Viên";
                dataGridView1.Columns["HoTen"].HeaderText = "Họ và Tên";
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["MaLopHocPhan"].DisplayIndex = 0;
                dataGridView1.Columns["TenLopHocPhan"].DisplayIndex = 1;
                dataGridView1.Columns["MaSV"].DisplayIndex = 2;
                dataGridView1.Columns["HoTen"].DisplayIndex = 3;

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
        private void guna2GradientButton1_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF files (*.pdf)|*.pdf";
            sfd.FileName = "DanhSach.pdf";
            sfd.InitialDirectory = @"D:\data\Nam2HocKy2\HeQuanTriCSDL\test";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportDataGridViewToPDF(dataGridView1, sfd.FileName); // dgvDiem là tên DataGridView của bạn
            }
        }

        private void btnInTatCa_Click(object sender, EventArgs e)
        {
            string selectedMaLop = guna2ComboBox1.SelectedValue?.ToString() ?? guna2ComboBox1.SelectedItem?.ToString();

            if (!string.IsNullOrEmpty(selectedMaLop))
            {

                var dsDiem = diemBLL.GetALLDiem(); // chứa MaSV, MaLHP
                var dsSV = sinhVienBLL.GetAllStudents();   // chứa MaSV, HoTen
                var dsLHP = lopHocPhanBLL.GetAllLHP(); // chứa MaLHP, TenLopHocPhan

                // Lọc danh sách sinh viên theo lớp
                var svTheoLop = dsDiem.Join(dsSV, d => d.MaSV, sv => sv.MaSV, (d, sv) => new { d, sv })
                    .Join(dsLHP, temp => temp.d.MaLHP, lhp => lhp.MaLHP, (temp, lhp) => new
                    {
                        TenLopHocPhan = lhp.TenLHP,
                        MaLopHocPhan = lhp.MaLHP,
                        MaSV = temp.d.MaSV,
                        HoTen = temp.sv.HoTen
                    })
     .ToList();

                dataGridView1.DataSource = svTheoLop;
                dataGridView1.Columns["TenLopHocPhan"].HeaderText = "Tên Lớp Học Phần";
                dataGridView1.Columns["MaLopHocPhan"].HeaderText = "Mã Lớp Học Phần";
                dataGridView1.Columns["MaSV"].HeaderText = "Mã Số Sinh Viên";
                dataGridView1.Columns["HoTen"].HeaderText = "Họ và Tên";
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.Columns["MaLopHocPhan"].DisplayIndex = 0;
                dataGridView1.Columns["TenLopHocPhan"].DisplayIndex = 1;
                dataGridView1.Columns["MaSV"].DisplayIndex = 2;
                dataGridView1.Columns["HoTen"].DisplayIndex = 3;
            }
        }
    }
}
