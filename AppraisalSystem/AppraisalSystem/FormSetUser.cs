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
    public partial class FormSetUser : Form
    {
        private DelBindDgv TheDel;

        public FormSetUser(DelBindDgv TheDelBindDgv)
        {
            InitializeComponent();
            TheDel = TheDelBindDgv;

        }
        private Users TheUser;

        public FormSetUser(DelBindDgv TheDelBindDgv, int UserId):this(TheDelBindDgv)
        {
            TheUser = Users.ListAll().Find(m => m.Id == UserId);

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void FormSetUser_Load(object sender, EventArgs e)
        {

            List<AppraisalBasis> TheAppraisalBasesList = new List<AppraisalBasis>();
            TheAppraisalBasesList = AppraisalBasis.ListAll();

            cbxBase.DataSource = TheAppraisalBasesList;
            cbxBase.DisplayMember = "BaseType";
            cbxBase.ValueMember = "Id";

            txtUserName.Text = TheUser.UserName;
            cbxBase.SelectedValue = TheUser.BaseTypeId;
            cbxSex.Text = TheUser.Sex;
            chkIsStop.Checked = TheUser.IsDel;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string UserName = txtUserName.Text.Trim();
            int BaseTypeId = (int)cbxBase.SelectedValue;
            string Sex = cbxSex.Text;
            bool IsDel = chkIsStop.Checked;



            if (TheUser == null)
            {
                Users TheUser = new Users
                {
                    UserName = UserName,
                    BaseTypeId = BaseTypeId,
                    Sex = Sex,
                    IsDel = IsDel,
                    PassWord = "111"
                };
                Users.Insert(TheUser);
                MessageBox.Show("Add Successuful");
            }
            else
            {
                TheUser.UserName = UserName;
                TheUser.BaseTypeId = BaseTypeId;
                TheUser.Sex = Sex;
                TheUser.IsDel = IsDel;

                Users.Update(TheUser);
                MessageBox.Show("Update Successuful");
            }


            TheDel();
            //this.Close();
        }
    }
}
