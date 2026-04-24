using System;
using System.Drawing;
using System.Windows.Forms;

namespace DETICIO_IT202WM_LabExam1_Midterm
{
    public class BaseChildForm : Form
    {
        private Label lblTitle;
        private Panel panelHeader;
        private Panel panelBody;

        public BaseChildForm(string formTitle, string subtitle)
        {
            this.BackColor = Color.FromArgb(240, 244, 252);
            this.Font = new Font("Segoe UI", 9F);
            this.Size = new Size(700, 480);
            this.StartPosition = FormStartPosition.Manual;
            this.MinimumSize = new Size(400, 300);

            panelHeader = new Panel();
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Height = 70;
            panelHeader.BackColor = Color.FromArgb(15, 30, 60);

            lblTitle = new Label();
            lblTitle.Text = formTitle;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(212, 175, 55);
            lblTitle.AutoSize = false;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.Padding = new Padding(16, 0, 0, 0);

            Label lblSub = new Label();
            lblSub.Text = subtitle;
            lblSub.Font = new Font("Segoe UI", 8.5F);
            lblSub.ForeColor = Color.FromArgb(180, 200, 220);
            lblSub.AutoSize = false;
            lblSub.Dock = DockStyle.Bottom;
            lblSub.Height = 22;
            lblSub.TextAlign = ContentAlignment.MiddleLeft;
            lblSub.Padding = new Padding(18, 0, 0, 0);

            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSub);

            panelBody = new Panel();
            panelBody.Dock = DockStyle.Fill;
            panelBody.BackColor = Color.FromArgb(240, 244, 252);
            panelBody.Padding = new Padding(20);

            Label lblPlaceholder = new Label();
            lblPlaceholder.Text = "[ " + formTitle + " content goes here ]";
            lblPlaceholder.Font = new Font("Segoe UI", 10F, FontStyle.Italic);
            lblPlaceholder.ForeColor = Color.FromArgb(140, 150, 170);
            lblPlaceholder.AutoSize = false;
            lblPlaceholder.Dock = DockStyle.Fill;
            lblPlaceholder.TextAlign = ContentAlignment.MiddleCenter;

            panelBody.Controls.Add(lblPlaceholder);

            this.Controls.Add(panelBody);
            this.Controls.Add(panelHeader);

            this.Text = formTitle;
        }
    }
}
