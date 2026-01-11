using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALLib
{
    public class GiangVienDAL
    {
        public List<GiangVien> GetAllGiangVien()
        {
            List<GiangVien> giangVien = new List<GiangVien>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM vw_GiangVien";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    giangVien.Add(new GiangVien
                    {
                        MaGV = reader.GetInt32(0),
                        HoTen = reader.GetString(1),
                        Email = reader.GetString(2),
                        SDT = reader.GetString(3)
                    });

                }
            }

            return giangVien;
        }
        public bool InsertGiangVien(GiangVien giangVien, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_ThemGiangVien @MaSV, @HoTen,@Email,@SDT";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSV", giangVien.MaGV);
                    cmd.Parameters.AddWithValue("@HoTen", giangVien.HoTen);
                    cmd.Parameters.AddWithValue("@Email", giangVien.Email);
                    cmd.Parameters.AddWithValue("@SDT", giangVien.SDT);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool UpdateGiangVien(GiangVien giangVien, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_SuaGiangVien @MaSV, @HoTen,@Email,@SDT";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSV", giangVien.MaGV);
                    cmd.Parameters.AddWithValue("@HoTen", giangVien.HoTen);
                    cmd.Parameters.AddWithValue("@Email", giangVien.Email);
                    cmd.Parameters.AddWithValue("@SDT", giangVien.SDT);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool DeleteGiangVien(int maGV, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_XoaGiangVien @MaGV";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaGV", maGV);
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
