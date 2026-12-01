using DVLD_Business;
using DVLD_Presentation.Applications.Local_Driving_License_Application;
using DVLD_Presentation.Util;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.Applications
{
    public partial class frmListLocalDrivingLicenseApplications : Form
    {

        enum encbFilterByColumns { None=0,LocalDrivingLicenseApplicationID=1,ClassName=2,NationalNo=3,FullName=4,Status=5};
        encbFilterByColumns FilterByColumnName=encbFilterByColumns.None;


        private DataTable _dtLocalDrivingLicenseApplications;

       
        public frmListLocalDrivingLicenseApplications()
        {
            InitializeComponent();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        void dgvLDLApplicationChanged(bool isChanged)
        {
            if (isChanged)
            {
                _LoadfrmListLDLApplication();
            }
        }

        private void _AssingLocalDrivingLicenseApplicationsColumns()
        {

            dgvLDLApplications.Columns[0].HeaderText = "L.D.L AppID";
            dgvLDLApplications.Columns[0].Width = 90;

            dgvLDLApplications.Columns[1].HeaderText = "Driving Class";
            dgvLDLApplications.Columns[1].Width = 250;


            dgvLDLApplications.Columns[2].HeaderText = "National No";
            dgvLDLApplications.Columns[2].Width = 100;

            dgvLDLApplications.Columns[3].HeaderText = "Full Name";
            dgvLDLApplications.Columns[3].Width = 245;

            dgvLDLApplications.Columns[4].HeaderText = "Application Date";
            dgvLDLApplications.Columns[4].Width = 150;


            dgvLDLApplications.Columns[5].HeaderText = "Passed Tests";
            dgvLDLApplications.Columns[5].Width = 100;

            dgvLDLApplications.Columns[6].HeaderText = "Status";
            dgvLDLApplications.Columns[6].Width = 90;

        }
        void _FillcbFilterBy()
        {
            cbFilterBy.Items.Add("None");
            cbFilterBy.Items.Add("L.D.L AppID");
            cbFilterBy.Items.Add("Driving Class");
            cbFilterBy.Items.Add("National No");
            cbFilterBy.Items.Add("Full Name");
            cbFilterBy.Items.Add("Status");
        }

        void _LoadfrmListLDLApplication()
        {
            _dtLocalDrivingLicenseApplications = clsLocalDrivingLicnseApplication.GetAllLocalDrivingLicenseApplications();
            dgvLDLApplications.DataSource = _dtLocalDrivingLicenseApplications;
            lbRecords.Text = dgvLDLApplications.Rows.Count.ToString();
            if (dgvLDLApplications.Rows.Count > 0)
            {
                _AssingLocalDrivingLicenseApplicationsColumns();
                cbFilterBy.SelectedIndex = 0;
            }
        }
        private void frmLDLApplicationsManagement_Load(object sender, EventArgs e)
        {
            _FillcbFilterBy();
            _LoadfrmListLDLApplication();
        }
        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtFilterBy.Text = "";
            if (cbFilterBy.SelectedIndex != 0)
            {
                txtFilterBy.Visible = true;
                txtFilterBy.Focus();

            }
            else
            {
                txtFilterBy.Visible = false;
            }
            FilterByColumnName = (encbFilterByColumns)cbFilterBy.SelectedIndex;
            _dtLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
            lbRecords.Text = _dtLocalDrivingLicenseApplications.Rows.Count.ToString();
        }
        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtFilterBy.Text))
            {
                if (FilterByColumnName == encbFilterByColumns.LocalDrivingLicenseApplicationID)
                {
                    _dtLocalDrivingLicenseApplications.DefaultView.RowFilter = $"{FilterByColumnName} = {int.Parse(txtFilterBy.Text)}";
                }
                else if (FilterByColumnName == encbFilterByColumns.ClassName)
                {
                    _dtLocalDrivingLicenseApplications.DefaultView.RowFilter = $"{FilterByColumnName} LIKE '%{txtFilterBy.Text}%'";

                }
                else
                {
                    _dtLocalDrivingLicenseApplications.DefaultView.RowFilter = $"{FilterByColumnName} LIKE '{txtFilterBy.Text}%'";
                }

            }
            else
            {
                _dtLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
            }

            lbRecords.Text = _dtLocalDrivingLicenseApplications.Rows.Count.ToString();
        }

        bool _ConfigurecmsLDLApplications()
        {

            int LocalDrivingLicenseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicnseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicnseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                bool IsAttendAtLeastOneTest =LocalDrivingLicenseApplication.IsAttendAtLeastOneTest();
                int PassedTestsCounter = (int)dgvLDLApplications.CurrentRow.Cells[5].Value;
                bool IsLicenseIssued = LocalDrivingLicenseApplication.isLicenseIssued();

                clsTestType.enTestType LastPassedTestTypeID = LocalDrivingLicenseApplication.GetLastPassedTestTypeID();


                editApplicationToolStripMenuItem.Enabled = !IsLicenseIssued && LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New;
               //dont delete the application if there applicant at least attend a test
                deleteApplicationToolStripMenuItem.Enabled = !IsAttendAtLeastOneTest && LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New;
                cancelApplicationToolStripMenuItem.Enabled = LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New;

                sechduleTestToolStripMenuItem.Enabled = LastPassedTestTypeID != clsTestType.enTestType.Street && LocalDrivingLicenseApplication.ApplicationStatus == clsApplication.enApplicationStatus.New;
                if (sechduleTestToolStripMenuItem.Enabled) 
                {
                    sechduleVisionTestToolStripMenuItem.Enabled = LastPassedTestTypeID == clsTestType.enTestType.None;
                    sechduleWrittenTestToolStripMenuItem.Enabled = LastPassedTestTypeID == clsTestType.enTestType.Vision;
                    sechduleStreetTestToolStripMenuItem.Enabled = LastPassedTestTypeID == clsTestType.enTestType.Written;
                }
                issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = !IsLicenseIssued && PassedTestsCounter == 3;
                showLicenseToolStripMenuItem.Enabled = IsLicenseIssued;



                return true;
            }
            else
            {
                MessageBox.Show("This Application is no longer in the system", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;
            }
        }
        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
           e.Cancel= !_ConfigurecmsLDLApplications();
        }


        private void pbAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication AddLDLApplication = new frmAddUpdateLocalDrivingLicenseApplication();
            AddLDLApplication.OnSave += dgvLDLApplicationChanged;
            AddLDLApplication.ShowDialog();
        }
        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication EditLDLApplication = new frmAddUpdateLocalDrivingLicenseApplication((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            EditLDLApplication.OnSave += dgvLDLApplicationChanged;
            EditLDLApplication.ShowDialog();
        }
        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Cancel This Application ? You Will Not Be Able To Use it again", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // if (clsLocalDrivingLicnseApplication.CancelApplication((int)dgvLDLApplications.CurrentRow.Cells[0].Value))

                clsLocalDrivingLicnseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicnseApplication.FindByLocalDrivingLicenseApplicationID((int)dgvLDLApplications.CurrentRow.Cells[0].Value);

                if (LocalDrivingLicenseApplication != null)
                {
                    if (LocalDrivingLicenseApplication.Cancel())
                    {
                        MessageBox.Show("Application Canceled Successfully ", "Canceled", MessageBoxButtons.OK, MessageBoxIcon.Information);

                        _LoadfrmListLDLApplication();

                    }
                    else
                    {
                        MessageBox.Show("Unable To Cancel this Application Try Again ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    }
                }

                else
                {
                    MessageBox.Show("This Application is No Longer in the system ", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);


                }
            }
        }


        private void _SchedualTest(clsTestType.enTestType TestType)
        {
            frmListTestAppointments VisionTest = new frmListTestAppointments((int)dgvLDLApplications.CurrentRow.Cells[0].Value, TestType);
            VisionTest.ShowDialog();
            _LoadfrmListLDLApplication();
        }
        private void sechduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _SchedualTest(clsTestType.enTestType.Vision);
        }

        private void sechduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _SchedualTest(clsTestType.enTestType.Written);

        }

        private void sechduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _SchedualTest(clsTestType.enTestType.Street);

        }

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmIssueDrivingLicenseFirstTime IssueDrivingLicenseApplication = new frmIssueDrivingLicenseFirstTime((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            IssueDrivingLicenseApplication.OnLicesneIssued += dgvLDLApplicationChanged;
            IssueDrivingLicenseApplication.ShowDialog();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicnseApplicationID = (int)dgvLDLApplications.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicnseApplication LocalDrivingLicenseApplication = clsLocalDrivingLicnseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicnseApplicationID);
            if (LocalDrivingLicenseApplication != null)
            {

                int LicenseID = clsLicense.GetLocalLicenseIDResulingFromApplicationID(LocalDrivingLicenseApplication.ApplicationID);
                if (LicenseID != -1)
                {
                    frmShowDrivingLicenseInfo LicenseInfo = new frmShowDrivingLicenseInfo(LicenseID);
                    LicenseInfo.ShowDialog();
                }
                else
                {
                    MessageBox.Show($"There is no Issued Driving License For This Applicaion", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }
            else
            {
                MessageBox.Show($"Local Driving License Application With ID [{LocalDrivingLicnseApplicationID}] Is No Longer In The System", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
           
        }

        private void showPersonLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowLicenseHistory((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
        }

        void ShowLicenseHistory(int LocalDrivingLicenseApplicationID)
        {
            clsLocalDrivingLicnseApplication LocalDrivingLicenseApplication= clsLocalDrivingLicnseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);
            if(LocalDrivingLicenseApplication!=null)
            {

                    frmShowPersonLicenseHistory LicenseHistory = new frmShowPersonLicenseHistory(LocalDrivingLicenseApplication.ApplicantPersonID);
                    LicenseHistory.ShowDialog();

               
            }
            else
            {
                MessageBox.Show($"Local Driver Application With ID [{LocalDrivingLicenseApplicationID}] is no longer in the System", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
           if(MessageBox.Show("Are You Sure You Want To Delete This Application","",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                if (clsLocalDrivingLicnseApplication.Delete((int)dgvLDLApplications.CurrentRow.Cells[0].Value))
                {
                    
                    
                        MessageBox.Show("Application Deleted Successfully", "Delelte", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _LoadfrmListLDLApplication();

                }
                else
                {
                    MessageBox.Show("You Can't Delete This Application,Cuz The Person Already Used It", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }
            }

        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicatinInfo LocalDrivingLicenseApplicationInfo = new frmLocalDrivingLicenseApplicatinInfo((int)dgvLDLApplications.CurrentRow.Cells[0].Value);
            LocalDrivingLicenseApplicationInfo.ShowDialog();
        }

      
        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(FilterByColumnName==encbFilterByColumns.LocalDrivingLicenseApplicationID)
            {
                if (!char.IsDigit(e.KeyChar) &&!char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
        }
    }
}
