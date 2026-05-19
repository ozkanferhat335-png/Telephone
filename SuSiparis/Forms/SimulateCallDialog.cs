using System;
using System.Drawing;
using System.Windows.Forms;

namespace SuSiparis.Forms
{
    /// <summary>
    /// Simple dialog to simulate an incoming call for testing without real SIP hardware.
    /// </summary>
    public class SimulateCallDialog : Form
    {
        public string PhoneNumber { get; private set; }

        private TextBox txtPhone;
        private Button  btnOk;
        private Button  btnCancel;

        public SimulateCallDialog()
        {
            this.Text            = "Test Çağrısı Simüle Et";
            this.Size            = new Size(360, 180);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 255);
            this.Font            = new Font("Segoe UI", 10f);

            var lbl = new Label
            {
                Text      = "Arayan Telefon Numarası:",
                Location  = new Point(20, 20),
                AutoSize  = true,
                ForeColor = Color.FromArgb(40, 40, 80)
            };

            txtPhone = new TextBox
            {
                Location    = new Point(20, 48),
                Size        = new Size(300, 28),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = Color.White,
                Font        = new Font("Segoe UI", 12f)
            };

            btnOk = new Button
            {
                Text      = "✔ Çağrı Başlat",
                Location  = new Point(20, 95),
                Size      = new Size(140, 38),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnOk.FlatAppearance.BorderSize = 0;
            btnOk.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtPhone.Text))
                {
                    MessageBox.Show("Telefon numarası girin.", "Uyarı",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                PhoneNumber  = txtPhone.Text.Trim();
                DialogResult = DialogResult.OK;
                Close();
            };

            btnCancel = new Button
            {
                Text      = "✖ İptal",
                Location  = new Point(175, 95),
                Size      = new Size(140, 38),
                BackColor = Color.FromArgb(180, 50, 50),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += (s, e) => { DialogResult = DialogResult.Cancel; Close(); };

            this.Controls.AddRange(new Control[] { lbl, txtPhone, btnOk, btnCancel });
            this.AcceptButton = btnOk;
            this.CancelButton = btnCancel;
        }
    }
}
