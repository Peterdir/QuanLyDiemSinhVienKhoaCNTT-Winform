using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DALLib
{
    public class SinhVienDAL
    {
        public List<SinhVienClass> GetAllStudents()
        {
            List<SinhVienClass> students = new List<SinhVienClass>();

            using (SqlConnection conn = DatabaseHelper.GetConnection())
            {
                conn.Open();
                string query = @"SELECT MaSV, HoTen, GioiTinh, NgaySinh, Email, SDT, QueQuan, MaLH FROM vw_SinhVien";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    students.Add(new SinhVienClass
                    {
                        MaSV = reader.GetInt32(0),
                        HoTen = reader.GetString(1),
                        GioiTinh = reader.GetString(2),
                        NgaySinh = reader.GetDateTime(3),
                        Email = reader.GetString(4),
                        SDT = reader.GetString(5),
                        QueQuan = reader.GetString(6),
                        MaLH = reader.GetString(7)
                    });
                }
            }

            return students;
        }
        public bool InsertSinhVien(SinhVienClass sinhVien, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_ThemSinhVien @MaSV, @HoTen, @GioiTinh,  @NgaySinh,@Email,@SDT,@QueQuan,@MaLH";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSV", sinhVien.MaSV);
                    cmd.Parameters.AddWithValue("@HoTen", sinhVien.HoTen);
                    cmd.Parameters.AddWithValue("@GioiTinh", sinhVien.GioiTinh);
                    cmd.Parameters.AddWithValue("@NgaySinh", sinhVien.NgaySinh);
                    cmd.Parameters.AddWithValue("@Email", sinhVien.Email);
                    cmd.Parameters.AddWithValue("@SDT", sinhVien.SDT);
                    cmd.Parameters.AddWithValue("@QueQuan", sinhVien.QueQuan);
                    cmd.Parameters.AddWithValue("@MaLH", sinhVien.MaLH);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool UpdateSinhVien(SinhVienClass sinhVien, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_SuaSinhVien @MaSV, @HoTen, @GioiTinh,  @NgaySinh,@Email,@SDT,@QueQuan,@MaLH";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSV", sinhVien.MaSV);
                    cmd.Parameters.AddWithValue("@HoTen", sinhVien.HoTen);
                    cmd.Parameters.AddWithValue("@GioiTinh", sinhVien.GioiTinh);
                    cmd.Parameters.AddWithValue("@NgaySinh", sinhVien.NgaySinh);
                    cmd.Parameters.AddWithValue("@Email", sinhVien.Email);
                    cmd.Parameters.AddWithValue("@SDT", sinhVien.SDT);
                    cmd.Parameters.AddWithValue("@QueQuan", sinhVien.QueQuan);
                    cmd.Parameters.AddWithValue("@MaLH", sinhVien.MaLH);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public bool DeleteSinhVien(int maSV, out string error)
        {
            error = string.Empty;
            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "exec proc_XoaSinhVien @MaSV";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@MaSV", maSV);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
                return false;
            }
        }
        public decimal? TinhDiemTBTichLuy_He10(int maSV, out string error)
        {
            error = string.Empty;
            decimal? result = null;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT dbo.fn_TinhDiemTBTichLuy_He10(@MaSV)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        object data = cmd.ExecuteScalar();
                        result = data != DBNull.Value ? Convert.ToDecimal(data) : (decimal?)null;
                    }
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
            }

            return result;
        }

        public decimal? TinhDiemTBTichLuy_He4(int maSV, out string error)
        {
            error = string.Empty;
            decimal? result = null;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT dbo.fn_TinhDiemTBTichLuy_He4(@MaSV)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        object data = cmd.ExecuteScalar();
                        result = data != DBNull.Value ? Convert.ToDecimal(data) : (decimal?)null;
                    }
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
            }

            return result;
        }

        public decimal? TinhDiemTBHocKy_He10(int maSV, string namHoc, string hocKy, out string error)
        {
            error = string.Empty;
            decimal? result = null;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT dbo.fn_TinhDiemTBHocKy_He10(@MaSV, @NamHoc, @HocKy)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                        cmd.Parameters.AddWithValue("@HocKy", hocKy);

                        object data = cmd.ExecuteScalar();
                        result = data != DBNull.Value ? Convert.ToDecimal(data) : (decimal?)null;
                    }
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
            }

            return result;
        }

        public decimal? TinhDiemTBHocKy_He4(int maSV, string namHoc, string hocKy, out string error)
        {
            error = string.Empty;
            decimal? result = null;

            try
            {
                using (SqlConnection conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();
                    string query = "SELECT dbo.fn_TinhDiemTBHocKy_He4(@MaSV, @NamHoc, @HocKy)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@MaSV", maSV);
                        cmd.Parameters.AddWithValue("@NamHoc", namHoc);
                        cmd.Parameters.AddWithValue("@HocKy", hocKy);

                        object data = cmd.ExecuteScalar();
                        result = data != DBNull.Value ? Convert.ToDecimal(data) : (decimal?)null;
                    }
                }
            }
            catch (SqlException ex)
            {
                error = ex.Message;
            }

            return result;
        }
    }
}
//    @MaSV INT,                  -- Mã sinh viên
//    @HoTen NVARCHAR(50),        -- Họ và tên
//    @GioiTinh NVARCHAR(50),         -- Giới tính
//    @NgaySinh DATE,             -- Ngày sinh
//    @Email CHAR(50),            -- Email (UNIQUE)
//    @SDT CHAR(50),              -- Số điện thoại (UNIQUE)
//    @QueQuan NVARCHAR(50),      -- Quê quán
//    @MaLH CHAR(50)              -- Mã lớp học (FK)