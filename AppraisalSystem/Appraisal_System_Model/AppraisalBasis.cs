using AppraisalSystem.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppraisalSystem.Models
{
    public class AppraisalBasis
    {
        public int Id { get; set; }
        public string BaseType {  get; set; }
        public int AppraisalBase {  get; set; }
        public bool IsDel {  get; set; }

        public static List<AppraisalBasis> ListAll()
        {
            List<AppraisalBasis> TheAppraisalBasesList = new List<AppraisalBasis>();
            DataTable Dt = SqlHelper.ExcuteTable("SELECT * FROM AppraisalBases");
            foreach (DataRow dr in Dt.Rows)
            {
                TheAppraisalBasesList.Add(ToModels(dr));
            }
            return TheAppraisalBasesList;
        }

        private static AppraisalBasis ToModels(DataRow Row)
        {
            AppraisalBasis TheAppraisalBases = new AppraisalBasis();
            TheAppraisalBases.Id = (int)Row["Id"];
            TheAppraisalBases.BaseType = Row["BaseType"].ToString();
            TheAppraisalBases.AppraisalBase = (int)Row["AppraisalBase"];
            TheAppraisalBases.IsDel = (bool)Row["IsDel"];

            return TheAppraisalBases;
        }

    }
}
