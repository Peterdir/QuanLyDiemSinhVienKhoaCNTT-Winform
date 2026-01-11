using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALLib
{
    public class LopHocPhanDAL
    {
        public List<LopHocPhan> GetAllLHP()
        {
            List<LopHocPhan> students = new List<LopHocPhan>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT * FROM vw_LopHocPhan";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new LopHocPhan
                    {
                        MaLHP = reader.GetString(0),
                        TenLHP = reader.GetString(1),
                        MaGV = reader.GetInt32(2),
                        SoTC = reader.GetInt32(3),
                        NamHoc = reader.GetString(4),
                        HocKy = reader.GetString(5)
                    });
                }
            }

            return students;
        }
        public bool InsertLHP(LopHocPhan lhp, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "proc_ThemLopHocPhan @MaLHP, @TenLHP, @MaGV, @SoTC, @NamHoc, @HocKy";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLHP", lhp.MaLHP);
                    cmd.Parameters.AddWithValue("@TenLHP", lhp.TenLHP);
                    cmd.Parameters.AddWithValue("@MaGV", lhp.MaGV);
                    cmd.Parameters.AddWithValue("@SoTC", lhp.SoTC);
                    cmd.Parameters.AddWithValue("@NamHoc", lhp.NamHoc);
                    cmd.Parameters.AddWithValue("@HocKy", lhp.HocKy);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool UpdateLHP(LopHocPhan lhp, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "proc_SuaLopHocPhan @MaLHP, @TenLHP, @MaGV, @SoTC, @NamHoc, @HocKy";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLHP", lhp.MaLHP);
                    cmd.Parameters.AddWithValue("@TenLHP", lhp.TenLHP);
                    cmd.Parameters.AddWithValue("@MaGV", lhp.MaGV);
                    cmd.Parameters.AddWithValue("@SoTC", lhp.SoTC);
                    cmd.Parameters.AddWithValue("@NamHoc", lhp.NamHoc);
                    cmd.Parameters.AddWithValue("@HocKy", lhp.HocKy);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool DeleteLopHocPhan(string maLHP, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_XoaLopHocPhan @MaLHP";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLHP", maLHP);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        
    }
}
