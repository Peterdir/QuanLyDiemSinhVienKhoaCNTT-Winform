using ADMIN;
using SinhVien;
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
    public partial class FormAdmin : Form
    {
        public FormAdmin()
        {
            InitializeComponent();
            guna2PictureBox1.Visible = true;
        }

        private void LoadFormCon(Form FormIn)
        {
            panelThongTinAD.Controls.Clear(); // Xóa form cũ nếu có
            FormIn.TopLevel = false;
            FormIn.FormBorderStyle = FormBorderStyle.None;
            FormIn.Dock = DockStyle.Fill;
            panelThongTinAD.Controls.Add(FormIn);
            FormIn.Show();
        }

        private void btnSinhVien_Click(object sender, EventArgs e)
        {
            guna2PictureBox1.Visible = false;
            FormSVadmin formSV = new FormSVadmin();
            LoadFormCon(formSV); // Gọi form con hiển thị
        }

        private void btnGiangVien_Click(object sender, EventArgs e)
        {
            guna2PictureBox1.Visible = false;
            FormGVadmin formGV = new FormGVadmin();
            LoadFormCon(formGV); // Gọi form con hiển thị
        }

        private void btnLopHoc_Click(object sender, EventArgs e)
        {
            guna2PictureBox1.Visible = false;
            Formlophoc formlophoc = new Formlophoc();
            LoadFormCon(formlophoc); // Gọi form con hiển thị
        }

        private void btnLopHocPhan_Click(object sender, EventArgs e)
        {
            guna2PictureBox1.Visible = false;
            FormLophocphan formLophocphan = new FormLophocphan();
            LoadFormCon(formLophocphan); // Gọi form con hiển thị
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
            FormLogin formLogin = new FormLogin();
            formLogin.Show();
        }
    }
}
