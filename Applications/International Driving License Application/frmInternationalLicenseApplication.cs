using DVLD_Business;
using DVLD_Presentation.Global_Classes;
using System;
using System.Windows.Forms;

namespace DVLD_Presentation.International_Driver_License
{
    public partial class frmInternationalLicenseApplication : Form
    {

        public event Action<bool> OnNewInternationalAdded;

        protected virtual void NewInternationalLicenseAdded(bool isSaved)
        {
            Action<bool> Handel = OnNewInternationalAdded;
            if (Handel != null)
            {
                Handel(isSaved);
            }
        }

        int _InternationDriverLicenseID = -1;
        int _LocalDriverLicenseID = -1;
        public frmInternationalLicenseApplication()
        {
            InitializeComponent();

            ctrlDriverLicenseCardWithFilter1.SearchTo = ctrlDriverLicenseCardWithFilter.enSearchTo.IssueNewInternationalLicense;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseOfClass3 += _DriverLicenseOfClass3;
            ctrlDriverLicenseCardWithFilter1.OnDriverLicenseActive += _DriverLicenseActive;

        }



        void _DriverLicenseOfClass3(bool isClass3, int LocalDriverLicenseID)
        {
            if (!isClass3)
            {
                MessageBox.Show($"The Driver License With ID [ {LocalDriverLicenseID} ]  Is Not Of Class 3", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lkbShowLicensesHistory.Enabled = false;
                lkbShowLicenseInfo.Enabled = false;
                btnIssue.Enabled = false;
            }
            else
            {
                _DriverLicenseActive(clsLicense.isLicenseActiveByLicenseID(LocalDriverLicenseID), LocalDriverLicenseID);

            }

        }

        void _DriverLicenseActive(bool isActive, int LocalDriverLicenseID)
        {
            if (isActive)
            {
                _LocalDriverLicenseID = LocalDriverLicenseID;
                lbLocalLicenseID.Text = _LocalDriverLicenseID.ToString();
                lkbShowLicensesHistory.Enabled = true;

                int InternationalLicenseID = clsInternationalLicense.isDriverAlreadyHaveAnActiveInternationalDriverLicense(ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DriverID);

                if (InternationalLicenseID != -1)
                {
                    if (MessageBox.Show($"The Person Already Have An Active International Driver License With ID [{InternationalLicenseID}] Do You Want To Deactivate It and Create New One?", "Error", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.No)
                    {
                        _InternationDriverLicenseID = InternationalLicenseID;
                        lbInternationalLLicenseID.Text = InternationalLicenseID.ToString();
                        lkbShowLicenseInfo.Enabled = true;
                        btnIssue.Enabled = false;
                        return;
                    }
                    else
                    {

                        lkbShowLicenseInfo.Enabled = false;
                        btnIssue.Enabled = true;
                    }
                }
                else
                {
                    lkbShowLicenseInfo.Enabled = false;//cuz im gonna genrate an interDL :)
                    btnIssue.Enabled = true;
                }

            }
            else
            {

                MessageBox.Show($"The Driver License Of Class 3 With ID [ {LocalDriverLicenseID} ] Is No Longer Active Contact The Administration", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lkbShowLicenseInfo.Enabled = true;
                btnIssue.Enabled = false;

            }
        }


        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }


        void _RefresggbApplicationInfo()
        {
            lbInternationalLicenseApplicationID.Text = "????";
            lbApplicationDate.Text = clsFormat.DateToShort(DateTime.Now);
            lbIssueDate.Text = clsFormat.DateToShort(DateTime.Now);
            lbFees.Text = clsApplicationType.GetApplicationTypeFee(clsApplicationType.enApplicationType.NewInternationaDrivingLicense).ToString();
            lbInternationalLLicenseID.Text = "????";
            lbLocalLicenseID.Text = "????";
            lbExpirationDate.Text = DateTime.Now.AddYears(2).ToShortDateString();
            lbCreatedByUserID.Text = clsGlobalSettings.CurrentUser.UserName;
        }



        private void frmInternationalDriverLicenseApplication_Load(object sender, EventArgs e)
        {
            _RefresggbApplicationInfo();
        }

   
        private void btnIssue_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are You Sure You Want To Add This International Driver License??", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                clsInternationalLicense NewInternationalLicense = clsInternationalLicense.IssueNewInerntionalLicense(_LocalDriverLicenseID, ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DriverID,
                    ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID,
                    clsGlobalSettings.CurrentUser.UserID);

                if (NewInternationalLicense != null)
                {
                    _InternationDriverLicenseID = NewInternationalLicense.InternationalLicenseID;
                    lkbShowLicenseInfo.Enabled = true;
                    btnIssue.Enabled = false;
                    ctrlDriverLicenseCardWithFilter1.FilterByEnabled = false;
                    lbInternationalLicenseApplicationID.Text = NewInternationalLicense.ApplicationID.ToString();
                    lbInternationalLLicenseID.Text = NewInternationalLicense.InternationalLicenseID.ToString();
                    lbExpirationDate.Text = clsFormat.DateToShort(NewInternationalLicense.ExpirationDate);
                    NewInternationalLicenseAdded(true);
                    MessageBox.Show($"International License Added Successfully With ID [{NewInternationalLicense.InternationalLicenseID}]", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);



                }
                else
                {
                    MessageBox.Show("Unable To Save This Application Try Again", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                }

            }
        }

        private void lkbShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {

            frmShowPersonLicenseHistory LicensesHistory = new frmShowPersonLicenseHistory(ctrlDriverLicenseCardWithFilter1.SelectedLicenseInfo.DriverID);
            LicensesHistory.ShowDialog();

        }

        private void lkbShowLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
          
            if (_InternationDriverLicenseID != -1)
            {
                frmShowInternationalDriverLicense InterDL= new frmShowInternationalDriverLicense(_InternationDriverLicenseID);
                InterDL.ShowDialog();


            }
            
        }
    }
}
