using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALLib
{
    public class DiemDAL
    {
        public DiemDAL()
        {
        }
        public List<Diem> GetAllDiem()
        {
            List<Diem> diem = new List<Diem>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT * FROM vw_Diem";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    diem.Add(new Diem
                    {
                        MaSV = reader.GetInt32(0),
                        MaLHP = reader.GetString(1),
                        DiemQT = reader.GetDecimal(2),
                        DiemCK = reader.GetDecimal(3),
                        DiemTBHe10 = reader.GetDecimal(4),
                        DiemTBHe4 = reader.GetDecimal(5),
                        DiemChu = reader.GetString(6),
                        TrangThai = reader.GetString(7)
                    });
                    
                }
            }

            return diem;
        }
        public bool InsertDiem(Diem diem, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_ThemDiem @MaSV, @MaLHP, @DiemQT, @DiemCK";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSV", diem.MaSV);
                    cmd.Parameters.AddWithValue("@MaLHP", diem.MaLHP);
                    cmd.Parameters.AddWithValue("@DiemQT", diem.DiemQT);
                    cmd.Parameters.AddWithValue("@DiemCK", diem.DiemCK);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool UpdateDiem(Diem diem, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_SuaDiem @MaSV, @MaLHP, @DiemQT, @DiemCK";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSV", diem.MaSV);
                    cmd.Parameters.AddWithValue("@MaLHP", diem.MaLHP);
                    cmd.Parameters.AddWithValue("@DiemQT", diem.DiemQT);
                    cmd.Parameters.AddWithValue("@DiemCK", diem.DiemCK);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                   error =  ex.Message;
                   return false;
            }
        }
    }
}
