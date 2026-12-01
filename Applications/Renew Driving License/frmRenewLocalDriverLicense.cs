using DVLD_Business;
using DVLD_Presentation.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation
{
    public partial class frmRenewLocalDriverLicense : Form
    {
        int _NewLicenseID = -1;
        int _OldLicenseID = -1;


       
        public frmRenewLocalDriverLicense()
        {
            InitializeComponent();
            ctrlDriverLicenseCardWithFilter1.SearchTo = ctrlDriverLicenseCardWithFilter.enSearchTo.RenewLocalLicense;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseFound += _DriverLicenseFound;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseExpired += _DriverLicenseExpired;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseActive += _DriverLicenseActive;
        }
        void _DriverLicenseFound(bool isFound,int LocalDriverLicenseID)
        {

            //No Found 
            if(!isFound)
            {
                MessageBox.Show($"There Is No Driver License With ID [ {LocalDriverLicenseID} ]", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                lkbShowLicenseInfo.Enabled = false;
                lkbShowLicensesHistory.Enabled = false;
                lbOldLicenseID.Text = "????";
                _RefreshApplicationInfo();
              
            }
            else
            {
                _DriverLicenseExpired(clsLicense.isLicenseExpiredByLicenseID(LocalDriverLicenseID), LocalDriverLicenseID);
            }
        }

        void _DriverLicenseExpired(bool isExpired,int LocalDriverLicenseID)
        {
            if (!isExpired)
            {
                MessageBox.Show($"This Driver License is not Expired Yet", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _OldLicenseID = LocalDriverLicenseID;
                _NewLicenseID = -1;
                btnRenew.Enabled = false;
                lkbShowLicensesHistory.Enabled = true;
                lkbShowLicenseInfo.Enabled = true;
                lbOldLicenseID.Text = _OldLicenseID.ToString() ;
                _RefreshApplicationInfo();
            }
            else
            {

                _DriverLicenseActive(clsLicense.isLicenseActiveByLicenseID(LocalDriverLicenseID), LocalDriverLicenseID);

            }
        }


        void _DriverLicenseActive(bool isActive,int LicenseID)
        {
            _OldLicenseID = LicenseID;
            _NewLicenseID = -1;
            lkbShowLicensesHistory.Enabled = true;
            lkbShowLicenseInfo.Enabled = true ;
            if (isActive)
            {
                btnRenew.Enabled = true;
                _LoadApplicationInfoOfFoundLicense();
                
            }
            else
            {
                MessageBox.Show($"The Driver License  With ID [ {LicenseID} ] Is No Longer Active \nContact The Administration To Knoe The Reason", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRenew.Enabled = false;
                _RefreshApplicationInfo();
             
            }
        }

    
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
                
        }

        private void frmRenewLocalDriverLicense_Load(object sender, EventArgs e)
        {
            ctrlDriverLicenseCardWithFilter1.txtLicenseIDFocus();
            _RefreshApplicationInfo();
        }

        void _LoadApplicationInfoOfFoundLicense()
        {
            lbLicenseFee.Text = ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.LicenseClassInfo.ClassFee.ToString();
            lbExpirationDate.Text = DateTime.Now.AddYears(ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.LicenseClassInfo.DefaultValidityLength).ToString();
            lbOldLicenseID.Text = ctrlDriverLicenseCardWithFilter1.DriverLicenseID.ToString();
            lbTotalFees.Text = (Convert.ToDecimal(lbApplicationFees.Text) + Convert.ToDecimal(lbLicenseFee.Text)).ToString();
        }
        void _RefreshApplicationInfo()
        {
            lbRenewLocalDLApplicationID.Text = "????";
            lbApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
            lbIssueDate.Text = clsFormat.DateToShort(DateTime.Now);
            lbApplicationFees.Text = clsApplicationType.GetApplicationTypeFee(clsApplicationType.enApplicationType.RenewDrivingLicense).ToString();
            lbLicenseFee.Text = "$$$$";
            txtNotes.Text = "";
            lbRenewdLicenseID.Text = "????";
            lbOldLicenseID.Text = "????";
            lbExpirationDate.Text = "????";
            lbCreatedByUserID.Text = clsGlobalSettings.CurrentUser.UserName;
            lbTotalFees.Text = "$$$$";
        }

        private void lkbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory LicensesHistory = new frmShowPersonLicenseHistory(ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DriverID);
            LicensesHistory.ShowDialog();
        }

        private void lkbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDrivingLicenseInfo DriverLicense = null;
            if (_NewLicenseID!=-1)
            {
                DriverLicense = new frmShowDrivingLicenseInfo(_NewLicenseID);
            }
            else
            {
                DriverLicense = new frmShowDrivingLicenseInfo(_OldLicenseID);
            }
            DriverLicense.ShowDialog();
        }


     
        private void btnRenew_Click( object sender, EventArgs e)
        {
            if(MessageBox.Show("Are You Sure You Want To Renew This Driver License","",MessageBoxButtons.YesNo,MessageBoxIcon.Question)==DialogResult.Yes)
            {
                clsLicense NewLicense= ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.RenewLicense(clsGlobalSettings.CurrentUser.UserID, txtNotes.Text);
                if(NewLicense!=null)
                {
                    _NewLicenseID = NewLicense.LicenseID;
                    lbRenewdLicenseID.Text = NewLicense.LicenseID.ToString();
                    lbRenewLocalDLApplicationID.Text = NewLicense.ApplicationID.ToString();
                    btnRenew.Enabled = false;
                    MessageBox.Show($"License Renewed Successfully New ID [ {NewLicense.LicenseID} ]", "Renewd", MessageBoxButtons.OK, MessageBoxIcon.Information);
                   
                }
                else
                {
                    MessageBox.Show("Unable To Renew This License", "Renewd", MessageBoxButtons.OK, MessageBoxIcon.Information);

                }

            }
        }

        private void ctrlDriverLicenseCardWithFilter1_Load(object sender, EventArgs e)
        {

        }
    }
}
