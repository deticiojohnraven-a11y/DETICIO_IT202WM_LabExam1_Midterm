namespace DETICIO_IT202WM_LabExam1_Midterm
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.posCashierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posIncToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posOrderingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.simplePOSToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.logoutToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.posAdministratorToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userAccountPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollApplicationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeInformationToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeeRegistrationPageToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.reportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.salesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.productReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.employeesReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.payrollReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.userReportsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.windowToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileVerticalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tileHorizontalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cascadeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStrip1 = new System.Windows.Forms.ToolStrip();
            this.toolStripButtonCashier = new System.Windows.Forms.ToolStripButton();
            this.toolStripButtonOrdering = new System.Windows.Forms.ToolStripButton();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripButtonLogout = new System.Windows.Forms.ToolStripButton();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.contextMenuLogoutItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuStrip1.SuspendLayout();
            this.toolStrip1.SuspendLayout();
            this.contextMenuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(15, 30, 60);
            this.menuStrip1.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.menuStrip1.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.posCashierToolStripMenuItem,
                this.posAdministratorToolStripMenuItem,
                this.windowToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 0, 2);
            this.menuStrip1.Size = new System.Drawing.Size(1200, 28);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            this.menuStrip1.RenderMode = System.Windows.Forms.ToolStripRenderMode.Professional;

            // posCashierToolStripMenuItem
            this.posCashierToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(15, 30, 60);
            this.posCashierToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.posCashierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.posIncToolStripMenuItem,
                this.posOrderingToolStripMenuItem,
                this.simplePOSToolStripMenuItem,
                this.toolStripSeparator1,
                this.logoutToolStripMenuItem});
            this.posCashierToolStripMenuItem.Name = "posCashierToolStripMenuItem";
            this.posCashierToolStripMenuItem.Size = new System.Drawing.Size(100, 24);
            this.posCashierToolStripMenuItem.Text = "POS Cashier";

            // posIncToolStripMenuItem
            this.posIncToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.posIncToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.posIncToolStripMenuItem.Name = "posIncToolStripMenuItem";
            this.posIncToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.posIncToolStripMenuItem.Text = "4Jee POS Inc.";
            this.posIncToolStripMenuItem.Click += new System.EventHandler(this.posIncToolStripMenuItem_Click);

            // posOrderingToolStripMenuItem
            this.posOrderingToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.posOrderingToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.posOrderingToolStripMenuItem.Name = "posOrderingToolStripMenuItem";
            this.posOrderingToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.posOrderingToolStripMenuItem.Text = "4Jee POS Ordering";
            this.posOrderingToolStripMenuItem.Click += new System.EventHandler(this.posOrderingToolStripMenuItem_Click);

            // simplePOSToolStripMenuItem
            this.simplePOSToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.simplePOSToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.simplePOSToolStripMenuItem.Name = "simplePOSToolStripMenuItem";
            this.simplePOSToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.simplePOSToolStripMenuItem.Text = "Simple POS";
            this.simplePOSToolStripMenuItem.Click += new System.EventHandler(this.simplePOSToolStripMenuItem_Click);

            // toolStripSeparator1
            this.toolStripSeparator1.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.toolStripSeparator1.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(197, 6);

            // logoutToolStripMenuItem
            this.logoutToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.logoutToolStripMenuItem.ForeColor = System.Drawing.Color.White;
            this.logoutToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.logoutToolStripMenuItem.Name = "logoutToolStripMenuItem";
            this.logoutToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.logoutToolStripMenuItem.Text = "Logout";
            this.logoutToolStripMenuItem.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);

            // posAdministratorToolStripMenuItem
            this.posAdministratorToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(15, 30, 60);
            this.posAdministratorToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.posAdministratorToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.userAccountToolStripMenuItem,
                this.payrollToolStripMenuItem,
                this.employeeInformationToolStripMenuItem,
                this.reportsToolStripMenuItem});
            this.posAdministratorToolStripMenuItem.Name = "posAdministratorToolStripMenuItem";
            this.posAdministratorToolStripMenuItem.Size = new System.Drawing.Size(130, 24);
            this.posAdministratorToolStripMenuItem.Text = "POS Administrator";

            // userAccountToolStripMenuItem
            this.userAccountToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.userAccountToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.userAccountToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.userAccountPageToolStripMenuItem});
            this.userAccountToolStripMenuItem.Name = "userAccountToolStripMenuItem";
            this.userAccountToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.userAccountToolStripMenuItem.Text = "User Account";

            // userAccountPageToolStripMenuItem
            this.userAccountPageToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(25, 50, 100);
            this.userAccountPageToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.userAccountPageToolStripMenuItem.Name = "userAccountPageToolStripMenuItem";
            this.userAccountPageToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.userAccountPageToolStripMenuItem.Text = "User Account Page";
            this.userAccountPageToolStripMenuItem.Click += new System.EventHandler(this.userAccountPageToolStripMenuItem_Click);

            // payrollToolStripMenuItem
            this.payrollToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.payrollToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.payrollToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.payrollApplicationToolStripMenuItem});
            this.payrollToolStripMenuItem.Name = "payrollToolStripMenuItem";
            this.payrollToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.payrollToolStripMenuItem.Text = "Payroll";

            // payrollApplicationToolStripMenuItem
            this.payrollApplicationToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(25, 50, 100);
            this.payrollApplicationToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.payrollApplicationToolStripMenuItem.Name = "payrollApplicationToolStripMenuItem";
            this.payrollApplicationToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.payrollApplicationToolStripMenuItem.Text = "Payroll Application";
            this.payrollApplicationToolStripMenuItem.Click += new System.EventHandler(this.payrollApplicationToolStripMenuItem_Click);

            // employeeInformationToolStripMenuItem
            this.employeeInformationToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.employeeInformationToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.employeeInformationToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.employeeRegistrationPageToolStripMenuItem});
            this.employeeInformationToolStripMenuItem.Name = "employeeInformationToolStripMenuItem";
            this.employeeInformationToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.employeeInformationToolStripMenuItem.Text = "Employee Information";

            // employeeRegistrationPageToolStripMenuItem
            this.employeeRegistrationPageToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(25, 50, 100);
            this.employeeRegistrationPageToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.employeeRegistrationPageToolStripMenuItem.Name = "employeeRegistrationPageToolStripMenuItem";
            this.employeeRegistrationPageToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.employeeRegistrationPageToolStripMenuItem.Text = "Employee Registration Page";
            this.employeeRegistrationPageToolStripMenuItem.Click += new System.EventHandler(this.employeeRegistrationPageToolStripMenuItem_Click);

            // reportsToolStripMenuItem
            this.reportsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.reportsToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.reportsToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.salesReportsToolStripMenuItem,
                this.productReportsToolStripMenuItem,
                this.employeesReportsToolStripMenuItem,
                this.payrollReportsToolStripMenuItem,
                this.userReportsToolStripMenuItem});
            this.reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            this.reportsToolStripMenuItem.Size = new System.Drawing.Size(220, 22);
            this.reportsToolStripMenuItem.Text = "Reports";

            // salesReportsToolStripMenuItem
            this.salesReportsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(25, 50, 100);
            this.salesReportsToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.salesReportsToolStripMenuItem.Name = "salesReportsToolStripMenuItem";
            this.salesReportsToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.salesReportsToolStripMenuItem.Text = "Sales Reports";
            this.salesReportsToolStripMenuItem.Click += new System.EventHandler(this.salesReportsToolStripMenuItem_Click);

            // productReportsToolStripMenuItem
            this.productReportsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(25, 50, 100);
            this.productReportsToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.productReportsToolStripMenuItem.Name = "productReportsToolStripMenuItem";
            this.productReportsToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.productReportsToolStripMenuItem.Text = "Product Reports";
            this.productReportsToolStripMenuItem.Click += new System.EventHandler(this.productReportsToolStripMenuItem_Click);

            // employeesReportsToolStripMenuItem
            this.employeesReportsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(25, 50, 100);
            this.employeesReportsToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.employeesReportsToolStripMenuItem.Name = "employeesReportsToolStripMenuItem";
            this.employeesReportsToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.employeesReportsToolStripMenuItem.Text = "Employees Reports";
            this.employeesReportsToolStripMenuItem.Click += new System.EventHandler(this.employeesReportsToolStripMenuItem_Click);

            // payrollReportsToolStripMenuItem
            this.payrollReportsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(25, 50, 100);
            this.payrollReportsToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.payrollReportsToolStripMenuItem.Name = "payrollReportsToolStripMenuItem";
            this.payrollReportsToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.payrollReportsToolStripMenuItem.Text = "Payroll Reports";
            this.payrollReportsToolStripMenuItem.Click += new System.EventHandler(this.payrollReportsToolStripMenuItem_Click);

            // userReportsToolStripMenuItem
            this.userReportsToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(25, 50, 100);
            this.userReportsToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.userReportsToolStripMenuItem.Name = "userReportsToolStripMenuItem";
            this.userReportsToolStripMenuItem.Size = new System.Drawing.Size(200, 22);
            this.userReportsToolStripMenuItem.Text = "User Reports";
            this.userReportsToolStripMenuItem.Click += new System.EventHandler(this.userReportsToolStripMenuItem_Click);

            // windowToolStripMenuItem
            this.windowToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(15, 30, 60);
            this.windowToolStripMenuItem.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.windowToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.tileVerticalToolStripMenuItem,
                this.tileHorizontalToolStripMenuItem,
                this.cascadeToolStripMenuItem});
            this.windowToolStripMenuItem.Name = "windowToolStripMenuItem";
            this.windowToolStripMenuItem.Size = new System.Drawing.Size(65, 24);
            this.windowToolStripMenuItem.Text = "Window";

            // tileVerticalToolStripMenuItem
            this.tileVerticalToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.tileVerticalToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.tileVerticalToolStripMenuItem.Name = "tileVerticalToolStripMenuItem";
            this.tileVerticalToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.tileVerticalToolStripMenuItem.Text = "Tile Vertical";
            this.tileVerticalToolStripMenuItem.Click += new System.EventHandler(this.tileVerticalToolStripMenuItem_Click);

            // tileHorizontalToolStripMenuItem
            this.tileHorizontalToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.tileHorizontalToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.tileHorizontalToolStripMenuItem.Name = "tileHorizontalToolStripMenuItem";
            this.tileHorizontalToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.tileHorizontalToolStripMenuItem.Text = "Tile Horizontal";
            this.tileHorizontalToolStripMenuItem.Click += new System.EventHandler(this.tileHorizontalToolStripMenuItem_Click);

            // cascadeToolStripMenuItem
            this.cascadeToolStripMenuItem.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.cascadeToolStripMenuItem.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.cascadeToolStripMenuItem.Name = "cascadeToolStripMenuItem";
            this.cascadeToolStripMenuItem.Size = new System.Drawing.Size(180, 22);
            this.cascadeToolStripMenuItem.Text = "Cascade";
            this.cascadeToolStripMenuItem.Click += new System.EventHandler(this.cascadeToolStripMenuItem_Click);

            // toolStrip1
            this.toolStrip1.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.toolStrip1.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            this.toolStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.toolStripButtonCashier,
                this.toolStripButtonOrdering,
                this.toolStripSeparator2,
                this.toolStripButtonLogout});
            this.toolStrip1.Location = new System.Drawing.Point(0, 28);
            this.toolStrip1.Name = "toolStrip1";
            this.toolStrip1.Padding = new System.Windows.Forms.Padding(4, 2, 4, 2);
            this.toolStrip1.Size = new System.Drawing.Size(1200, 34);
            this.toolStrip1.TabIndex = 1;
            this.toolStrip1.Text = "toolStrip1";

            // toolStripButtonCashier
            this.toolStripButtonCashier.BackColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.toolStripButtonCashier.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.toolStripButtonCashier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolStripButtonCashier.Name = "toolStripButtonCashier";
            this.toolStripButtonCashier.Size = new System.Drawing.Size(90, 28);
            this.toolStripButtonCashier.Text = "POS Cashier";
            this.toolStripButtonCashier.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonCashier.Click += new System.EventHandler(this.posIncToolStripMenuItem_Click);

            // toolStripButtonOrdering
            this.toolStripButtonOrdering.BackColor = System.Drawing.Color.FromArgb(30, 60, 120);
            this.toolStripButtonOrdering.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.toolStripButtonOrdering.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolStripButtonOrdering.Name = "toolStripButtonOrdering";
            this.toolStripButtonOrdering.Size = new System.Drawing.Size(95, 28);
            this.toolStripButtonOrdering.Text = "POS Ordering";
            this.toolStripButtonOrdering.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonOrdering.Click += new System.EventHandler(this.posOrderingToolStripMenuItem_Click);

            // toolStripSeparator2
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(6, 34);

            // toolStripButtonLogout
            this.toolStripButtonLogout.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.toolStripButtonLogout.ForeColor = System.Drawing.Color.White;
            this.toolStripButtonLogout.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.toolStripButtonLogout.Name = "toolStripButtonLogout";
            this.toolStripButtonLogout.Size = new System.Drawing.Size(65, 28);
            this.toolStripButtonLogout.Text = "Logout";
            this.toolStripButtonLogout.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.toolStripButtonLogout.Click += new System.EventHandler(this.logoutToolStripMenuItem_Click);

            // contextMenuStrip1
            this.contextMenuStrip1.BackColor = System.Drawing.Color.FromArgb(20, 40, 80);
            this.contextMenuStrip1.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.contextMenuStrip1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.contextMenuLogoutItem});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(120, 26);

            // contextMenuLogoutItem
            this.contextMenuLogoutItem.BackColor = System.Drawing.Color.FromArgb(180, 30, 30);
            this.contextMenuLogoutItem.ForeColor = System.Drawing.Color.White;
            this.contextMenuLogoutItem.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.contextMenuLogoutItem.Name = "contextMenuLogoutItem";
            this.contextMenuLogoutItem.Size = new System.Drawing.Size(119, 22);
            this.contextMenuLogoutItem.Text = "Logout";
            this.contextMenuLogoutItem.Click += new System.EventHandler(this.contextMenuLogoutItem_Click);

            // statusStrip1
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(15, 30, 60);
            this.statusStrip1.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.statusStrip1.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
                this.toolStripStatusLabel1,
                this.toolStripStatusLabel2});
            this.statusStrip1.Location = new System.Drawing.Point(0, 728);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1200, 22);
            this.statusStrip1.TabIndex = 2;
            this.statusStrip1.Text = "statusStrip1";

            // toolStripStatusLabel1
            this.toolStripStatusLabel1.ForeColor = System.Drawing.Color.FromArgb(212, 175, 55);
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(180, 17);
            this.toolStripStatusLabel1.Text = "4Jee POS Inc.  |  Ready";

            // toolStripStatusLabel2
            this.toolStripStatusLabel2.ForeColor = System.Drawing.Color.FromArgb(160, 160, 160);
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(250, 17);
            this.toolStripStatusLabel2.Text = "User: Administrator  |  Session Active";
            this.toolStripStatusLabel2.Spring = true;
            this.toolStripStatusLabel2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;

            // MainForm
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(18, 35, 70);
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.ContextMenuStrip = this.contextMenuStrip1;
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.toolStrip1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "4Jee POS System  —  Main Dashboard";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.toolStrip1.ResumeLayout(false);
            this.toolStrip1.PerformLayout();
            this.contextMenuStrip1.ResumeLayout(false);
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem posCashierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posIncToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posOrderingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem simplePOSToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem logoutToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem posAdministratorToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userAccountToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userAccountPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollApplicationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeInformationToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeeRegistrationPageToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem reportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem salesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem productReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem employeesReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem payrollReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem userReportsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem windowToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileVerticalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tileHorizontalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem cascadeToolStripMenuItem;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.ToolStripButton toolStripButtonCashier;
        private System.Windows.Forms.ToolStripButton toolStripButtonOrdering;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripButton toolStripButtonLogout;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip1;
        private System.Windows.Forms.ToolStripMenuItem contextMenuLogoutItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel2;
    }
}
