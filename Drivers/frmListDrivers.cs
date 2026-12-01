using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD_Business;
using DVLD_Presentation.Util;

namespace DVLD_Presentation
{
    public partial class frmListDrivers : Form
    {


        DataTable _dtDrivers;
        enum enFilterByColumnName { None=0,DriverID=1,PersonID=2,NationalNo=3,FullName=4,NumberOfActiveLicenses=5}

        enFilterByColumnName _FilterByColumnName = enFilterByColumnName.None;

        public frmListDrivers()
        {
            InitializeComponent();
        }


      

        private void frmDrivers_Load(object sender, EventArgs e)
        {
            _FillcbFilterBy();
            _FilldgvDrivers();
        }


        void _FillcbFilterBy()
        {
            cbFilterBy.Items.Add("None");
            cbFilterBy.Items.Add("Driver ID");
            cbFilterBy.Items.Add("Person ID");
            cbFilterBy.Items.Add("National No");
            cbFilterBy.Items.Add("Full Name");
            cbFilterBy.Items.Add("Active Licenses");

        }

        void _AssingColumnNames()
        {
            dgvDrivers.Columns[0].HeaderText = "Driver ID";
            dgvDrivers.Columns[0].Width = 100;

            dgvDrivers.Columns[1].HeaderText = "Person ID";
            dgvDrivers.Columns[1].Width = 100;
            
            dgvDrivers.Columns[2].HeaderText = "National No";
            dgvDrivers.Columns[2].Width = 120;
            
            dgvDrivers.Columns[3].HeaderText = "Full Name";
            dgvDrivers.Columns[3].Width = 300;
            
            dgvDrivers.Columns[4].HeaderText = "Date";
            dgvDrivers.Columns[4].Width = 150;
            
            dgvDrivers.Columns[5].HeaderText = "Active Licenses";
            dgvDrivers.Columns[5].Width = 150;

        }
        void _FilldgvDrivers()
        {
            _dtDrivers = clsDriver.GetAllDrivers();
            dgvDrivers.DataSource = _dtDrivers;
            lbRecordsNum.Text = dgvDrivers.Rows.Count.ToString();

            if(dgvDrivers.Rows.Count>0)
            {
                _AssingColumnNames();
            }
            cbFilterBy.SelectedIndex = 0; 
        }
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if(cbFilterBy.SelectedIndex!=0)
            {
                txtFilterBy.Text = "";
                txtFilterBy.Visible = true;
                txtFilterBy.Focus();
            }
            else
            {
               
                txtFilterBy.Text = "";
                txtFilterBy.Visible = false;
            }
            txtFilterBy.Enabled = cbFilterBy.SelectedIndex!=0;

            _FilterByColumnName = (enFilterByColumnName)cbFilterBy.SelectedIndex ;

        }

        private void txtFilterBy_KeyDown(object sender, KeyEventArgs e)
        {
            clsTextBoxUtil.TextNavigation((TextBox)sender,e);

            if(cbFilterBy.SelectedIndex==1 ||cbFilterBy.SelectedIndex==2)
            {
                if(!int.TryParse(Convert.ToChar(e.KeyCode).ToString(),out int n))
                {
                    e.SuppressKeyPress = true;
                }
            }
        }

        private void txtFilterBy_TextChanged(object sender, EventArgs e)
        {
            if(txtFilterBy.Text.Trim()=="" ||_FilterByColumnName==enFilterByColumnName.None)
            {
                _dtDrivers.DefaultView.RowFilter = "";
                lbRecordsNum.Text = dgvDrivers.Rows.Count.ToString();
                return;
            }


            if (!string.IsNullOrWhiteSpace(txtFilterBy.Text))
            {
                switch (_FilterByColumnName)
                {
                    case enFilterByColumnName.DriverID:
                    case enFilterByColumnName.PersonID:
                    case enFilterByColumnName.NumberOfActiveLicenses:
                        {
                            _dtDrivers.DefaultView.RowFilter = $"{_FilterByColumnName} = {int.Parse(txtFilterBy.Text)}";
                            break;
                        }

                    case enFilterByColumnName.FullName:
                    case enFilterByColumnName.NationalNo:
                        {
                            _dtDrivers.DefaultView.RowFilter = $"{_FilterByColumnName} LIKE '{txtFilterBy.Text}%'";
                            break;
                        }
                    default:
                        {
                            _dtDrivers.DefaultView.RowFilter = "";
                            break;
                        }
                }
            }
            else
                _dtDrivers.DefaultView.RowFilter = "";

            lbRecordsNum.Text = dgvDrivers.Rows.Count.ToString();


        }

        private void txtFilterBy_KeyPress(object sender, KeyPressEventArgs e)
        {
            if
                (
                _FilterByColumnName == enFilterByColumnName.DriverID
                ||
                _FilterByColumnName == enFilterByColumnName.PersonID
                ||
                _FilterByColumnName == enFilterByColumnName.NumberOfActiveLicenses
                )
            {
                if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
                    e.Handled = true;
            }
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonInfo PersonInfo = new frmShowPersonInfo((int)dgvDrivers.CurrentRow.Cells[1].Value);
            PersonInfo.OnUpdatePersonInfo += _FilldgvDrivers;
            PersonInfo.ShowDialog();
        }

        private void issueInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not Implemented Yet","Stub",MessageBoxButtons.OK,MessageBoxIcon.Information);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowPersonLicenseHistory PersonLicenseHistory = new frmShowPersonLicenseHistory((int)dgvDrivers.CurrentRow.Cells[1].Value);
            PersonLicenseHistory.ShowDialog();
        }
    }
}
