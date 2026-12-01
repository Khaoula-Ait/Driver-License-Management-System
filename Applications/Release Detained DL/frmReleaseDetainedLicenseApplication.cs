using DVLD_Business;
using DVLD_Presentation.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.Release_Detain_DLs
{
    public partial class frmReleaseDetainedLicenseApplication : Form
    {
        public event Action<bool> OnLicenseReleased;

        protected virtual void LicenseReleased(bool IsChangeHappen)
        {
            Action<bool> Handel = OnLicenseReleased;
            if (Handel != null)
            {
                Handel(IsChangeHappen);
            }
        }

        int _LicenseID=-1;

        public frmReleaseDetainedLicenseApplication(int LicenseID)
        {
            InitializeComponent();
            _LicenseID = LicenseID;

            ctrlDriverLicenseCardWithFilter1.SearchTo = ctrlDriverLicenseCardWithFilter.enSearchTo.ReleaseLicense;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseFound += _DriverLicenseFound;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseDetained += _DriverLicenseDetained;
            ctrlDriverLicenseCardWithFilter1.LoadDriverLicenseInfo(_LicenseID);
            
           
        }

        public frmReleaseDetainedLicenseApplication()
        {
            InitializeComponent();
            ctrlDriverLicenseCardWithFilter1.SearchTo = ctrlDriverLicenseCardWithFilter.enSearchTo.ReleaseLicense;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseFound += _DriverLicenseFound;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseDetained += _DriverLicenseDetained;
                
        }

        void _DriverLicenseFound(bool isFound,int LicenseID)
        {
            _LicenseID = -1;
            if (!isFound)
            {

                MessageBox.Show($"There is No  Driver License With ID [{LicenseID}] in The system", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lkbShowLicenseInfo.Enabled = false;
                lkbShowLicensesHistory.Enabled = false;
                _RefreshgbReleaseApplicationInfo();


            }
            else
            {
                _DriverLicenseDetained(clsLicense.isLicenseDetainedByLicenseID(LicenseID), LicenseID);
            }
        }
        void _DriverLicenseDetained(bool isDetained, int LicenseID)
        {
            _LicenseID = LicenseID;
            lkbShowLicenseInfo.Enabled = true;
            lkbShowLicensesHistory.Enabled = true;
            if (!isDetained)
            {
                _RefreshgbReleaseApplicationInfo();

                MessageBox.Show($"The Driver License With ID [{LicenseID}] is not Detanied", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                
            }
            else
            {
                
                    _LoadDetainedDriverLicensesInfo();
                btnRelease.Enabled = true;
            }
        }

        void _RefreshgbReleaseApplicationInfo()
        {

            lbDetainID.Text = "????";
            lbDetainDate.Text = "????";
            lbReleaseApplicationFees.Text = clsApplicationType.GetApplicationTypeFee(clsApplicationType.enApplicationType.ReleaseDetainedDrivingLicense).ToString();
            lbReleaseTotalFees.Text = "[$$$$]";
            lbLicenseID.Text = "????";
            lbCreatedByUserID.Text = clsGlobalSettings.CurrentUser.UserName;
            lbFineFees.Text = "[$$$$]";
            lbReleaseApplicationID.Text = "????";
            btnRelease.Enabled = false;

        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void frmReleaseDriverLicense_Load(object sender, EventArgs e)
        {
        }

        private void lkbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmShowPersonLicenseHistory LicensesHistory = new frmShowPersonLicenseHistory(ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            LicensesHistory.ShowDialog();
        }
        private void lkbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDrivingLicenseInfo DrivrLicense = new frmShowDrivingLicenseInfo(ctrlDriverLicenseCardWithFilter1.DriverLicenseID);
            DrivrLicense.ShowDialog();
        }



        void _LoadDetainedDriverLicensesInfo()
        {
            lbDetainID.Text = ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DetainedLicenseInfo.DetainID.ToString();
            lbDetainDate.Text = ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DetainedLicenseInfo.DetainDate.ToShortDateString();
            lbReleaseApplicationFees.Text = clsApplicationType.GetApplicationTypeFee(clsApplicationType.enApplicationType.ReleaseDetainedDrivingLicense).ToString();
            lbReleaseTotalFees.Text = (Convert.ToDecimal(lbReleaseApplicationFees.Text) + ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DetainedLicenseInfo.FineFees).ToString();
            lbLicenseID.Text = ctrlDriverLicenseCardWithFilter1.DriverLicenseID.ToString();
            lbCreatedByUserID.Text = clsGlobalSettings.CurrentUser.UserName;
            lbFineFees.Text = ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DetainedLicenseInfo.FineFees.ToString();

        }




        private void btnRelease_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Release This Driver License??", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Question)==DialogResult.Yes)
            {
                int ApplicationID = -1;
                bool _IsReleased = ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.ReleaseLicense(clsGlobalSettings.CurrentUser.UserID, ref ApplicationID);
                if(_IsReleased)
                {
                    lbReleaseApplicationID.Text = ApplicationID.ToString();
                    btnRelease.Enabled = false;
                    lkbShowLicenseInfo.Enabled = true;
                    LicenseReleased(true);
                    MessageBox.Show($"The License With ID [{_LicenseID}] Is Released", "Released", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show($"Unable To Release License With ID [{_LicenseID}]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

            }
            
        }

        private void ctrlDriverLicenseCardWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
