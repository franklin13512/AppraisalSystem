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
    public class AppraisalCoefficients
    {
        public int Id {  get; set; }
        public string AppraisalType {  get; set; }
        public double AppraisalCoefficient {  get; set; }
        public int CalculationMethod {  get; set; }
        public bool IsDel {  get; set; }

        public static List<AppraisalCoefficients> ListAll()
        {
            List<AppraisalCoefficients> TheAppraisalCoeList = new List<AppraisalCoefficients>();
            DataTable Dt = SqlHelper.ExcuteTable("SELECT * FROM AppraisalCoefficients");
            foreach(DataRow Dr in Dt.Rows)
            {
                TheAppraisalCoeList.Add(Dr.DataRowToModel<AppraisalCoefficients>());
            }
            
            return TheAppraisalCoeList;
        }
    }
}
