using Microsoft.AspNetCore.Http;
using System.Text;

namespace ClinicWebSite.Services
{
    public class SessionService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private const string PatientIdKey = "PatientId";
        private const string PatientPhoneKey = "PatientPhone";
        private const string PatientNameKey = "PatientName";

        public SessionService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void SetPatient(Guid patientId, string phone, string name)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                session.SetString(PatientIdKey, patientId.ToString());
                session.SetString(PatientPhoneKey, phone);
                session.SetString(PatientNameKey, name);
            }
        }

        public Guid? GetPatientId()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                var idString = session.GetString(PatientIdKey);
                if (!string.IsNullOrEmpty(idString) && Guid.TryParse(idString, out var id))
                {
                    return id;
                }
            }
            return null;
        }

        public string GetPatientPhone()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            return session?.GetString(PatientPhoneKey) ?? string.Empty;
        }

        public string GetPatientName()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            return session?.GetString(PatientNameKey) ?? string.Empty;
        }

        public bool IsLoggedIn()
        {
            return GetPatientId().HasValue;
        }

        public void Logout()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            session?.Clear();
        }
    }
}