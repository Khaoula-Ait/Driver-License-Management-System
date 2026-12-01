using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.Applications
{
    public partial class frmListApplicationTypes : Form
    {

        DataTable _dtApplicationTypes;
        public frmListApplicationTypes()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        void _AssingApplicationTypesColumns()
        {
            dgvApplicationTypes.Columns[0].HeaderText = "ID";
            dgvApplicationTypes.Columns[0].Width = 90;
            dgvApplicationTypes.Columns[1].HeaderText = "Title";
            dgvApplicationTypes.Columns[1].Width = 450;
            dgvApplicationTypes.Columns[2].HeaderText = "Fee";
            dgvApplicationTypes.Columns[2].Width = 110;


        }

        void _LoadfrmListApplicationTypes()
        {
            _dtApplicationTypes = clsApplicationType.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dtApplicationTypes;
            lbRecords.Text = dgvApplicationTypes.Rows.Count.ToString();
            if (dgvApplicationTypes.Rows.Count > 0)
            {
                _AssingApplicationTypesColumns();
            }


        }

        private void editApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmEditApplicationType EditApplicationType = new frmEditApplicationType((int)dgvApplicationTypes.CurrentRow.Cells[0].Value);
            EditApplicationType.OnSave += StateIsEditSaved;
            EditApplicationType.ShowDialog();
        }

        void StateIsEditSaved(bool isSaved)
        {
            if(isSaved)
            {
                MessageBox.Show("Update Saved Seccussfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                frmListApplicationTypes_Load(null, null);
            }
            else
            {
                MessageBox.Show("Unable To Save Update", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frmListApplicationTypes_Load(object sender, EventArgs e)
        {
            _LoadfrmListApplicationTypes();
        }
    }
}
