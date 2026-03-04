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
    public partial class FormBaseManager : Form
    {
        public FormBaseManager()
        {
            InitializeComponent();
        }

        private void FormBaseManager_Load(object sender, EventArgs e)
        {
            dgvBase.DataSource = AppraisalBasis.ListAll();
        }

        private void dgvBase_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
