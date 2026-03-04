using AppraisalSystem.Models;
using AppraisalSystem.Utility;
using AppraisalSystemUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appraisal_System_Model
{
    public class Users
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string PassWord {  get; set; }
        public string Sex { get; set; }
        public int BaseTypeId { get; set; }
        public bool IsDel { get; set; }

        public static List<Users> ListAll()
        {
            List<Users> TheUsers = new List<Users>();
            DataTable Dt = SqlHelper.ExcuteTable("SELECT u.Id,u.PassWord, u.BaseTypeId, u.UserName, u.Sex,u.IsDel FROM Users u");
            foreach (DataRow dr in Dt.Rows)
            {
                TheUsers.Add(dr.DataRowToModel<Users>());
            }
            return TheUsers;
        }

        public static int Insert(Users TheUser)
        {
           return SqlHelper.ExcuteNonQuery("INSERT INTO Users(UserName,PassWord,Sex,BaseTypeId,IsDel) VALUES (@UserName,@PassWord,@Sex,@BaseTypeId,@IsDel)", 
                new SqlParameter("@UserName", TheUser.UserName),
                new SqlParameter("@PassWord", TheUser.PassWord),
                new SqlParameter("@Sex", TheUser.Sex),
                new SqlParameter("@BaseTypeId", TheUser.BaseTypeId),
                new SqlParameter("@IsDel", TheUser.IsDel)
                );
        }

        public static int Update(Users TheUser)
        {
            int Rows = SqlHelper.ExcuteNonQuery("UPDATE Users SET UserName = @UserName,PassWord = @PassWord,Sex = @Sex,BaseTypeId = @BaseTypeId,IsDel = @IsDel WHERE Id = @Id",
                 new SqlParameter("@Id", TheUser.Id),
                 new SqlParameter("@UserName", TheUser.UserName),
                 new SqlParameter("@PassWord", TheUser.PassWord),
                 new SqlParameter("@Sex", TheUser.Sex),
                 new SqlParameter("@BaseTypeId", TheUser.BaseTypeId),
                 new SqlParameter("@IsDel", TheUser.IsDel)
 
                 );

            return Rows;
        }
    }
}
