using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALLib
{
    public class LopHocDAL
    {
        public List<LopHoc> GetAllLopHoc()
        {
            List<LopHoc> lopHoc = new List<LopHoc>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = "SELECT MaLH, TenLH FROM vw_LopHoc";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    lopHoc.Add(new LopHoc
                    {
                        TenLH = reader.GetString(1),
                        MaLH = reader.GetString(0)
                    });
                }
            }

            return lopHoc;
        }
        public bool InsertLopHoc(LopHoc lopHoc, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_ThemLopHoc @MaLH, @TenLH";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaLH", lopHoc.MaLH);
                    cmd.Parameters.AddWithValue("@TenLH", lopHoc.TenLH);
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
