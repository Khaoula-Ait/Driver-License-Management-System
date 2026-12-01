using DVLD_Business;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.Applications

{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        int _LocalDrivingLicenseApplicationID = -1;
        enum enMode { AddNew=1,Update=2};
        enMode Mode = enMode.AddNew;

        public event Action<bool> OnSave;
        protected virtual void Saved(bool isSaved)
        {
            Action<bool> Handel = OnSave;
            if(Handel!=null)
            {
                Handel(isSaved);
            }
        }

        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            Mode =  enMode.AddNew;
            ctrlAddNewLocalDrivingLicenseApplication1.OnSave += StateIsSaved;
            ctrlAddNewLocalDrivingLicenseApplication1.OnClose += this.Close;
        }


        public frmAddUpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            if (LocalDrivingLicenseApplicationID != -1)
            {
                _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
                Mode = enMode.Update;
            }
            ctrlAddNewLocalDrivingLicenseApplication1.OnSave += StateIsSaved;
            ctrlAddNewLocalDrivingLicenseApplication1.OnClose += this.Close;
        }

        private void frmAddEditLDLApplication_Load(object sender, EventArgs e)
        {
            _Loadfrm();
        }

        void _SpecifyfrmTitle()
        {
            if(Mode==enMode.AddNew)
            {
                lbAddEditTitl.Text = "Add Local Driving License Application";
                this.Text = "Add Local Driving License Application";

            }
            else
            {
                lbAddEditTitl.Text = "Update Local Driving License Application";
                this.Text = "Update Local Driving License Application";
            }
        }

        void _Loadfrm()
        {
            _SpecifyfrmTitle();
            ctrlAddNewLocalDrivingLicenseApplication1.LoadLocalDrivingLicenseApplication(_LocalDrivingLicenseApplicationID);
        }

        void StateIsSaved(bool isSaved)
        {
            if(isSaved)
            {
                Mode = enMode.Update;
                _SpecifyfrmTitle();
                MessageBox.Show("Saved Seccussfully", "Save", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Saved(true);
            }
            else
            {
                MessageBox.Show("Unable To Save  Seccussfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ctrlAddNewLocalDrivingLicenseApplication1_Load(object sender, EventArgs e)
        {

        }
    }
}
