using Appraisal_System_Model;
using AppraisalSystem.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AppraisalSystem
{
    public partial class FormUserAppraisal : Form
    {
        public FormUserAppraisal()
        {
            InitializeComponent();
        }

        Action BindDgv;

        private void FormUserAppraisal_Load(object sender, EventArgs e)
        {
            SetCol();
            BindDgvUserAppraisal();

            BindDgv = BindDgvUserAppraisal;
        }

        private void BindDgvUserAppraisal()
        {
            DataTable DtUser = UserAppraisalBases.GetDtJointAppraisal();
            List<AppraisalCoefficients> TheAppCoeList = AppraisalCoefficients.ListAll();

            foreach (var Item in TheAppCoeList)
            {
                DtUser.Columns.Add(new DataColumn
                {
                    ColumnName = "AppraisalType" + Item.Id
                });
                DtUser.Columns.Add(new DataColumn
                {
                    ColumnName = "AppraisalCoefficient" + Item.Id
                });
                DtUser.Columns.Add(new DataColumn
                {
                    ColumnName = "CalculationMethod" + Item.Id
                });
            }

            DtUser.Columns.Add(new DataColumn
            {
                ColumnName = "AssessmentYear"
            });
            DtUser.Columns.Add(new DataColumn
            {
                ColumnName = "YearBonus"
            });

            List<UserAppraisalCoefficients> TheUserAppCoeList = UserAppraisalCoefficients.ListAll();
            for (int i = 0; i < DtUser.Rows.Count; i++)
            {
                var uacFilter = TheUserAppCoeList.FindAll(m => m.UserId == (int)DtUser.Rows[i]["Id"] && m.AssessmentYear == Convert.ToInt32(cbxYear.Text));

                double[] YearBonusArray = new double[uacFilter.Count];

                for (int j = 0; j < uacFilter.Count; j++)
                {
                    string AppraisalTypeKey = "AppraisalType" + uacFilter[j].CoefficientId;
                    double AppraisalTypeCountValue = uacFilter[j].Count;

                    string AppraisalCoefficientKey = "AppraisalCoefficient" + uacFilter[j].CoefficientId;
                    double AppraisalCoefficientValue = uacFilter[j].AppraisalCoefficient;

                    string CalculationMethodKey = "CalculationMethod" + uacFilter[j].CoefficientId;
                    int CalculationMethodKeyValue = (int)uacFilter[j].CalculationMethod;

                    DtUser.Rows[i][AppraisalTypeKey] = AppraisalTypeCountValue;
                    DtUser.Rows[i][AppraisalCoefficientKey] = AppraisalCoefficientValue;
                    DtUser.Rows[i][CalculationMethodKey] = CalculationMethodKeyValue;

                    YearBonusArray[j] = AppraisalCoefficientValue * AppraisalTypeCountValue * CalculationMethodKeyValue;
                }
                DtUser.Rows[i]["AssessmentYear"] = cbxYear.Text;
                double YearBonusAll = 0;
                for (int j = 0; j < YearBonusArray.Length; j++)
                {
                    YearBonusAll += YearBonusArray[j];
                }
                double YearBonus = Convert.ToDouble(DtUser.Rows[i]["AppraisalBase"]) * (1 + YearBonusAll);

                DtUser.Rows[i]["YearBonus"] = YearBonus < 0 ? 0 : YearBonus;
            }

            dgvUserAppraisal.AutoGenerateColumns = false;
            dgvUserAppraisal.DataSource = DtUser;
        }

        private void SetCol()
        {
            List<AppraisalCoefficients> TheAppCoeList = AppraisalCoefficients.ListAll();
            List<DataGridViewTextBoxColumn> DataGridViewTxtBoxColumn = new
                List<DataGridViewTextBoxColumn>();

            foreach (var AppCoe in TheAppCoeList)
            {
                DataGridViewTxtBoxColumn.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = AppCoe.AppraisalType,
                    Name = "AppraisalType" + AppCoe.Id.ToString(),
                    DataPropertyName = "AppraisalType" + AppCoe.Id.ToString(),
                    ReadOnly = true,
                    Width = 88
                });

                DataGridViewTxtBoxColumn.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "系数",
                    Name = "AppraisalCoefficient" + AppCoe.Id.ToString(),
                    DataPropertyName = "AppraisalType" + AppCoe.Id.ToString(),
                    ReadOnly = true,
                    Width = 88
                });

                DataGridViewTxtBoxColumn.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "计算方式",
                    Name = "CalculationMethod" + AppCoe.Id.ToString(),
                    DataPropertyName = "AppraisalType" + AppCoe.Id.ToString(),
                    ReadOnly = true,
                    Width = 88
                });
            }
            dgvUserAppraisal.Columns.AddRange(DataGridViewTxtBoxColumn.ToArray());
            dgvUserAppraisal.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "考核年度",
                Name = "AssessmentYear",
                DataPropertyName = "AssessmentYear",
                ReadOnly = true,
                Width = 166
            });
            dgvUserAppraisal.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "实发年终奖",
                Name = "YearBonus",
                DataPropertyName = "YearBonus",
                ReadOnly = true,
                Width = 166
            });
        }

        private void dgvUserAppraisal_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvUserAppraisal_MouseDown(object sender, MouseEventArgs e)
        {
            tsmEdit.Visible = false;
        }

        private void dgvUserAppraisal_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
            {
                if (e.RowIndex > -1)
                {
                    dgvUserAppraisal.ClearSelection();
                    dgvUserAppraisal.Rows[e.RowIndex].Selected = true;
                }
            }

            tsmEdit.Visible = true;
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            string Year = cbxYear.Text;
            int UserId = (int)dgvUserAppraisal.SelectedRows[0].Cells["Id"].Value;

            FormUserAppraisalEdit TheFormUserAppraisalEdit = new FormUserAppraisalEdit(UserId, Year, BindDgv);
            TheFormUserAppraisalEdit.ShowDialog();
        }
    }
}
