using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD_Presentation.Applications.Local_Driving_License_Application
{
    public partial class frmLocalDrivingLicenseApplicatinInfo : Form
    {

        int _LocalDrivingLicenseApplicationID = -1;

        public frmLocalDrivingLicenseApplicatinInfo(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        }

   

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLocalDrivingLicenseApplicatinInfo_Load(object sender, EventArgs e)
        {
            ctrlLocalDrivingLicenseApplicationInfo1.LoadLocalDrivingLicenseApplicaionInfoByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);

        }

    }
}
