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
    public delegate void DelBindDgv();

    public partial class FormUserManager : Form
    {
        DelBindDgv TheDelDgv;

        public FormUserManager()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void FormUserManager_Load(object sender, EventArgs e)
        {
            BindCbx();
            BindDgv();
            TheDelDgv = BindDgv;
        }

        private void BindDgv()
        {
            string UserName = txtUserName.Text.Trim();
            int BaseTypeId = (int)cbxBase.SelectedIndex;
            bool IsStop = chkIsStop.Checked;
            dgvUserAppraisal.AutoGenerateColumns = false;

            if (BaseTypeId == 0)
            {
                dgvUserAppraisal.DataSource = UserAppraisalBases.GetListJointAppraisal().FindAll
                    (m => m.UserName.Contains(UserName) && m.IsDel == IsStop);
            }
            else
            {

                dgvUserAppraisal.DataSource = UserAppraisalBases.GetListJointAppraisal().FindAll
                    (m => m.UserName.Contains(UserName) && m.BaseTypeId == BaseTypeId && m.IsDel == IsStop);
            }
        }

        private void BindCbx()
        {
            List<AppraisalBasis> TheAppraisalBasesList = new List<AppraisalBasis>();
            TheAppraisalBasesList = AppraisalBasis.ListAll();
            TheAppraisalBasesList.Insert(0, new AppraisalBasis
            {

                Id = 0,
                BaseType = "-查询所有-",
                AppraisalBase = 0,
                IsDel = false,

            });

            cbxBase.DataSource = TheAppraisalBasesList;
            cbxBase.DisplayMember = "BaseType";
            cbxBase.ValueMember = "Id";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            BindDgv();
        }

        private void dgvUserAppraisal_MouseDown(object sender, MouseEventArgs e)
        {
            if(e.Button == MouseButtons.Right)
            {
                tsmAdd.Visible = true;

                tsmEdit.Visible = false;
                tsmStart.Visible = false;
                tsmStop.Visible = false;
            }
        }

        private void dgvUserAppraisal_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                if(e.RowIndex > -1)
                {
                    dgvUserAppraisal.Rows[e.RowIndex].Selected = true;

                    tsmAdd.Visible = true;
                    tsmEdit.Visible = true;
                    tsmStart.Visible = false;
                    tsmStop.Visible = false;

                    bool IsDel = (bool)dgvUserAppraisal.SelectedRows[0].Cells["IsDel"].Value;
                    if (IsDel)
                    {
                        tsmStart.Visible = true;
                        tsmStop.Visible = false;
                    }
                    else
                    {
                        tsmStop.Visible = true;
                        tsmStart.Visible = false;
                    }


                }
            }
        }

        private void tsmAdd_Click(object sender, EventArgs e)
        {
            FormSetUser TheFormSetUser = new FormSetUser(TheDelDgv);
            TheFormSetUser.ShowDialog();

            BindDgv();
        }

        private void tsmEdit_Click(object sender, EventArgs e)
        {
            int TheId = (int)dgvUserAppraisal.SelectedRows[0].Cells["Id"].Value;
            FormSetUser TheFormSetUser = new FormSetUser(TheDelDgv, TheId);
            TheFormSetUser.ShowDialog();
        }
    }
}
