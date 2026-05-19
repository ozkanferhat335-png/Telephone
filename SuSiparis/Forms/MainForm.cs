using System;
using System.Drawing;
using System.Windows.Forms;
using SuSiparis.Data;
using SuSiparis.Models;
using SuSiparis.Services;

namespace SuSiparis.Forms
{
    public class MainForm : Form
    {
        // ─── SIP ─────────────────────────────────────────────────────────────
        private SipService  _sipService;
        private SipSettings _sipSettings = new SipSettings();

        // ─── State ───────────────────────────────────────────────────────────
        private Customer _currentCustomer;

        // ─── Controls – Call Panel ────────────────────────────────────────────
        private Panel  pnlCall;
        private Label  lblCallStatus;
        private Label  lblCallerNumber;
        private Button btnSimulateCall;   // for testing without real SIP

        // ─── Controls – Customer Panel ───────────────────────────────────────
        private Panel  pnlCustomer;
        private Label  lblCustomerTitle;
        private Label  lblName;
        private Label  lblAddress;
        private Label  lblLastOrder;
        private Label  lblNote;
        private Button btnEditCustomer;
        private Button btnOrderHistory;

        // ─── Controls – Order Panel ───────────────────────────────────────────
        private Panel  pnlOrder;
        private Button btn1Damacana;
        private Button btn2Damacana;
        private Label  lblOrderResult;

        // ─── Controls – Toolbar ──────────────────────────────────────────────
        private Panel  pnlToolbar;
        private Button btnSettings;
        private Button btnAllOrders;
        private Button btnAllCustomers;
        private Label  lblSipStatus;

        // ─── Ctor ─────────────────────────────────────────────────────────────
        public MainForm()
        {
            InitializeComponent();
            DatabaseManager.Initialize();
            StartSipService();
        }

        // ─── Build UI ────────────────────────────────────────────────────────
        private void InitializeComponent()
        {
            this.Text            = "💧 Su Sipariş Sistemi";
            this.Size            = new Size(700, 580);
            this.MinimumSize     = new Size(700, 580);
            this.StartPosition   = FormStartPosition.CenterScreen;
            this.BackColor       = Color.FromArgb(235, 242, 255);
            this.Font            = new Font("Segoe UI", 10f);
            this.FormClosing    += MainForm_FormClosing;

            BuildToolbar();
            BuildCallPanel();
            BuildCustomerPanel();
            BuildOrderPanel();
        }

        // ── Toolbar ──────────────────────────────────────────────────────────
        private void BuildToolbar()
        {
            pnlToolbar = new Panel
            {
                Dock      = DockStyle.Top,
                Height    = 48,
                BackColor = Color.FromArgb(20, 60, 140)
            };

            var lblApp = new Label
            {
                Text      = "💧 Su Sipariş Sistemi",
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(12, 10),
                AutoSize  = true
            };

            lblSipStatus = new Label
            {
                Text      = "● SIP: Bağlanıyor...",
                Font      = new Font("Segoe UI", 9f),
                ForeColor = Color.FromArgb(255, 200, 80),
                Location  = new Point(260, 15),
                AutoSize  = true
            };

            btnSettings = MakeToolbarButton("⚙ Ayarlar", 480);
            btnSettings.Click += BtnSettings_Click;

            btnAllOrders = MakeToolbarButton("📋 Siparişler", 560);
            btnAllOrders.Click += BtnAllOrders_Click;

            btnAllCustomers = MakeToolbarButton("👥 Müşteriler", 645);
            btnAllCustomers.Click += BtnAllCustomers_Click;

            pnlToolbar.Controls.AddRange(new Control[]
            {
                lblApp, lblSipStatus, btnSettings, btnAllOrders, btnAllCustomers
            });

            this.Controls.Add(pnlToolbar);
        }

        private Button MakeToolbarButton(string text, int x)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(x, 8),
                Size      = new Size(90, 32),
                BackColor = Color.FromArgb(50, 100, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 8.5f),
                Cursor    = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ── Call Panel ───────────────────────────────────────────────────────
        private void BuildCallPanel()
        {
            pnlCall = new Panel
            {
                Location  = new Point(12, 60),
                Size      = new Size(670, 100),
                BackColor = Color.FromArgb(20, 60, 140),
                Padding   = new Padding(12)
            };
            RoundPanel(pnlCall);

            lblCallStatus = new Label
            {
                Text      = "📞  Çağrı Bekleniyor...",
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(180, 210, 255),
                Location  = new Point(15, 12),
                AutoSize  = true
            };

            lblCallerNumber = new Label
            {
                Text      = "",
                Font      = new Font("Segoe UI", 22f, FontStyle.Bold),
                ForeColor = Color.White,
                Location  = new Point(15, 38),
                AutoSize  = true
            };

            btnSimulateCall = new Button
            {
                Text      = "📲 Test Çağrısı",
                Location  = new Point(530, 30),
                Size      = new Size(125, 40),
                BackColor = Color.FromArgb(255, 165, 0),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f, FontStyle.Bold),
                Cursor    = Cursors.Hand
            };
            btnSimulateCall.FlatAppearance.BorderSize = 0;
            btnSimulateCall.Click += BtnSimulateCall_Click;

            pnlCall.Controls.AddRange(new Control[]
            {
                lblCallStatus, lblCallerNumber, btnSimulateCall
            });

            this.Controls.Add(pnlCall);
        }

        // ── Customer Panel ───────────────────────────────────────────────────
        private void BuildCustomerPanel()
        {
            pnlCustomer = new Panel
            {
                Location  = new Point(12, 172),
                Size      = new Size(670, 200),
                BackColor = Color.White,
                Padding   = new Padding(12)
            };
            RoundPanel(pnlCustomer);

            lblCustomerTitle = new Label
            {
                Text      = "👤  Müşteri Bilgisi",
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                Location  = new Point(15, 12),
                AutoSize  = true
            };

            lblName = MakeInfoLabel("—", 45, bold: true, size: 14f);
            lblAddress = MakeInfoLabel("Adres: —", 78);
            lblLastOrder = MakeInfoLabel("Son Sipariş: —", 108);
            lblNote = MakeInfoLabel("Not: —", 138);
            lblNote.ForeColor = Color.FromArgb(160, 80, 0);

            btnEditCustomer = new Button
            {
                Text      = "✏ Düzenle",
                Location  = new Point(480, 155),
                Size      = new Size(90, 32),
                BackColor = Color.FromArgb(30, 80, 160),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f),
                Cursor    = Cursors.Hand,
                Visible   = false
            };
            btnEditCustomer.FlatAppearance.BorderSize = 0;
            btnEditCustomer.Click += BtnEditCustomer_Click;

            btnOrderHistory = new Button
            {
                Text      = "📋 Geçmiş",
                Location  = new Point(580, 155),
                Size      = new Size(80, 32),
                BackColor = Color.FromArgb(80, 130, 200),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 9f),
                Cursor    = Cursors.Hand,
                Visible   = false
            };
            btnOrderHistory.FlatAppearance.BorderSize = 0;
            btnOrderHistory.Click += BtnOrderHistory_Click;

            pnlCustomer.Controls.AddRange(new Control[]
            {
                lblCustomerTitle, lblName, lblAddress,
                lblLastOrder, lblNote,
                btnEditCustomer, btnOrderHistory
            });

            this.Controls.Add(pnlCustomer);
        }

        private Label MakeInfoLabel(string text, int y, bool bold = false, float size = 10.5f)
        {
            return new Label
            {
                Text      = text,
                Font      = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = Color.FromArgb(40, 40, 60),
                Location  = new Point(15, y),
                Size      = new Size(640, 28),
                AutoEllipsis = true
            };
        }

        // ── Order Panel ──────────────────────────────────────────────────────
        private void BuildOrderPanel()
        {
            pnlOrder = new Panel
            {
                Location  = new Point(12, 384),
                Size      = new Size(670, 150),
                BackColor = Color.White,
                Padding   = new Padding(12)
            };
            RoundPanel(pnlOrder);

            var lblOrderTitle = new Label
            {
                Text      = "🛒  Hızlı Sipariş",
                Font      = new Font("Segoe UI", 12f, FontStyle.Bold),
                ForeColor = Color.FromArgb(30, 80, 160),
                Location  = new Point(15, 12),
                AutoSize  = true
            };

            btn1Damacana = MakeOrderButton("💧  1 Damacana", 15,  Color.FromArgb(0, 120, 215));
            btn2Damacana = MakeOrderButton("💧💧  2 Damacana", 230, Color.FromArgb(0, 90, 170));

            btn1Damacana.Click += (s, e) => PlaceOrder(1);
            btn2Damacana.Click += (s, e) => PlaceOrder(2);

            lblOrderResult = new Label
            {
                Text      = "",
                Font      = new Font("Segoe UI", 10f, FontStyle.Bold),
                ForeColor = Color.FromArgb(34, 139, 34),
                Location  = new Point(15, 115),
                Size      = new Size(640, 26),
                TextAlign = ContentAlignment.MiddleCenter
            };

            pnlOrder.Controls.AddRange(new Control[]
            {
                lblOrderTitle, btn1Damacana, btn2Damacana, lblOrderResult
            });

            this.Controls.Add(pnlOrder);
        }

        private Button MakeOrderButton(string text, int x, Color color)
        {
            var btn = new Button
            {
                Text      = text,
                Location  = new Point(x, 42),
                Size      = new Size(200, 65),
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font      = new Font("Segoe UI", 13f, FontStyle.Bold),
                Cursor    = Cursors.Hand,
                Enabled   = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        // ─── SIP Service ─────────────────────────────────────────────────────
        private void StartSipService()
        {
            try
            {
                _sipService = new SipService
                {
                    SipServer   = _sipSettings.Server,
                    SipPort     = _sipSettings.Port,
                    SipUsername = _sipSettings.Username,
                    SipPassword = _sipSettings.Password,
                    SipDomain   = _sipSettings.Domain
                };

                _sipService.IncomingCall += OnIncomingCall;
                _sipService.CallEnded    += OnCallEnded;
                _sipService.Start();

                SetSipStatus(true);
            }
            catch (Exception ex)
            {
                SetSipStatus(false);
                // SIP failure is non-fatal – app still works with simulate button
            }
        }

        private void SetSipStatus(bool connected)
        {
            if (lblSipStatus.InvokeRequired)
            {
                lblSipStatus.Invoke(new Action(() => SetSipStatus(connected)));
                return;
            }
            lblSipStatus.Text      = connected ? "● SIP: Bağlı" : "● SIP: Bağlı Değil";
            lblSipStatus.ForeColor = connected
                ? Color.FromArgb(100, 255, 100)
                : Color.FromArgb(255, 100, 100);
        }

        // ─── Incoming Call Handler ───────────────────────────────────────────
        private void OnIncomingCall(string number)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => OnIncomingCall(number)));
                return;
            }
            HandleIncomingCall(number);
        }

        private void OnCallEnded()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(OnCallEnded));
                return;
            }
            lblCallStatus.Text = "📞  Çağrı Bekleniyor...";
            lblCallerNumber.Text = "";
        }

        private void HandleIncomingCall(string number)
        {
            // Flash call panel
            pnlCall.BackColor = Color.FromArgb(200, 50, 50);
            lblCallStatus.Text   = "📞  ÇAĞRI GELİYOR!";
            lblCallerNumber.Text = number;

            // Reset color after 1 second
            var timer = new Timer { Interval = 1000 };
            timer.Tick += (s, e) =>
            {
                pnlCall.BackColor = Color.FromArgb(20, 60, 140);
                timer.Stop();
                timer.Dispose();
            };
            timer.Start();

            // Look up customer
            var customer = DatabaseManager.GetCustomerByPhone(number);
            if (customer == null)
            {
                // New customer
                lblCallStatus.Text = "📞  Yeni Numara – Kayıt Formu Açılıyor";
                ShowNewCustomerForm(number);
            }
            else
            {
                LoadCustomer(customer);
            }
        }

        // ─── Customer Display ────────────────────────────────────────────────
        private void LoadCustomer(Customer c)
        {
            _currentCustomer = c;

            lblCustomerTitle.Text = "👤  Kayıtlı Müşteri";
            lblName.Text          = c.FullName;
            lblAddress.Text       = $"📍 Adres: {(string.IsNullOrWhiteSpace(c.Address) ? "—" : c.Address)}";
            lblNote.Text          = $"📝 Not: {(string.IsNullOrWhiteSpace(c.Note) ? "—" : c.Note)}";

            var lastOrder = DatabaseManager.GetLastOrder(c.Id);
            lblLastOrder.Text = lastOrder != null
                ? $"🕐 Son Sipariş: {lastOrder.OrderDate:dd.MM.yyyy HH:mm}  –  {lastOrder.Quantity} Damacana"
                : "🕐 Son Sipariş: Yok";

            btnEditCustomer.Visible  = true;
            btnOrderHistory.Visible  = true;
            btn1Damacana.Enabled     = true;
            btn2Damacana.Enabled     = true;
            lblOrderResult.Text      = "";
        }

        private void ClearCustomer()
        {
            _currentCustomer = null;
            lblCustomerTitle.Text = "👤  Müşteri Bilgisi";
            lblName.Text          = "—";
            lblAddress.Text       = "Adres: —";
            lblLastOrder.Text     = "Son Sipariş: —";
            lblNote.Text          = "Not: —";
            btnEditCustomer.Visible = false;
            btnOrderHistory.Visible = false;
            btn1Damacana.Enabled    = false;
            btn2Damacana.Enabled    = false;
            lblOrderResult.Text     = "";
        }

        // ─── Order ───────────────────────────────────────────────────────────
        private void PlaceOrder(int quantity)
        {
            if (_currentCustomer == null) return;

            var order = new Order
            {
                CustomerId = _currentCustomer.Id,
                Quantity   = quantity,
                OrderDate  = DateTime.Now
            };

            DatabaseManager.SaveOrder(order);

            lblOrderResult.Text      = $"✔  Sipariş Kaydedildi: {quantity} Damacana  –  {DateTime.Now:HH:mm}";
            lblOrderResult.ForeColor = Color.FromArgb(34, 139, 34);

            // Refresh last order label
            lblLastOrder.Text = $"🕐 Son Sipariş: {DateTime.Now:dd.MM.yyyy HH:mm}  –  {quantity} Damacana";
        }

        // ─── Button Handlers ─────────────────────────────────────────────────
        private void BtnSimulateCall_Click(object sender, EventArgs e)
        {
            using (var dlg = new SimulateCallDialog())
            {
                if (dlg.ShowDialog(this) == DialogResult.OK)
                    HandleIncomingCall(dlg.PhoneNumber);
            }
        }

        private void BtnSettings_Click(object sender, EventArgs e)
        {
            using (var frm = new SettingsForm(_sipSettings))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    _sipSettings = frm.Result;
                    _sipService?.Stop();
                    _sipService?.Dispose();
                    StartSipService();
                }
            }
        }

        private void BtnEditCustomer_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;

            using (var frm = new NewCustomerForm(_currentCustomer.Phone))
            {
                // Pre-fill
                frm.Text = "Müşteri Düzenle";
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    var updated = frm.SavedCustomer;
                    updated.Id = _currentCustomer.Id;
                    DatabaseManager.UpdateCustomer(updated);
                    LoadCustomer(updated);
                }
            }
        }

        private void BtnOrderHistory_Click(object sender, EventArgs e)
        {
            if (_currentCustomer == null) return;
            using (var frm = new OrderHistoryForm(_currentCustomer.Id, _currentCustomer.FullName))
                frm.ShowDialog(this);
        }

        private void BtnAllOrders_Click(object sender, EventArgs e)
        {
            using (var frm = new AllOrdersForm())
                frm.ShowDialog(this);
        }

        private void BtnAllCustomers_Click(object sender, EventArgs e)
        {
            using (var frm = new AllCustomersForm())
            {
                if (frm.ShowDialog(this) == DialogResult.OK && frm.SelectedCustomer != null)
                    LoadCustomer(frm.SelectedCustomer);
            }
        }

        private void ShowNewCustomerForm(string phone)
        {
            using (var frm = new NewCustomerForm(phone))
            {
                if (frm.ShowDialog(this) == DialogResult.OK)
                {
                    int newId = DatabaseManager.SaveCustomer(frm.SavedCustomer);
                    frm.SavedCustomer.Id = newId;
                    LoadCustomer(frm.SavedCustomer);
                }
                else
                {
                    ClearCustomer();
                }
            }
        }

        // ─── Helpers ─────────────────────────────────────────────────────────
        private static void RoundPanel(Panel p)
        {
            // Simple border via Paint – no external libs needed
            p.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(200, 215, 240), 1))
                    e.Graphics.DrawRectangle(pen, 0, 0, p.Width - 1, p.Height - 1);
            };
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _sipService?.Stop();
            _sipService?.Dispose();
        }
    }
}
