using System;
using System.Drawing;
using System.Windows.Forms;
using SuSiparis.Models;

namespace SuSiparis.Forms
{
    public class NewCustomerForm : Form
    {
        // ─── Result ──────────────────────────────────────────────────────────
        public Customer SavedCustomer { get; private set; }

        // ─── Controls ────────────────────────────────────────────────────────
        private TextBox txtFullName;
        private TextBox txtPhone;
        private TextBox txtAddress;
        private TextBox txtNote;
        private Button  btnSave;
        private Button  btnCancel;

        // ─── Ctor ─────────────────────────────────────────────────────────────
        public NewCustomerForm(string prefilledPhone = "")
        {
            InitializeComponent();
            txtPhone.Text = prefilledPhone;
        }

        // ─── Build UI ────────────────────────────────────────────────────────
        private void InitializeComponent()
        {
            this.Text            = "Yeni Müşteri Kaydı";
            this.Size            = new Size(420, 380);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.MinimizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 255);
            this.Font            = new Font("Segoe UI", 10f);

            // ── Title label ──────────────────────────────────────────────────
            var lblTitle = new Label
            {
                Text      = "👤  Yeni Müşteri",
                Font      = new Font("Segoe UI", 14f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                Location  = new Point(20, 15),
                AutoSize  = true
            };

            // ── Helper: make label ───────────────────────────────────────────
            Label MakeLabel(string text, int y) => new Label
            {
                Text      = text,
                Location  = new Point(20, y),
                Size      = new Size(110, 24),
                TextAlign = ContentAlignment.MiddleRight,
                ForeColor = Color.FromArgb(60, 60, 80)
            };

            // ── Helper: make textbox ─────────────────────────────────────────
            TextBox MakeTextBox(int y, bool multiline = false) => new TextBox
            {
                Location  = new Point(140, y),
                Size      = new Size(240, multiline ? 60 : 28),
                Multiline = multiline,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White
            };

            int row1 = 60, row2 = 100, row3 = 140, row4 = 185;

            var lblName    = MakeLabel("Ad Soyad:",  row1);
            var lblPhone   = MakeLabel("Telefon:",   row2);
            var lblAddress = MakeLabel("Adres:",     row3);
            var lblNote    = MakeLabel("Not:",       row4);

            txtFullName = MakeTextBox(row1);
            txtPhone    = MakeTextBox(row2);
            txtAddress  = MakeTextBox(row3);
            txtNote     = MakeTextBox(row4, multiline: true);

            // ── Buttons ──────────────────────────────────────────────────────
            btnSave = new Button
            {
                Text      = "✔  Kaydet",
                Location  = new Point(140, 270),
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
                Location  = new Point(265, 270),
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
                lblName, txtFullName,
                lblPhone, txtPhone,
                lblAddress, txtAddress,
                lblNote, txtNote,
                btnSave, btnCancel
            });

            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        // ─── Save ─────────────────────────────────────────────────────────────
        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Ad Soyad alanı boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtFullName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Telefon alanı boş bırakılamaz.", "Uyarı",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            SavedCustomer = new Customer
            {
                FullName = txtFullName.Text.Trim(),
                Phone    = txtPhone.Text.Trim(),
                Address  = txtAddress.Text.Trim(),
                Note     = txtNote.Text.Trim()
            };

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
