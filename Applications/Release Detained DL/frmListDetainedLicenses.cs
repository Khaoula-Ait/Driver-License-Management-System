using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.Release_Detain_DLs
{
    public partial class frmListDetainedLicenses : Form
    {

        DataTable _dtDetainedLicensesList  ;
       enum enFilterBy { None=0,DetainID=1,IsReleased=2,NationalNo=3,FullName=4,ReleaseApplicationID=5}
        enFilterBy _FilterByColumn;
        public frmListDetainedLicenses()
        {
            InitializeComponent();
        }

        void _FillcbFilterBy()
        {
            cbFilterBy.Items.Add("None");
            cbFilterBy.Items.Add("Detain ID");
            cbFilterBy.Items.Add("Is Released");
            cbFilterBy.Items.Add("National No");
            cbFilterBy.Items.Add("Full Name");
            cbFilterBy.Items.Add("Release Application ID");
        }


        void _AssingColumnNames()
        {
            dgvDetainedLicenses.Columns[0].HeaderText = "D.ID";
            dgvDetainedLicenses.Columns[0].Width = 50;
            
            dgvDetainedLicenses.Columns[1].HeaderText = "L.ID";
            dgvDetainedLicenses.Columns[1].Width = 50;

            dgvDetainedLicenses.Columns[2].HeaderText = "Detain Date";
            dgvDetainedLicenses.Columns[2].Width = 170;

            dgvDetainedLicenses.Columns[3].HeaderText = "Is Released";
            dgvDetainedLicenses.Columns[3].Width = 100;

            dgvDetainedLicenses.Columns[4].HeaderText = "Fine Fees";
            dgvDetainedLicenses.Columns[4].Width = 100;

            dgvDetainedLicenses.Columns[5].HeaderText = "Release Date";
            dgvDetainedLicenses.Columns[5].Width = 170;

            dgvDetainedLicenses.Columns[6].HeaderText = "N.No";
            dgvDetainedLicenses.Columns[6].Width = 70;
            
            dgvDetainedLicenses.Columns[7].HeaderText = "Full Name";
            dgvDetainedLicenses.Columns[7].Width = 200;

            dgvDetainedLicenses.Columns[8].HeaderText = "Release AppID";
            dgvDetainedLicenses.Columns[8].Width = 130;
        }

        void _FilldgvDetainedLicensesList()
        {
            _dtDetainedLicensesList = clsDetainedLicense.GetAllDetainedLicenses();
            dgvDetainedLicenses.DataSource = _dtDetainedLicensesList;
            lbDetainLDsRocords.Text = dgvDetainedLicenses.Rows.Count.ToString();
            if(dgvDetainedLicenses.Rows.Count>0)
            {
                _AssingColumnNames();
            }
            cbFilterBy.SelectedIndex = 0;
        }

        private void frmDetainedDriverLicenseManagment_Load(object sender, EventArgs e)
        {
            _FillcbFilterBy();
            _FilldgvDetainedLicensesList();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilterBy.SelectedIndex==2)
            {
                txtFilterBy.Visible = false;
                txtFilterBy.Text = "";
                cbIsReleased.Visible = true;
            }
            else if(cbFilterBy.SelectedIndex!=0)
            {
                cbIsReleased.Visible = false;
                txtFilterBy.Text = "";
                txtFilterBy.Visible = true;
                txtFilterBy.Focus();
            }
            else
            {
                txtFilterBy.Visible = false;
                cbIsReleased.Visible = false;
                txtFilterBy.Text = "";
             
            }
            _FilterByColumn =(enFilterBy)cbFilterBy.SelectedIndex;
        }

        

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtFilterBy.Text))
            {
                switch (_FilterByColumn)
                {
                    case enFilterBy.DetainID:
                    case enFilterBy.ReleaseApplicationID:
                        {
                            _dtDetainedLicensesList.DefaultView.RowFilter = $"{_FilterByColumn} = {int.Parse(txtFilterBy.Text)}";
                            break;
                        }

                    case enFilterBy.NationalNo:
                    case enFilterBy.FullName:
                        {
                            _dtDetainedLicensesList.DefaultView.RowFilter = $"{_FilterByColumn} LIKE '${txtFilterBy.Text}%'";
                            break;
                        }
                    default:
                        {
                            _dtDetainedLicensesList.DefaultView.RowFilter = "";
                            break;
                        }


                }


            }
            else
                _dtDetainedLicensesList.DefaultView.RowFilter = "";
        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {

            if (cbIsReleased.SelectedIndex != 0)
            {
                _dtDetainedLicensesList.DefaultView.RowFilter = $"IsReleased={cbIsReleased.SelectedIndex - 1}";
            }
            else
                _dtDetainedLicensesList.DefaultView.RowFilter = "";

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo PersonCard = new frmShowPersonInfo((string)dgvDetainedLicenses.CurrentRow.Cells[6].Value);
            PersonCard.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowDrivingLicenseInfo DriverLicense = new frmShowDrivingLicenseInfo((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
            DriverLicense.ShowDialog();

        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory LicensesHistory = new frmShowPersonLicenseHistory(clsLicense.Find((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value).DriverInfo.PersonID);
            LicensesHistory.ShowDialog();
        }

        private void btnDetain_Click(object sender, EventArgs e)
        {
            frmDetainDriverLicense DetainDriverLicenseScreen = new frmDetainDriverLicense();
            DetainDriverLicenseScreen.OnLicenseDetained += WhenDetainOrRelease;
            DetainDriverLicenseScreen.ShowDialog();
        }

        private void btnRelease_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication releaseDriverLicense = new frmReleaseDetainedLicenseApplication();
            releaseDriverLicense.OnLicenseReleased += WhenDetainOrRelease;
            releaseDriverLicense.ShowDialog();

        }


        void WhenDetainOrRelease(bool isChange)
        {
            if(isChange)
            {
              _FilldgvDetainedLicensesList();
            }
        }

        private void cmsDetainedLicenses_Opening(object sender, CancelEventArgs e)
        {
            releaseDainedLicenseToolStripMenuItem.Enabled = !(bool)dgvDetainedLicenses.CurrentRow.Cells[3].Value;
        }

        private void releaseDainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication ReleaseDriverLicense = new frmReleaseDetainedLicenseApplication((int)dgvDetainedLicenses.CurrentRow.Cells[1].Value);
            ReleaseDriverLicense.OnLicenseReleased += WhenDetainOrRelease;
            ReleaseDriverLicense.ShowDialog();
          

        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(_FilterByColumn==enFilterBy.DetainID||_FilterByColumn==enFilterBy.ReleaseApplicationID)
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
        }
    }
}
