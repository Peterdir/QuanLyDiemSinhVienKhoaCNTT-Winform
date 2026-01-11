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
    public partial class Formthemlophoc : Form
    {
        LopHocBLL lopHocBLL = new LopHocBLL();
        LopHoc lopHoc = new LopHoc();
        public Formthemlophoc()
        {
            InitializeComponent();
        }

        

        private void btnDong_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            lopHoc.TenLH= txtTenLH.Text.Trim();
            lopHoc.MaLH = txtMaLH.Text.Trim();
            string error = string.Empty;
            if (lopHocBLL.InsertLopHoc(lopHoc, out error))
            {
                MessageBox.Show("Thêm lớp học thành công!");
            }
            else
            {

                MessageBox.Show("Thêm lớp học thất bại: " + error);
                return;
            }
        }
    }
}
