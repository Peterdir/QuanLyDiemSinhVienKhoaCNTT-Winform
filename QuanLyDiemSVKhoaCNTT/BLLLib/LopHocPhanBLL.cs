using DALLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLLib
{
    public class LopHocPhanBLL
    {
        private LopHocPhanDAL lopHocPhanDAL = new LopHocPhanDAL();
        public List<LopHocPhan> GetAllLHP()
        {
            return lopHocPhanDAL.GetAllLHP();
        }
        public bool InsertLopHocPhan(LopHocPhan lopHocPhan, out string error)
        {
            error = "";
            try
            {
                if (lopHocPhan == null || String.IsNullOrEmpty(lopHocPhan.MaLHP) || String.IsNullOrEmpty(lopHocPhan.TenLHP))
                {
                    error = "Thông tin lớp học phần không hợp lệ.";
                    return false;
                }

                return lopHocPhanDAL.InsertLHP(lopHocPhan, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool UpdateLopHocPhan(LopHocPhan lopHocPhan, out string error)
        {
            error = "";
            try
            {
                if (lopHocPhan == null || String.IsNullOrEmpty(lopHocPhan.MaLHP) || String.IsNullOrEmpty(lopHocPhan.TenLHP))
                {
                    error = "Thông tin lớp học phần không hợp lệ.";
                    return false;
                }
                return lopHocPhanDAL.UpdateLHP(lopHocPhan, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool DeleteLopHocPhan(string maLHP, out string error)
        {
            error = "";
            try
            {
                if (string.IsNullOrEmpty(maLHP))
                {
                    error = "Mã lớp học phần không hợp lệ.";
                    return false;
                }
                return lopHocPhanDAL.DeleteLopHocPhan(maLHP, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}

