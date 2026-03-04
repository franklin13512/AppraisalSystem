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
    public class UserAppraisalCoefficients
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CoefficientId { get; set; }
        public double Count { get; set; }
        public int AssessmentYear { get; set; }
        public string AppraisalType {  get; set; }
        public double AppraisalCoefficient {  get; set; }
        public int CalculationMethod {  get; set; }
        public bool IsDel {  get; set; }

        public static List<UserAppraisalCoefficients> ListAll()
        {
            List<UserAppraisalCoefficients> TheUserAppCoeList = new List<UserAppraisalCoefficients>();
            DataTable Dt = SqlHelper.ExcuteTable("SELECT ua.*,ac.AppraisalType,ac.AppraisalCoefficient,ac.CalculationMethod FROM UserAppraisals ua LEFT JOIN AppraisalCoefficients ac ON ua.CoefficientId = ac.Id");
            foreach (DataRow Row in Dt.Rows)
            {
                TheUserAppCoeList.Add(Row.DataRowToModel<UserAppraisalCoefficients>()); 
            }
            return TheUserAppCoeList;
        }
    }
}
