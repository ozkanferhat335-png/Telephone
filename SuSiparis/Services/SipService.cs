using System;
using System.Net;
using System.Threading.Tasks;
using SIPSorcery.SIP;
using SIPSorcery.SIP.App;

namespace SuSiparis.Services
{
    /// <summary>
    /// Listens for incoming SIP calls and raises IncomingCall event with caller number.
    /// </summary>
    public class SipService : IDisposable
    {
        // ─── Events ──────────────────────────────────────────────────────────
        public event Action<string> IncomingCall;   // caller number
        public event Action         CallEnded;

        // ─── Fields ──────────────────────────────────────────────────────────
        private SIPTransport _transport;
        private SIPUserAgent  _userAgent;
        private bool          _disposed;

        // ─── Config ──────────────────────────────────────────────────────────
        public string SipServer   { get; set; } = "127.0.0.1";
        public int    SipPort     { get; set; } = 5060;
        public string SipUsername { get; set; } = "";
        public string SipPassword { get; set; } = "";
        public string SipDomain   { get; set; } = "";

        // ─── Start / Stop ────────────────────────────────────────────────────
        public void Start()
        {
            _transport = new SIPTransport();
            _transport.AddSIPChannel(new SIPUDPChannel(new IPEndPoint(IPAddress.Any, SipPort)));

            _userAgent = new SIPUserAgent(_transport, null);

            _userAgent.OnIncomingCall += async (ua, req) =>
            {
                string callerNumber = ExtractNumber(req.Header.From?.FromURI?.User);
                IncomingCall?.Invoke(callerNumber);

                // Auto-answer to keep the call alive (optional – can be ringing-only)
                var uas = _userAgent.AcceptCall(req);
                await _userAgent.Answer(uas, CreateMediaSession());
            };

            _userAgent.OnCallHungup += (dialog) =>
            {
                CallEnded?.Invoke();
            };

            // Register with SIP server if credentials provided
            if (!string.IsNullOrWhiteSpace(SipUsername))
                RegisterAsync().ConfigureAwait(false);
        }

        public void Stop()
        {
            _transport?.Shutdown();
        }

        // ─── Helpers ─────────────────────────────────────────────────────────
        private async Task RegisterAsync()
        {
            var regAgent = new SIPRegistrationUserAgent(
                _transport,
                SipUsername,
                SipPassword,
                SipDomain,
                120);

            regAgent.Start();
        }

        private VoIPMediaSession CreateMediaSession()
        {
            // Minimal audio session – no actual audio processing needed for caller-ID only
            return new VoIPMediaSession();
        }

        private string ExtractNumber(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "Bilinmiyor";
            // Strip leading + or country code if desired
            return raw.TrimStart('+');
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                Stop();
                _disposed = true;
            }
        }
    }
}
