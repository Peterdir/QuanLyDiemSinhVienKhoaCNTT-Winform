using BLLLib;
using DALLib;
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

namespace ADMIN
{
    public partial class Formlophoc : Form
    {
        LopHocBLL lopHocBLL = new LopHocBLL();
        public Formlophoc()
        {
            InitializeComponent();
            
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            dgvLopHoc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            if (txtTimKiem.Text.Trim() == string.Empty || txtTimKiem.Text.Trim() == "")
            {

                dgvLopHoc.DataSource = lopHocBLL.GetAllLopHoc();
                dgvLopHoc.Columns["MaLH"].HeaderText = "Mã Lớp Học";
                dgvLopHoc.Columns["TenLH"].HeaderText = "Tên Lớp Học";
                return;
            }
            var result = lopHocBLL.GetAllLopHoc()
                        .Where(sv => sv.MaLH.Trim() == txtTimKiem.Text)
                        .ToList();
            if (!result.Any())
            {
                MessageBox.Show("Không tìm thấy lớp học có mã: " + txtTimKiem.Text.Trim());
                return;
            }

            dgvLopHoc.DataSource = result;
            dgvLopHoc.Columns["MaLH"].HeaderText = "Mã Lớp Học";
            dgvLopHoc.Columns["TenLH"].HeaderText = "Tên Lớp Học";
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            Formthemlophoc formthemlophoc = new Formthemlophoc();
            formthemlophoc.ShowDialog();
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
                ExportDataGridViewToPDF(dgvLopHoc, sfd.FileName); // dgvDiem là tên DataGridView của bạn
            }
        }
    }
}
