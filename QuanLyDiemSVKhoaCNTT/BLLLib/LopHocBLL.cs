using DALLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLLLib
{
    public class LopHocBLL
    {
        LopHocDAL lopHocDAL = new LopHocDAL();
        public List<LopHoc> GetAllLopHoc()
        {
            return lopHocDAL.GetAllLopHoc();
        }
        public bool InsertLopHoc(LopHoc lopHoc, out string error)
        {
            error = "";
            try
            {
                if (lopHoc == null || String.IsNullOrEmpty(lopHoc.MaLH) || String.IsNullOrEmpty(lopHoc.TenLH))
                {
                    error = "Thông tin lớp học không hợp lệ.";
                    return false;
                }

                return lopHocDAL.InsertLopHoc(lopHoc, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
