using DALLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLLib
{
    public class GiangVienBLL
    {
        private GiangVienDAL giangVienDAL = new GiangVienDAL();
        public List<GiangVien> GetALLGiangVien()
        {
            return giangVienDAL.GetAllGiangVien();
        }
        public bool InsertGiangVien(GiangVien giangVien, out string error)
        {
            error = "";
            try
            {
                if (giangVien == null || giangVien.MaGV == 0 || giangVien.MaGV == null)
                {
                    error = "Thông tin giảng viên không hợp lệ.";
                    return false;
                }

                return giangVienDAL.InsertGiangVien(giangVien, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool UpdateGiangVien(GiangVien giangVien, out string error)
        {
            error = "";
            try
            {
                if (giangVien == null || giangVien.MaGV == 0 || giangVien.MaGV == null)
                {
                    error = "Thông tin sinh viên không hợp lệ.";
                    return false;
                }

                return giangVienDAL.UpdateGiangVien(giangVien, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool DeleteGiangVien(int maGV, out string error)
        {
            error = "";
            try
            {
                if (maGV == 0)
                {
                    error = "Mã sinh viên không hợp lệ.";
                    return false;
                }
                return giangVienDAL.DeleteGiangVien(maGV, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}

