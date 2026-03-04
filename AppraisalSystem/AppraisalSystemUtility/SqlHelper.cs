using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppraisalSystem.Utility
{
    public class SqlHelper
    {
        public static string ConStr {  get; set; }

        public static DataTable ExcuteTable(string CmdText, params SqlParameter[] TheSqlParam) 
        {
            using (SqlConnection Conn = new SqlConnection(ConStr))
            {
                Conn.Open();
                SqlCommand Cmd = new SqlCommand(CmdText,Conn);
                Cmd.Parameters.AddRange(TheSqlParam);
                SqlDataAdapter Sda = new SqlDataAdapter(Cmd);
                DataSet Ds = new DataSet(); 
                Sda.Fill(Ds);
                return Ds.Tables[0];
            }
        }

        public static int ExcuteNonQuery(string CmdText, params SqlParameter[] TheSqlParam)
        {
            using (SqlConnection Conn = new SqlConnection(ConStr))
            {
                Conn.Open();
                SqlCommand Cmd = new SqlCommand(CmdText, Conn);
                Cmd.Parameters.AddRange(TheSqlParam);
                int Rows = Cmd.ExecuteNonQuery();
                if (Rows <= 0)
                {
                    //throw new Exception("Error1");
                }
                return Rows;
            }
        }
    }
}
