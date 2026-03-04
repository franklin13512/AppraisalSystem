using Appraisal_System_Model;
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
    public partial class FormUserAppraisalEdit : Form
    {
        private int UserId;
        private string Year;
        private Action TheBindDgv;

        public FormUserAppraisalEdit()
        {
            InitializeComponent();
        }

        public FormUserAppraisalEdit(int TheUserId, string TheYear, Action BindDgv):this()
        {
            UserId = TheUserId;
            Year = TheYear;
            TheBindDgv = BindDgv;
        }

        private void flowLayoutPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void FormUserAppraisalEdit_Load(object sender, EventArgs e)
        {
            CreateControls();
            BindControls();
        }

        private void BindControls()
        {
            List<UserAppraisals> TheUserAppList = UserAppraisals.ListByUserIdAndYear(UserId, Year);
            foreach (var Ua in TheUserAppList)
            {
                var Controls = flp.Controls;
                foreach (Control TheElements in Controls)
                {
                    if (TheElements is Panel)
                    {
                        var TheElEls = TheElements.Controls;
                        foreach (var TheElEl in TheElEls)
                        {
                            if (TheElEl is TextBox)
                            {
                                int AcId = Convert.ToInt32(((TextBox)TheElEl).Name.Split('_')[1]);
                                ((TextBox)TheElEl).Text = TheUserAppList.Find(m => m.CoefficientId == AcId).Count.ToString();
                            }
                        }

                    }
                }
            }
        }

        private void CreateControls()
        {
            List<AppraisalCoefficients> TheAppCoeList = AppraisalCoefficients.ListAll();
            foreach (var Ac in TheAppCoeList)
            {
                Panel ThePanel = new Panel();

                Label TheLabel = new Label
                {
                    Text = Ac.AppraisalType,
                    Width = 60,
                    Location = new Point(0, 4),
                };

                TextBox TheTextBox = new TextBox
                {
                    Location = new Point(66, 0),
                    Width = 120,
                    Height = 26,
                    Name = "txtAppraisalType_" + Ac.Id
                };

                ThePanel.Controls.Add(TheLabel);
                ThePanel.Controls.Add(TheTextBox);
                flp.Controls.Add(ThePanel);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            var Controls = flp.Controls;
            foreach (Control TheElements in Controls)
            {
                if (TheElements is Panel)
                {
                    var TheElEls = TheElements.Controls;
                    foreach (var TheElEl in TheElEls)
                    {
                        if (TheElEl is TextBox)
                        {
                            int AcId = Convert.ToInt32(((TextBox)TheElEl).Name.Split('_')[1]);
                            double TheCount = Convert.ToDouble(((TextBox)TheElEl).Text);
                            UserAppraisals.Delete(UserId,Year, AcId);
                            UserAppraisals TheUserApp = new UserAppraisals
                            {
                                UserId = UserId,
                                CoefficientId = AcId,
                                AssessmentYear = Convert.ToInt32(Year),
                                Count = TheCount,
                                IsDel = false
                            };
                            UserAppraisals.Insert(TheUserApp);

                        }
                    }

                }
            }
            MessageBox.Show("Modifiy successful");
            TheBindDgv();
            this.Close();
        }
    }
}
