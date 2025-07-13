using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    // tạo chuỗi kết nối Sql
    public class SqlConectionData
    {
        public static SqlConnection Connect()
        {
            string strcon = @"Data Source=PhuongGiao\\SQLEXPRESS;Initial Catalog=CinemaMagement;Integrated Security=True;Encrypt=False;Trust Server Certificate=True";
            SqlConnection conn = new SqlConnection(strcon);
            return conn;
        }
    }
    public class DatabaseAccess
    {
        
       
    }
}
