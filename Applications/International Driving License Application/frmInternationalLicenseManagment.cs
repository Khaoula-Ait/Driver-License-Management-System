using DVLD_Business;
using DVLD_Presentation.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.International_Driver_License
{
    public partial class frmInternationalLicenseManagment : Form
    {
        enum enFilteByColumnName { None=0,InternationalLicenseID=1,ApplicationID=2,DriverID=3,IssuedUsingLocalLicenseID=4,IsActive=5};
        enFilteByColumnName _FilterByColumnName = enFilteByColumnName.None;

      

        DataTable _dtInternationaLicenses;


        public frmInternationalLicenseManagment()
        {
            InitializeComponent();
        }

        void _FillcbFilterBy()
        {
            cbFilterBy.Items.Add("None");
            cbFilterBy.Items.Add("Int.License ID");
            cbFilterBy.Items.Add("Application ID");
            cbFilterBy.Items.Add("Driver ID");
            cbFilterBy.Items.Add("L.License ID");
            cbFilterBy.Items.Add("Is Active");
        }

        void _AssingColumnNames()
        {
            dgvInternationalDLApplications.Columns[0].HeaderText = "Int.License ID";
            dgvInternationalDLApplications.Columns[0].Width = 120;

            dgvInternationalDLApplications.Columns[1].HeaderText = "Application ID";
            dgvInternationalDLApplications.Columns[1].Width = 120;

            dgvInternationalDLApplications.Columns[2].HeaderText = "Driver ID";
            dgvInternationalDLApplications.Columns[2].Width = 100;

            dgvInternationalDLApplications.Columns[3].HeaderText = "License ID";
            dgvInternationalDLApplications.Columns[3].Width = 100;

            dgvInternationalDLApplications.Columns[4].HeaderText = "Issue Date";
            dgvInternationalDLApplications.Columns[4].Width = 170;

            dgvInternationalDLApplications.Columns[5].HeaderText = "Expiration Date";
            dgvInternationalDLApplications.Columns[5].Width = 180;

            dgvInternationalDLApplications.Columns[6].HeaderText = "Is Active";
            dgvInternationalDLApplications.Columns[6].Width = 70;


        }
        void _FilldgvInternationalDLApplications()
        {
            _dtInternationaLicenses = clsInternationalLicense.GetAllInternationalLicenses();
            dgvInternationalDLApplications.DataSource = _dtInternationaLicenses;
            lbInternationalDLRecod.Text = dgvInternationalDLApplications.Rows.Count.ToString();
            if(dgvInternationalDLApplications.Rows.Count>0)
            {
                _AssingColumnNames();

            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmInternationalDriverLicenseManagment_Load(object sender, EventArgs e)
        {
            _FillcbFilterBy();
            _FilldgvInternationalDLApplications();
        }

     

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            if(txtFilterBy.Text.Trim()=="" || _FilterByColumnName==enFilteByColumnName.None)
            {
                _dtInternationaLicenses.DefaultView.RowFilter = "";
                lbInternationalDLRecod.Text = dgvInternationalDLApplications.Rows.Count.ToString();
                return;
            }
            
            if(!string.IsNullOrWhiteSpace(txtFilterBy.Text))
            {
                switch(_FilterByColumnName)
                {
                    case enFilteByColumnName.ApplicationID:
                    case enFilteByColumnName.InternationalLicenseID:
                    case enFilteByColumnName.IssuedUsingLocalLicenseID:
                    case enFilteByColumnName.DriverID:
                        {
                            _dtInternationaLicenses.DefaultView.RowFilter = $"{_FilterByColumnName} = {int.Parse(txtFilterBy.Text)}";
                            break;
                        }
                    default:
                        {
                            _dtInternationaLicenses.DefaultView.RowFilter = "";
                            break;
                        }
                }
            }
            lbInternationalDLRecod.Text = dgvInternationalDLApplications.Rows.Count.ToString();


        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo PersonCard = new frmShowPersonInfo(clsDriver.GetPersonIDByDriverID((int)dgvInternationalDLApplications.CurrentRow.Cells[2].Value));
            PersonCard.ShowDialog();
                
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory LicenseHistory = new frmShowPersonLicenseHistory(clsDriver.GetPersonIDByDriverID( (int)dgvInternationalDLApplications.CurrentRow.Cells[2].Value));
            LicenseHistory.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowInternationalDriverLicense InternationDL = new frmShowInternationalDriverLicense((int)dgvInternationalDLApplications.CurrentRow.Cells[0].Value); 
            InternationDL.ShowDialog();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbFilterBy.SelectedIndex == 5)
            {
                txtFilterBy.Enabled = false;
                txtFilterBy.Text = "";
                txtFilterBy.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.SelectedIndex = 0;

            }
            else if (cbFilterBy.SelectedIndex!=0)
            {
                cbIsActive.Visible = false;
                txtFilterBy.Enabled = true;
                txtFilterBy.Text = "";
                txtFilterBy.Visible = true;
                txtFilterBy.Focus();
            }
            else
            {
                txtFilterBy.Enabled = false;
                txtFilterBy.Text = "";
                txtFilterBy.Visible = false;
            }

            _FilterByColumnName = (enFilteByColumnName)cbFilterBy.SelectedIndex;
          

        }

        void NewInternationalLicenseAdded(bool isAdded)
        {
            if (isAdded)
            {
                _FilldgvInternationalDLApplications() ;
            }

        }

        private void pbAddNewInetnationalApplication_Click(object sender, EventArgs e)
        {
            frmInternationalLicenseApplication InterDLApplication = new frmInternationalLicenseApplication();
            InterDLApplication.OnNewInternationalAdded += NewInternationalLicenseAdded;
            InterDLApplication.ShowDialog();

        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(_FilterByColumnName==enFilteByColumnName.InternationalLicenseID
                ||_FilterByColumnName==enFilteByColumnName.ApplicationID
                ||_FilterByColumnName==enFilteByColumnName.DriverID
                ||_FilterByColumnName==enFilteByColumnName.IssuedUsingLocalLicenseID)
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbIsActive.SelectedIndex == 0)
                _dtInternationaLicenses.DefaultView.RowFilter = "";
            else
            {
                _dtInternationaLicenses.DefaultView.RowFilter = $"IsActive = {cbIsActive.SelectedIndex - 1}";
            }
        }

        private void cbIsActive_VisibleChanged(object sender, EventArgs e)
        {
            _dtInternationaLicenses.DefaultView.RowFilter = "";
        }
    }
}
