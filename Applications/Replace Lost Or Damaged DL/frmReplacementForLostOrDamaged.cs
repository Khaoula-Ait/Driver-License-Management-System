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

namespace DVLD_Presentation
{
    public partial class frmReplacementForLostOrDamaged : Form
    {
        int _OldDriverLicenseID = -1;
        int _NewDriverLicenseID = -1;

        enum enReplaceFor { Lost=clsApplicationType.enApplicationType.ReplaceLostDrivingLicense,Damaged=clsApplicationType.enApplicationType.ReplaceDamagedDrivingLicense}
        enReplaceFor ReplacementFor=enReplaceFor.Lost;
        public frmReplacementForLostOrDamaged()
        {
            InitializeComponent();
            ctrlDriverLicenseCardWithFilter1.SearchTo = ctrlDriverLicenseCardWithFilter.enSearchTo.ReplaceLicense;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseFound += _DriverLicenseFound;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseActive += _DriverLicenseActive;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseExpired += _DriverLicenseExpired;

        }

        private clsLicense.enIssueReason _GetIssueReason()
        {
            return rbDamaged.Checked ? clsLicense.enIssueReason.ReplacementForDamaged : clsLicense.enIssueReason.ReplacementForLost;
        }



        void _DriverLicenseFound(bool isFound,int OldLocalDriverLicenseID)
        {
            if(!isFound)
            {
                _OldDriverLicenseID = -1;
                _NewDriverLicenseID = -1;
                lkbShowLicenseInfo.Enabled = false;
                lkbShowLicensesHistory.Enabled = false;
                btnReplace.Enabled = false;

                _RefreshgbApplicationInfoForReplacment();
                MessageBox.Show($"The Driver License With ID [ {OldLocalDriverLicenseID} ] Does Not Exist", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                _DriverLicenseActive(clsLicense.isLicenseActiveByLicenseID(OldLocalDriverLicenseID), OldLocalDriverLicenseID);
            }
        }


        void _DriverLicenseActive(bool isActive, int OldLocalDriverLicenseID)
        {
            if (!isActive)
            {
                _OldDriverLicenseID = OldLocalDriverLicenseID;
                _NewDriverLicenseID = -1;
                lkbShowLicenseInfo.Enabled = false;
                lkbShowLicensesHistory.Enabled = true ;
                btnReplace.Enabled = false;
                lbOldLicenseID.Text = _OldDriverLicenseID.ToString();
                _RefreshgbApplicationInfoForReplacment();
                MessageBox.Show($"You Can't Replace The Driver License With ID [ {OldLocalDriverLicenseID} ] Becuase It Is no Longer Active Contact The Administration", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

            }
            else
            {
                _DriverLicenseExpired(clsLicense.isLicenseExpiredByLicenseID(OldLocalDriverLicenseID), OldLocalDriverLicenseID);
            }
        }
        void _DriverLicenseExpired(bool isExpired, int OldLicenseID)
        {
            _OldDriverLicenseID = OldLicenseID;
            _NewDriverLicenseID = -1;
            lkbShowLicenseInfo.Enabled = true;
            lkbShowLicensesHistory.Enabled = true;
           
            if (isExpired)
            {
                _RefreshgbApplicationInfoForReplacment();
                lbOldLicenseID.Text = OldLicenseID.ToString();
                btnReplace.Enabled = false;
                MessageBox.Show($"You Can't Replace The Driver License With ID [ {OldLicenseID} ] Becuase It Is Expired You Have To Renew It Instead", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            

            }
            else
            {
                
                lbOldLicenseID.Text = OldLicenseID.ToString();
                btnReplace.Enabled = true;
               
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmReplacementForLostOrDamaged_Load(object sender, EventArgs e)
        {
            _Loadfrm();
        }

        
        void _SpecifyfrmText()
        {
            this.Text = $"Replacement For {ReplacementFor} License";
        }
        void _SpecifyfrmTitle()
        {
            lbTitle.Text = $"Replacement For {ReplacementFor} License";
        }
        void _SpecifylbApplicationFee()
        {
            lbFees.Text = clsApplicationType.GetApplicationTypeFee((clsApplicationType.enApplicationType)ReplacementFor).ToString();

        }
        void _Loadfrm()
        {
            rbLost.Checked = true;
            _RefreshgbApplicationInfoForReplacment();
        }


        private void _rdCheckChange(object sender, EventArgs e)
        {
            ReplacementFor = rbLost.Checked ?enReplaceFor.Lost:enReplaceFor.Damaged;
            _SpecifyfrmText();
            _SpecifyfrmTitle();
            _SpecifylbApplicationFee();
        }


        private void _RefreshgbApplicationInfoForReplacment()
        {
            lbReplacementILApplicationID.Text = "????";
            lbApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
            //fees will be specifyed with rb change
            lbReplacedLicenseID.Text = "????";
            lbOldLicenseID.Text = "????";
            lbCreatedByUserID.Text = clsGlobalSettings.CurrentUser.UserName;

        }

       


         private void btnReplace_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Replace This Driver License\n You Will Be Able To Use Again??", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clsLicense ReplacementLicense = ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.Replace(_GetIssueReason(), clsGlobalSettings.CurrentUser.UserID);

              if(ReplacementLicense!=null)
                {
                    _NewDriverLicenseID = ReplacementLicense.LicenseID;
                    lbReplacedLicenseID.Text = ReplacementLicense.LicenseID.ToString();
                    lbReplacementApplicationID.Text = ReplacementLicense.ApplicationID.ToString();
                    btnReplace.Enabled = false;
                    gbReplacementFor.Enabled = false;
                    ctrlDriverLicenseCardWithFilter1.FilterByEnabled = false;
                    MessageBox.Show($"License Replaced Successfully \nNew License ID [{ReplacementLicense.LicenseID}]", "Replaced", MessageBoxButtons.OK, MessageBoxIcon.Information);


                }
                else
                {
                    MessageBox.Show("Unable To Save This Application", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ctrlDriverLicenseCardWithFilter1_Load(object sender, EventArgs e)
        {

        }

        private void lkbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowDrivingLicenseInfo frmShowDriverLicense = null;
            if (_NewDriverLicenseID != -1)
            {
                frmShowDriverLicense = new frmShowDrivingLicenseInfo(_NewDriverLicenseID);
            }
            else
                frmShowDriverLicense = new frmShowDrivingLicenseInfo(ctrlDriverLicenseCardWithFilter1.DriverLicenseID);
            
            frmShowDriverLicense.ShowDialog();
        }

        private void lkbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frmLicenseHistory = new frmShowPersonLicenseHistory(ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DriverID);
            frmLicenseHistory.ShowDialog();
        }
    }
}
