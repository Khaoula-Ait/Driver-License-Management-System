using DVLD_Business;
using DVLD_Presentation.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation
{
    public partial class ctrlAddUpdateLocalDrivingLicenseApplication : UserControl
    {
        int _LocalDrivingLicenseApplicationID = -1;
        int _PersonID = -1;
        clsLocalDrivingLicnseApplication _LocalDrivingLicenseApplication;
        enum enMode { AddNew,Update}
        enMode Mode;
        public event Action<bool> OnSave;

        protected virtual void Saved(bool isSaved)
        {
            Action<bool> Handel = OnSave;
            if(Handel!=null)
            {
                Handel(isSaved);
            }
        }


        public event Action OnClose;

        protected virtual void frmClose()
        {
            Action Handel = OnClose;
            if (Handel != null)
            {
                Handel();
            }
        }

        public ctrlAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            ctrlPersonCardWithFilter1.OnLoadPerson += _PersonLoaded;
        }

        void _LoadcbClassNames()
        {
            List<string> ClassesNames = clsLicenseClass.GetAllClassesNames();
        foreach(string ClassName in ClassesNames)
            {
                cbLicenseClasses.Items.Add(ClassName);
            }
           
        }

        public void LoadLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            Mode = _LocalDrivingLicenseApplicationID == -1 ? enMode.AddNew :  enMode.Update;
            ResetLocalDrivingLicenseApplication();
            if (Mode == enMode.Update)
                _LoadData();

        }

        public void ResetLocalDrivingLicenseApplication()
        {
            _LoadcbClassNames();
            cbLicenseClasses.SelectedIndex = 2;

            _LocalDrivingLicenseApplication = new clsLocalDrivingLicnseApplication();
           
            ctrlPersonCardWithFilter1.ResetPersonInfo();

            ctrlPersonCardWithFilter1.FocusFilter();

            lbLDApplicationID.Text = "????";
            lbApplicationDate.Text = DateTime.Now.ToShortDateString();
            lbApplicationFees.Text = clsApplicationType.GetApplicationTypeFee(clsApplicationType.enApplicationType.NewLocalDrivingLicense).ToString();
            lbApplicationCreatedBy.Text = clsGlobalSettings.CurrentUser.UserName;
        }


        private void _LoadData()
        {
            _LocalDrivingLicenseApplication = clsLocalDrivingLicnseApplication.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);
            if (_LocalDrivingLicenseApplication != null)
            {
                ctrlPersonCardWithFilter1.LoadPersonInfo(_LocalDrivingLicenseApplication.ApplicantPersonID);
                lbLDApplicationID.Text = _LocalDrivingLicenseApplicationID.ToString();
                lbApplicationDate.Text = _LocalDrivingLicenseApplication.CreationDate.ToShortDateString();
                cbLicenseClasses.SelectedIndex = _LocalDrivingLicenseApplication.LicenseClassID - 1;
                lbApplicationFees.Text = _LocalDrivingLicenseApplication.PaidFees.ToString();
                lbApplicationCreatedBy.Text = _LocalDrivingLicenseApplication.CreatedByUserInfo.UserName;
            }
            else
            {
                MessageBox.Show("This Local Driving License Is No Longer In The System", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                frmClose();
            }
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            int LicenseClassID = clsLicenseClass.Find(cbLicenseClasses.Text).LicenseClassID;

            int MinimumAllowedAgeForChosenLicenseClass = clsLicenseClass.GetLicenseClassMinimumAllowedAge(LicenseClassID);
            _LocalDrivingLicenseApplication.ApplicantPersonID = _PersonID;
            int ApplicantAgeInYears = clsUtil.CalculateAgeInYears(_LocalDrivingLicenseApplication.ApplicantPersonInfo.DateOfBirth);


            if (ApplicantAgeInYears<MinimumAllowedAgeForChosenLicenseClass)
            {
                MessageBox.Show(
                        $"You Are Not Allowed To Apply For License Of {cbLicenseClasses.Text} \n"+
                        $"Because Your Age {ApplicantAgeInYears}\n"+
                        $"Is Less Then The Minimum Alllowed Age For This License Class\n"+
                        $"Which is {MinimumAllowedAgeForChosenLicenseClass}",
                        "Age Not Allowed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                               );
                return;

            }
            else {
                switch (Mode)
                {
                    case enMode.AddNew:
                        {

                            int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(_PersonID, clsApplicationType.enApplicationType.NewLocalDrivingLicense, LicenseClassID);
                            if (ActiveApplicationID != -1)
                            {
                                MessageBox.Show($"Choose Another License Class ,The Selected Person Already Have an Active Application \nFor License Class : {cbLicenseClasses.Text}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            int ActiveLicenseID = clsLicense.GetLicenseIDForPersonIDAndLicenseClass(_PersonID, LicenseClassID);
                            if (ActiveLicenseID != -1)
                            {
                                MessageBox.Show($"The Person Already Have  A Driver License Of {cbLicenseClasses.Text} With ID= {ActiveLicenseID} With The Same Applied Driving Class,Choose A Different Driving Class", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            _LocalDrivingLicenseApplication.ApplicantPersonID = _PersonID;
                            _LocalDrivingLicenseApplication.ApplicationTypeID = (int)clsApplicationType.enApplicationType.NewLocalDrivingLicense;
                            _LocalDrivingLicenseApplication.CreatedByUserID = clsGlobalSettings.CurrentUser.UserID;
                            _LocalDrivingLicenseApplication.CreationDate = DateTime.Now;
                            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;
                            _LocalDrivingLicenseApplication.PaidFees = clsApplicationType.GetApplicationTypeFee(clsApplicationType.enApplicationType.NewLocalDrivingLicense);
                            _LocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;
                            _LocalDrivingLicenseApplication.ApplicationStatus = clsApplication.enApplicationStatus.New;

                            if (_LocalDrivingLicenseApplication.Save())
                            {
                                Mode = enMode.Update;
                                Saved(true);
                            }
                            else
                            {
                                Saved(false);

                            }
                            break;

                        }

                    case enMode.Update:
                        {
                            if (_LocalDrivingLicenseApplication.LicenseClassID != LicenseClassID)
                            {
                                int ActiveApplicationID = clsApplication.GetActiveApplicationIDForLicenseClass(_PersonID, clsApplicationType.enApplicationType.NewLocalDrivingLicense, LicenseClassID);
                                if (ActiveApplicationID != -1)
                                {
                                    MessageBox.Show($"Choose Another License Class ,The Selected Person Already Have an Active Application For the Selected Class With ID={ActiveApplicationID}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                    return;
                                }
                            }
                            int ActiveLicenseID = clsLicense.GetLicenseIDForPersonIDAndLicenseClass(_PersonID, LicenseClassID);
                            if (ActiveLicenseID != -1)
                            {
                                MessageBox.Show($"The Person Already Have  A Driver License Of {cbLicenseClasses.Text} With ID= {ActiveLicenseID} With The Same Applied Driving Class,Choose A Different Driving Class", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            _LocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;

                            if (_LocalDrivingLicenseApplication.Save())
                            {
                                Saved(true);
                            }
                            else
                            {
                                Saved(false);

                            }

                            break;
                        }
                } 
            }
        }

        private void tcAddNewLDLApplication_Selecting(object sender, TabControlCancelEventArgs e)
        {
            if (!btnNext.Enabled)
                e.Cancel = true; 
        }

        void _PersonLoaded(int PersonID)
        {
            _PersonID = PersonID;
            btnSave.Enabled = btnNext.Enabled = PersonID != -1; 
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tcAddNewLDLApplication.SelectedIndex = 1;
        }       
        private void btnClose_Click(object sender, EventArgs e)
        {
            frmClose();
        }

        private void tabPage2_Click(object sender, EventArgs e)
        {

        }
    }
}
