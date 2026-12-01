namespace DVLD_Presentation.Applications
{
    partial class frmAddUpdateLocalDrivingLicenseApplication
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lbAddEditTitl = new System.Windows.Forms.Label();
            this.ctrlAddNewLocalDrivingLicenseApplication1 = new DVLD_Presentation.ctrlAddUpdateLocalDrivingLicenseApplication();
            this.SuspendLayout();
            // 
            // lbAddEditTitl
            // 
            this.lbAddEditTitl.AutoSize = true;
            this.lbAddEditTitl.Font = new System.Drawing.Font("Microsoft Sans Serif", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbAddEditTitl.ForeColor = System.Drawing.Color.Red;
            this.lbAddEditTitl.Location = new System.Drawing.Point(148, 22);
            this.lbAddEditTitl.Name = "lbAddEditTitl";
            this.lbAddEditTitl.Size = new System.Drawing.Size(636, 35);
            this.lbAddEditTitl.TabIndex = 1;
            this.lbAddEditTitl.Text = "Add/Edit Local Driving License Application";
            // 
            // ctrlAddNewLocalDrivingLicenseApplication1
            // 
            this.ctrlAddNewLocalDrivingLicenseApplication1.Location = new System.Drawing.Point(-1, 77);
            this.ctrlAddNewLocalDrivingLicenseApplication1.Name = "ctrlAddNewLocalDrivingLicenseApplication1";
            this.ctrlAddNewLocalDrivingLicenseApplication1.Size = new System.Drawing.Size(888, 497);
            this.ctrlAddNewLocalDrivingLicenseApplication1.TabIndex = 2;
            this.ctrlAddNewLocalDrivingLicenseApplication1.Load += new System.EventHandler(this.ctrlAddNewLocalDrivingLicenseApplication1_Load);
            // 
            // frmAddEditLDLApplication
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.ClientSize = new System.Drawing.Size(899, 569);
            this.Controls.Add(this.ctrlAddNewLocalDrivingLicenseApplication1);
            this.Controls.Add(this.lbAddEditTitl);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "frmAddEditLDLApplication";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "frmAddEditLDLApplication";
            this.Load += new System.EventHandler(this.frmAddEditLDLApplication_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lbAddEditTitl;
        private ctrlAddUpdateLocalDrivingLicenseApplication ctrlAddNewLocalDrivingLicenseApplication1;
    }
}