using DALLib;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DALLib;

namespace BLLLib
{
    public class DiemBLL
    {
        private DiemDAL diemDAL = new DiemDAL();
        public List<Diem> GetALLDiem()
        {
            return diemDAL.GetAllDiem();
        }
        public bool UpdateDiem(Diem diem, out string error)
        {
            error = "";
            try
            {
                if (diem == null || diem.MaSV == 0 || diem.MaSV == null || String.IsNullOrEmpty(diem.MaLHP))
                {
                    error = "Thông tin điểm không hợp lệ.";
                    return false;
                }
                
                return diemDAL.UpdateDiem(diem,out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool InsertDiem(Diem diem, out string error)
        {
            error = "";
            try
            {
                if (diem == null || diem.MaSV == 0 || diem.MaSV == null || String.IsNullOrEmpty(diem.MaLHP))
                {
                    error = "Thông tin điểm không hợp lệ.";
                    return false;
                }

                return diemDAL.InsertDiem(diem, out error);
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }
    }
}
