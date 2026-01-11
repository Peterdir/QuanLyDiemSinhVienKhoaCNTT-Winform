using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALLib;

namespace BLLLib
{
    public class SinhVienBLL
    {
        private SinhVienDAL studentDAL = new SinhVienDAL();
        public List<SinhVienClass> GetAllStudents()
        {
            return studentDAL.GetAllStudents();
        }
        public bool InsertSinhVien(SinhVienClass sinhVien, out string error)
        {
            error = "";
            try
            {
                if (sinhVien == null || sinhVien.MaSV == 0 || sinhVien.MaSV == null || String.IsNullOrEmpty(sinhVien.MaLH))
                {
                    error = "Thông tin sinh viên không hợp lệ.";
                    return false;
                }

                return studentDAL.InsertSinhVien(sinhVien, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool UpdateSinhVien(SinhVienClass sinhVien, out string error)
        {
            error = "";
            try
            {
                if (sinhVien == null || sinhVien.MaSV == 0 || sinhVien.MaSV == null || String.IsNullOrEmpty(sinhVien.MaLH))
                {
                    error = "Thông tin sinh viên không hợp lệ.";
                    return false;
                }

                return studentDAL.UpdateSinhVien(sinhVien, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool DeleteSinhVien(int maSV, out string error)
        {
            error = "";
            try
            {
                if (maSV == 0)
                {
                    error = "Mã sinh viên không hợp lệ.";
                    return false;
                }
                return studentDAL.DeleteSinhVien(maSV, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public decimal? GetDiemTBTichLuy_He10(int maSV, out string error)
        {
            return studentDAL.TinhDiemTBTichLuy_He10(maSV, out error);
        }

        public decimal? GetDiemTBTichLuy_He4(int maSV, out string error)
        {
            return studentDAL.TinhDiemTBTichLuy_He4(maSV, out error);
        }

        public decimal? GetDiemTBHocKy_He10(int maSV, string namHoc, string hocKy, out string error)
        {
            return studentDAL.TinhDiemTBHocKy_He10(maSV, namHoc, hocKy, out error);
        }

        public decimal? GetDiemTBHocKy_He4(int maSV, string namHoc, string hocKy, out string error)
        {
            return studentDAL.TinhDiemTBHocKy_He4(maSV, namHoc, hocKy, out error);
        }
    }
}
