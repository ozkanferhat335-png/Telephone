using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using SuSiparis.Data;
using SuSiparis.Models;

namespace SuSiparis.Forms
{
    public class OrderHistoryForm : Form
    {
        private readonly int _customerId;
        private readonly string _customerName;
        private DataGridView dgvOrders;

        public OrderHistoryForm(int customerId, string customerName)
        {
            _customerId   = customerId;
            _customerName = customerName;
            InitializeComponent();
            LoadOrders();
        }

        private void InitializeComponent()
        {
            this.Text            = $"Sipariş Geçmişi – {_customerName}";
            this.Size            = new Size(520, 420);
            this.StartPosition   = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox     = false;
            this.BackColor       = Color.FromArgb(245, 248, 255);
            this.Font            = new Font("Segoe UI", 10f);

            var lblTitle = new Label
            {
                Text      = $"📋  {_customerName} – Siparişler",
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                Location  = new Point(15, 12),
                AutoSize  = true
            };

            dgvOrders = new DataGridView
            {
                Location          = new Point(15, 45),
                Size              = new Size(475, 310),
                ReadOnly          = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                BackgroundColor   = Color.White,
                BorderStyle       = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode     = DataGridViewSelectionMode.FullRowSelect,
                Font              = new Font("Segoe UI", 10f)
            };

            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "OrderDate",
                HeaderText = "Tarih",
                FillWeight = 50
            });
            dgvOrders.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name       = "Quantity",
                HeaderText = "Adet (Damacana)",
                FillWeight = 50
            });

            // Style header
            dgvOrders.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(30, 80, 160);
            dgvOrders.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvOrders.ColumnHeadersDefaultCellStyle.Font      = new Font("Segoe UI", 10f, FontStyle.Bold);
            dgvOrders.EnableHeadersVisualStyles = false;

            var btnClose = new Button
            {
                Text      = "Kapat",
                Location  = new Point(390, 365),
                Size      = new Size(100, 35),
                BackColor = Color.FromArgb(30, 80, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.Click += (s, e) => Close();

            this.Controls.AddRange(new Control[] { lblTitle, dgvOrders, btnClose });
        }

        private void LoadOrders()
        {
            dgvOrders.Rows.Clear();
            List<Order> orders = DatabaseManager.GetOrdersByCustomer(_customerId);
            foreach (var o in orders)
            {
                dgvOrders.Rows.Add(
                    o.OrderDate.ToString("dd.MM.yyyy HH:mm"),
                    $"{o.Quantity} Damacana"
                );
            }
        }
    }
}
