namespace ClinicDesktop.Services
{
    public interface IConfiguration
    {
        string this[string key] { get; set; }
    }

    public class AppConfiguration : IConfiguration
    {
        private readonly Dictionary<string, string> _settings = new();

        public string this[string key]
        {
            get => _settings.ContainsKey(key) ? _settings[key] : string.Empty;
            set => _settings[key] = value;
        }

        public AppConfiguration()
        {
            this["ApiGatewayUrl"] = "http://localhost:5000";
        }
    }
}