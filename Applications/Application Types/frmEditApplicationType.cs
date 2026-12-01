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

namespace DVLD_Presentation.Applications
{
    public partial class frmEditApplicationType : Form
    {
        int _ApplicationTypeID = -1;
        clsApplicationType _ApplicationType = null;

        public event Action<bool> OnSave;
        protected virtual void  IsSavedSeccussfull(bool isSave)
        {
            Action<bool> Handel = OnSave;
            if (Handel != null)
            {
                Handel(isSave);
            }

        }
        public frmEditApplicationType(int ApplicationTypeID)
        {
            InitializeComponent();
            _ApplicationTypeID = ApplicationTypeID;
        }


        void _LoadApplicationTyp()
        {
            _ApplicationType = clsApplicationType.Find(_ApplicationTypeID);
            if(_ApplicationType!=null)
            {
                lbTestTypeID.Text = _ApplicationType.ApplicationTypeID.ToString();
                txtApplicationTypeTitle.Text = _ApplicationType.ApplicationTitle;
                txtApplicationTypeFee.Text = _ApplicationType.ApplicationFee.ToString();

            }
            else
            {
                MessageBox.Show("This Application Type is no longer in the system", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some Fields Are Not Valid , Put The Mouse Over The Icon(s) To See The Errors", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _ApplicationType.ApplicationTitle = txtApplicationTypeTitle.Text.Trim() ;
            _ApplicationType.ApplicationFee = decimal.Parse(txtApplicationTypeFee.Text);

            if(_ApplicationType.Save())
            {
                IsSavedSeccussfull(true);
            }
            else
            {
                IsSavedSeccussfull(false);

            }
          
        }

        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            _LoadApplicationTyp();
        }



        private void txtApplicationTypeFee_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == '.' && txtApplicationTypeFee.Text.Contains("."))
            { e.Handled = true; return; }
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar) )
                e.Handled =true;
            

        }

        private void txtApplicationTypeTitle_Validating(object sender, CancelEventArgs e)
        {
           
            if (string.IsNullOrEmpty(txtApplicationTypeTitle.Text.Trim()))
            {

                e.Cancel = true;
                errorProvider1.SetError(txtApplicationTypeTitle, " Appication Type Title Can't Be Empty");
            }
            else
            {
                e.Cancel = false;
                errorProvider1.SetError(txtApplicationTypeTitle, "");
            }
        }

        private void txtApplicationTypeFee_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtApplicationTypeFee.Text.Trim()))
            {

                e.Cancel = true;
                errorProvider1.SetError(txtApplicationTypeFee, " Appication Type Fee Can't Be Empty");
            }
            else
            {
                if (!clsValidation.ValidateNumber(txtApplicationTypeFee.Text))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtApplicationTypeFee, "Invalide Number");
                }
                else
                {
                    e.Cancel = false;
                    errorProvider1.SetError(txtApplicationTypeFee, "");
                }
            }

        }
    }
}
