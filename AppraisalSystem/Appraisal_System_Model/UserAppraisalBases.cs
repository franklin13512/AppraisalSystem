using AppraisalSystem.Utility;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AppraisalSystem.Models
{
    public class UserAppraisalBases
    {
        public int Id { get; set; }
        public string UserName { get; set; }
        public string Sex { get; set; }
        public int BaseTypeId { get; set; }
        public string BaseType { get; set; }
        public int AppraisalBase { get; set; }
        public bool IsDel { get; set; }

        public static DataTable GetDtJointAppraisal()
        {
            DataTable Dt = SqlHelper.ExcuteTable("SELECT u.Id,u.UserName,u.Sex,u.BaseTypeId,u.IsDel,a.AppraisalBase,a.BaseType from Users u LEFT JOIN AppraisalBases a ON u.BaseTypeId = a.Id");
            List<UserAppraisalBases> TheUserAppraisalBasesList = new List<UserAppraisalBases>();

            return Dt;
        }

        public static List<UserAppraisalBases> GetListJointAppraisal()
        {
            DataTable Dt = SqlHelper.ExcuteTable("SELECT u.Id,u.UserName,u.Sex,u.BaseTypeId,u.IsDel,a.AppraisalBase,a.BaseType from Users u LEFT JOIN AppraisalBases a ON u.BaseTypeId = a.Id");
            List<UserAppraisalBases> TheUserAppraisalBasesList = new List<UserAppraisalBases>();
            foreach (DataRow dr in Dt.Rows)
            {
                TheUserAppraisalBasesList.Add(ToModel(dr));
            }

            return TheUserAppraisalBasesList;
        }

        private static UserAppraisalBases ToModel(DataRow Row)
        {
            UserAppraisalBases TheUserAppraisal = new UserAppraisalBases();
            TheUserAppraisal.Id = (int)Row["Id"];
            TheUserAppraisal.UserName = Row["UserName"].ToString();
            TheUserAppraisal.Sex = Row["Sex"].ToString();
            TheUserAppraisal.BaseTypeId = (int)Row["BaseTypeId"];
            TheUserAppraisal.BaseType = Row["BaseType"].ToString();
            TheUserAppraisal.AppraisalBase = (int)Row["AppraisalBase"];
            TheUserAppraisal.IsDel = (bool)Row["IsDel"];
            return TheUserAppraisal;
        }
    }
}
