using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation
{
    public partial class ctrlLocalDrivingLicenseApplicationInfo : UserControl
    {
        clsLocalDrivingLicnseApplication _LocalDrivingLicesneApplication = null;
        public ctrlLocalDrivingLicenseApplicationInfo()
        {
            InitializeComponent();
        }

      
        public  void LoadLocalDrivingLicenseApplicaionInfoByLocalDrivingLicenseApplicationID(int LocalDrivingLicenseApplicationID)
        {
            _LocalDrivingLicesneApplication = clsLocalDrivingLicnseApplication.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            if(_LocalDrivingLicesneApplication!=null)
            {
                _LoadDrivingLicenseApplicationInfoCard();
            }
            else
            {
                MessageBox.Show("This Application is No Longer In The System", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                RefreshDrivingLicenseApplicationInfoCard();

            }

        }

        public void LoadLocalDrivingLicenseApplicaionInfoByApplicationID(int ApplicationID)
        {
       
            _LocalDrivingLicesneApplication = clsLocalDrivingLicnseApplication.FindByApplicationID(ApplicationID);

            if (_LocalDrivingLicesneApplication != null)
            {
                _LoadDrivingLicenseApplicationInfoCard();
            }
            else
            {
                RefreshDrivingLicenseApplicationInfoCard();
                MessageBox.Show("This Application is No Longer In The System", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void _LoadDrivingLicenseApplicationInfoCard()
        {

            lbLDLAppID.Text =_LocalDrivingLicesneApplication.LocalDrivingLicenseApplicationID.ToString();
            lbApplicantFullName.Text = _LocalDrivingLicesneApplication.ApplicantFullName;
            lbLicenseClassName.Text = _LocalDrivingLicesneApplication.LicenseClassInfo.ClassName;
            lbPassedTests.Text = $"{_LocalDrivingLicesneApplication.GetPassedTestCount().ToString()}/3";
            lbApplicationID.Text = _LocalDrivingLicesneApplication.ApplicationID.ToString();
            lbApplicationStatus.Text = _LocalDrivingLicesneApplication.StatusText;
            lbApplicationPaidFees.Text = _LocalDrivingLicesneApplication.PaidFees.ToString();
            lbApplicationType.Text = clsApplicationType.Find(_LocalDrivingLicesneApplication.ApplicationTypeID).ApplicationTitle;
            lbApplicationCreationDate.Text = _LocalDrivingLicesneApplication.CreationDate.ToString();
            lbApplicationLastStatusDate.Text = _LocalDrivingLicesneApplication.LastStatusDate.ToString();
            lbUserName.Text = _LocalDrivingLicesneApplication.CreatedByUserInfo.UserName;
            lbViewPersonInfo.Enabled = true;
            lbShowLicenseInfo.Enabled = clsLicense.IsLicenseExistByApplicationID(_LocalDrivingLicesneApplication.ApplicationID);
            
        }


        public  void RefreshDrivingLicenseApplicationInfoCard()
        {
            lbShowLicenseInfo.Enabled = false;
            lbViewPersonInfo.Enabled = false;
            lbLDLAppID.Text = "[????]";
            lbLicenseClassName.Text = "[????]";
            lbPassedTests.Text = "0/3";
            lbApplicationID.Text = "[????]";
            lbApplicationStatus.Text = "[????]";
            lbApplicationPaidFees.Text = "[????]";
            lbApplicationType.Text = "[????]";
            lbApplicantFullName.Text = "[????]";
            lbApplicationCreationDate.Text = "[????]";
            lbApplicationLastStatusDate.Text = "[????]";
            lbUserName.Text = "[????]";

        }


        private void lbViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonInfo PersonCard = new frmShowPersonInfo(_LocalDrivingLicesneApplication.ApplicantPersonID);
            PersonCard.ShowDialog();
        }

    }
}
