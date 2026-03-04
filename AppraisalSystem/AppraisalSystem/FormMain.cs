using AppraisalSystem.Common;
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


    public partial class FormMain : Form
    {
        FormUserManager TheFormUserManager;
        FormBaseManager TheFormBase;

        public FormMain()
        {
            InitializeComponent();
        }

        private void treeView1_AfterSelect(object sender, TreeViewEventArgs e)
        {
            foreach (TreeNode Node in trvMenu.Nodes)
            {
                Node.BackColor = Color.White;
                Node.ForeColor = Color.Black;
            }

            e.Node.BackColor = SystemColors.Highlight;
            e.Node.ForeColor = Color.White;

            Form TheForm = FormFactory<int>.CreateForm(e.Node.Tag.ToString());
            TheForm.MdiParent = this;
            TheForm.Parent = splitContainer1.Panel2;
            TheForm.Show();
        }

        private void FormMain_Load(object sender, EventArgs e)
        {

            Form TheForm = FormFactory<int>.CreateForm(0);
            TheForm.MdiParent = this;
            TheForm.Parent = splitContainer1.Panel2;
            TheForm.Show();
        }
    } 
}
