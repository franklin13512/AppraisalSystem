using AppraisalSystem.Utility;
using AppraisalSystemUtility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Appraisal_System_Model
{
    public class UserAppraisals
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CoefficientId { get; set; }
        public double Count { get; set; }
        public int AssessmentYear {  get; set; }
        public bool IsDel {  get; set; }

        public static List<UserAppraisals> ListByUserIdAndYear(int UserId, string Year)
        {
            List<UserAppraisals> TheUserAppList = new List<UserAppraisals>();
            DataTable Dt = SqlHelper.ExcuteTable("SELECT * FROM UserAppraisals WHERE UserId = @UserId AND AssessmentYear = @AssessmentYear",
                new System.Data.SqlClient.SqlParameter("@UserId", UserId),
                new System.Data.SqlClient.SqlParameter("@AssessmentYear", Year)
                );
            foreach (DataRow dr in Dt.Rows)
            {
                TheUserAppList.Add(dr.DataRowToModel<UserAppraisals>());
            }
            return TheUserAppList;
        }

        public static void Insert(UserAppraisals TheUserAppraisals)
        {
            SqlHelper.ExcuteNonQuery("INSERT INTO UserAppraisals (UserId, CoefficientId,Count,AssessmentYear,IsDel) VALUES (@UserId, @CoefficientId,@Count,@AssessmentYear,@IsDel)",
                new System.Data.SqlClient.SqlParameter("@UserId", TheUserAppraisals.UserId),
                new System.Data.SqlClient.SqlParameter("@CoefficientId", TheUserAppraisals.CoefficientId),
                new System.Data.SqlClient.SqlParameter("@Count", TheUserAppraisals.Count),
                new System.Data.SqlClient.SqlParameter("@AssessmentYear", TheUserAppraisals.AssessmentYear),
                new System.Data.SqlClient.SqlParameter("@IsDel", TheUserAppraisals.IsDel)
                );
        }

        public static void Delete(int UserId, string AssessmentYear, int CoefficientId)
        {
            SqlHelper.ExcuteNonQuery("DELETE FROM UserAppraisals WHERE UserId = @UserId AND AssessmentYear = @AssessmentYear AND CoefficientId = @CoefficientId",
                new System.Data.SqlClient.SqlParameter("@UserId", UserId),
                new System.Data.SqlClient.SqlParameter("@AssessmentYear", AssessmentYear),
                new System.Data.SqlClient.SqlParameter("@CoefficientId", CoefficientId)
                );
        }
    }
}
