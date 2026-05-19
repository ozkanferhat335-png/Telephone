using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SuSiparis.Data;
using SuSiparis.Models;

namespace SuSiparis.Forms
{
    public class AllOrdersForm : Form
    {
        private DataGridView dgv;
        private TextBox      txtSearch;

        public AllOrdersForm()
        {
            InitializeComponent();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.Text            = "Tüm Siparişler";
            this.Size            = new Size(640, 500);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 255);
            this.Font            = new Font("Segoe UI", 10f);

            var lblTitle = new Label
            {
                Text      = "📋  Tüm Siparişler",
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
            txtSearch.TextChanged += (s, e) => LoadOrders(txtSearch.Text);

            dgv = new DataGridView
            {
                Location            = new Point(15, 82),
                Size                = new Size(595, 360),
                ReadOnly            = true,
                AllowUserToAddRows  = false,
                RowHeadersVisible   = false,
                BackgroundColor     = Color.White,
                BorderStyle         = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode       = DataGridViewSelectionMode.FullRowSelect,
                Font                = new Font("Segoe UI", 10f)
            };

            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Date",     HeaderText = "Tarih",    FillWeight = 35 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Customer", HeaderText = "Müşteri",  FillWeight = 40 });
            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Qty",      HeaderText = "Damacana", FillWeight = 25 });

            StyleGrid(dgv);

            var btnClose = new Button
            {
                Text      = "Kapat",
                Location  = new Point(510, 450),
                Size      = new Size(100, 35),
                BackColor = Color.FromArgb(30, 80, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            this.Controls.AddRange(new Control[] { lblTitle, lblSearch, txtSearch, dgv, btnClose });
        }

        private void LoadOrders(string filter = "")
        {
            dgv.Rows.Clear();
            List<Order> orders = DatabaseManager.GetAllOrders();
            foreach (var o in orders)
            {
                if (!string.IsNullOrWhiteSpace(filter) &&
                    !o.CustomerName.Contains(filter) &&
                    !o.OrderDate.ToString("dd.MM.yyyy").Contains(filter))
                    continue;

                dgv.Rows.Add(
                    o.OrderDate.ToString("dd.MM.yyyy HH:mm"),
                    o.CustomerName,
                    $"{o.Quantity} Damacana"
                );
            }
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
