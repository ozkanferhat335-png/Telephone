using System;
using System.Drawing;
using System.Windows.Forms;
using SuSiparis.Services;

namespace SuSiparis.Forms
{
    public class SettingsForm : Form
    {
        // ─── Result ──────────────────────────────────────────────────────────
        public SipSettings Result { get; private set; }

        // ─── Controls ────────────────────────────────────────────────────────
        private TextBox txtServer;
        private TextBox txtPort;
        private TextBox txtUsername;
        private TextBox txtPassword;
        private TextBox txtDomain;
        private Button  btnSave;
        private Button  btnCancel;

        public SettingsForm(SipSettings current)
        {
            InitializeComponent();
            if (current != null)
            {
                txtServer.Text   = current.Server;
                txtPort.Text     = current.Port.ToString();
                txtUsername.Text = current.Username;
                txtPassword.Text = current.Password;
                txtDomain.Text   = current.Domain;
            }
        }

        private void InitializeComponent()
        {
            this.Text            = "SIP Ayarları";
            this.Size            = new Size(420, 360);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 255);
            this.Font            = new Font("Segoe UI", 10f);

            var lblTitle = new Label
            {
                Text      = "⚙  SIP Sunucu Ayarları",
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                Location  = new Point(20, 15),
                AutoSize  = true
            };

            Label MakeLabel(string text, int y) => new Label
            {
                Text      = text,
                Location  = new Point(20, y),
                Size      = new Size(100, 26),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(60, 60, 80)
            };

            TextBox MakeTextBox(int y, bool password = false) => new TextBox
            {
                Location        = new Point(130, y),
                Size            = new Size(250, 28),
                BorderStyle     = BorderStyle.FixedSingle,
                BackColor       = Color.White,
                UseSystemPasswordChar = password
            };

            int r1 = 60, r2 = 98, r3 = 136, r4 = 174, r5 = 212;

            txtServer   = MakeTextBox(r1);
            txtPort     = MakeTextBox(r2);
            txtUsername = MakeTextBox(r3);
            txtPassword = MakeTextBox(r4, password: true);
            txtDomain   = MakeTextBox(r5);

            txtPort.Text = "5060";

            btnSave = new Button
            {
                Text      = "✔  Kaydet",
                Location  = new Point(130, 265),
                Size      = new Size(110, 40),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += BtnSave_Click;

            btnCancel = new Button
            {
                Text      = "✖  İptal",
                Location  = new Point(255, 265),
                Size      = new Size(110, 40),
                BackColor = Color.FromArgb(180, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            this.Controls.AddRange(new Control[]
            {
                lblTitle,
                MakeLabel("Sunucu:",   r1), txtServer,
                MakeLabel("Port:",     r2), txtPort,
                MakeLabel("Kullanıcı:", r3), txtUsername,
                MakeLabel("Şifre:",    r4), txtPassword,
                MakeLabel("Domain:",   r5), txtDomain,
                btnSave, btnCancel
            });

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(txtPort.Text, out int port))
                port = 5060;

            Result = new SipSettings
            {
                Server   = txtServer.Text.Trim(),
                Port     = port,
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                Domain   = txtDomain.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
