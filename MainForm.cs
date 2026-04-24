using System;
using System.Drawing;
using System.Windows.Forms;

namespace DETICIO_IT202WM_LabExam1_Midterm
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void posIncToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSCashierForm temp = new POSCashierForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void posOrderingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            POSOrderingForm temp = new POSOrderingForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void simplePOSToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SimplePOSForm temp = new SimplePOSForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void userAccountPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserAccountForm temp = new UserAccountForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void payrollApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayrollForm temp = new PayrollForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void employeeRegistrationPageToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeForm temp = new EmployeeForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void salesReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SalesReportForm temp = new SalesReportForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void productReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ProductReportForm temp = new ProductReportForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void employeesReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            EmployeeReportForm temp = new EmployeeReportForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void payrollReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            PayrollReportForm temp = new PayrollReportForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void userReportsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UserReportForm temp = new UserReportForm();
            temp.MdiParent = this;
            temp.Show();
        }

        private void tileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileVertical);
        }

        private void tileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void cascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void contextMenuLogoutItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
