using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SuSiparis.Data;
using SuSiparis.Models;

namespace SuSiparis.Forms
{
    public class AllCustomersForm : Form
    {
        public Customer SelectedCustomer { get; private set; }

        private DataGridView dgv;
        private TextBox      txtSearch;
        private List<Customer> _customers;

        public AllCustomersForm()
        {
            InitializeComponent();
            LoadCustomers();
        }

        private void InitializeComponent()
        {
            this.Text            = "Tüm Müşteriler";
            this.Size            = new Size(680, 520);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 255);
            this.Font            = new Font("Segoe UI", 10f);

            var lblTitle = new Label
            {
                Text      = "👥  Tüm Müşteriler",
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                Location  = new Point(15, 12),
                AutoSize  = true
            };

            var lblSearch = new Label
            {
                Text     = "Ara:",
                Location = new Point(15, 50),
                AutoSize = true
            };

            txtSearch = new TextBox
            {
                Location    = new Point(50, 47),
                Size        = new Size(200, 28),
                BorderStyle = BorderStyle.FixedSingle,
                BackColor   = Color.White
            };
            txtSearch.TextChanged += (s, e) => FilterGrid(txtSearch.Text);

            dgv = new DataGridView
            {
                Location            = new Point(15, 82),
                Size                = new Size(640, 370),
                ReadOnly            = true,
                AllowUserToAddRows  = false,
                RowHeadersVisible   = false,
                BackgroundColor     = Color.White,
                BorderStyle         = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                Font                = new Font("Segoe UI", 10f)
            };

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Id",      HeaderText = "ID",      FillWeight = 10 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Name",    HeaderText = "Ad Soyad", FillWeight = 35 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Phone",   HeaderText = "Telefon",  FillWeight = 25 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Address", HeaderText = "Adres",    FillWeight = 30 });

            StyleGrid(dgv);
            dgv.CellDoubleClick += Dgv_CellDoubleClick;

            var btnSelect = new Button
            {
                Text      = "✔ Seç",
                Location  = new Point(430, 460),
                Size      = new Size(100, 35),
                BackColor = Color.FromArgb(34, 139, 34),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnSelect.FlatAppearance.BorderSize = 0;
            btnSelect.Click += BtnSelect_Click;

            var btnClose = new Button
            {
                Text      = "Kapat",
                Location  = new Point(545, 460),
                Size      = new Size(100, 35),
                BackColor = Color.FromArgb(30, 80, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            this.Controls.AddRange(new Control[]
            {
                lblTitle, lblSearch, txtSearch, dgv, btnSelect, btnClose
            });
        }

        private void LoadCustomers(string filter = "")
        {
            _customers = DatabaseManager.GetAllCustomers();
            FilterGrid(filter);
        }

        private void FilterGrid(string filter)
        {
            dgv.Rows.Clear();
            foreach (var c in _customers)
            {
                if (!string.IsNullOrWhiteSpace(filter) &&
                    !c.FullName.Contains(filter) &&
                    !c.Phone.Contains(filter))
                    continue;

                dgv.Rows.Add(c.Id, c.FullName, c.Phone, c.Address);
            }
        }

        private void BtnSelect_Click(object sender, EventArgs e)
        {
            SelectCurrentRow();
        }

        private void Dgv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) SelectCurrentRow();
        }

        private void SelectCurrentRow()
        {
            if (dgv.CurrentRow == null) return;
            int id = Convert.ToInt32(dgv.CurrentRow.Cells["Id"].Value);
            SelectedCustomer = _customers.Find(c => c.Id == id);
            DialogResult = DialogResult.OK;
            Close();
        }

        private static void StyleGrid(DataGridView g)
        {
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 80, 160);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            g.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            g.EnableHeadersVisualStyles = false;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(240, 245, 255);
        }
    }
}
