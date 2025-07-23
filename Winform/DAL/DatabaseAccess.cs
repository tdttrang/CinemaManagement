using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    // tạo chuỗi kết nối Sql
    public class SqlConectionData
    {
        public static SqlConnection Connect()
        {
            string strcon = @"Data Source=LAPTOP-3H8QKBA0;Initial Catalog=CinemaMagement;Integrated Security=True;Encrypt=False";
            SqlConnection conn = new SqlConnection(strcon);
            return conn;
        }
    }
}
