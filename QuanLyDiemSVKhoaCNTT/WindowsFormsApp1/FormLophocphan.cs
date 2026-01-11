using BLLLib;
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
using WindowsFormsApp1;

namespace ADMIN
{
    public partial class FormLophocphan : Form
    {
        LopHocPhanBLL lopHocPhanBLL = new LopHocPhanBLL();
        public FormLophocphan()
        {
            InitializeComponent();
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvLopHocPhan.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (txtMaLHP.Text.Trim() == string.Empty)
            {
                dgvLopHocPhan.DataSource = lopHocPhanBLL.GetAllLHP();
                dgvLopHocPhan.Columns["MaLHP"].HeaderText = "Mã Lớp Học Phần";
                dgvLopHocPhan.Columns["TenLHP"].HeaderText = "Tên Lớp Học Phần";
                dgvLopHocPhan.Columns["MaGV"].HeaderText = "Mã Giảng Viên";
                dgvLopHocPhan.Columns["SoTC"].HeaderText = "Số Tín Chỉ";
                dgvLopHocPhan.Columns["NamHoc"].HeaderText = "NamHoc";
                dgvLopHocPhan.Columns["Hocky"].HeaderText = "Học Kỳ";
                return;
            }
            var result = lopHocPhanBLL.GetAllLHP()
                        .Where(sv => sv.MaLHP.Trim() == txtMaLHP.Text.Trim())
                        .ToList();
            if (!result.Any())
            {
                MessageBox.Show("Không tìm thấy lớp học phần: " + txtMaLHP.Text.Trim());
                return;
            }

            dgvLopHocPhan.DataSource = result;
            dgvLopHocPhan.Columns["MaLHP"].HeaderText = "Mã Lớp Học Phần";
            dgvLopHocPhan.Columns["TenLHP"].HeaderText = "Tên Lớp Học Phần";
            dgvLopHocPhan.Columns["MaGV"].HeaderText = "Mã Giảng Viên";
            dgvLopHocPhan.Columns["SoTC"].HeaderText = "Số Tín Chỉ";
            dgvLopHocPhan.Columns["NamHoc"].HeaderText = "Năm Học";
            dgvLopHocPhan.Columns["Hocky"].HeaderText = "Học Kỳ";
        }

        private void btnChinhSua_Click(object sender, EventArgs e)
        {
            ChinhSuaVaXoaLopHocPhan formChinhSuaVaXoaLopHocPhan = new ChinhSuaVaXoaLopHocPhan();
            formChinhSuaVaXoaLopHocPhan.ShowDialog();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Formthemlophocphan formthemlophocphan = new Formthemlophocphan();
            formthemlophocphan.ShowDialog();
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
        private void btnIn_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "PDF files (*.pdf)|*.pdf";
            sfd.FileName = "DanhSach.pdf";
            sfd.InitialDirectory = @"D:\data\Nam2HocKy2\HeQuanTriCSDL\test";

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                ExportDataGridViewToPDF(dgvLopHocPhan, sfd.FileName); // dgvDiem là tên DataGridView của bạn
            }
        }
    }
}
