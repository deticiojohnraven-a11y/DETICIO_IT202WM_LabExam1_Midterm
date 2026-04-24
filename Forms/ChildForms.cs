using System;

namespace DETICIO_IT202WM_LabExam1_Midterm
{
    public class POSCashierForm : BaseChildForm
    {
        public POSCashierForm() : base("4Jee POS Inc.", "Point of Sale - Cashier Module") { }
    }

    public class POSOrderingForm : BaseChildForm
    {
        public POSOrderingForm() : base("4Jee POS Ordering", "Point of Sale - Ordering Module") { }
    }

    public class SimplePOSForm : BaseChildForm
    {
        public SimplePOSForm() : base("Simple POS", "Point of Sale - Simple Interface") { }
    }

    public class UserAccountForm : BaseChildForm
    {
        public UserAccountForm() : base("User Account Page", "Administrator - User Account Management") { }
    }

    public class PayrollForm : BaseChildForm
    {
        public PayrollForm() : base("Payroll Application", "Administrator - Payroll Processing") { }
    }

    public class EmployeeForm : BaseChildForm
    {
        public EmployeeForm() : base("Employee Registration Page", "Administrator - Employee Information") { }
    }

    public class SalesReportForm : BaseChildForm
    {
        public SalesReportForm() : base("Sales Reports", "Reports - Sales Summary and Analytics") { }
    }

    public class ProductReportForm : BaseChildForm
    {
        public ProductReportForm() : base("Product Reports", "Reports - Product Inventory and Sales") { }
    }

    public class EmployeeReportForm : BaseChildForm
    {
        public EmployeeReportForm() : base("Employees Reports", "Reports - Employee Performance Overview") { }
    }

    public class PayrollReportForm : BaseChildForm
    {
        public PayrollReportForm() : base("Payroll Reports", "Reports - Payroll Summary and History") { }
    }

    public class UserReportForm : BaseChildForm
    {
        public UserReportForm() : base("User Reports", "Reports - User Activity and Access Logs") { }
    }
}
