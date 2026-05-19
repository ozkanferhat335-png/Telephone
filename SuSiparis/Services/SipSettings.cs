namespace SuSiparis.Services
{
    public class SipSettings
    {
        public string Server   { get; set; } = "127.0.0.1";
        public int    Port     { get; set; } = 5060;
        public string Username { get; set; } = "";
        public string Password { get; set; } = "";
        public string Domain   { get; set; } = "";
    }
}
