using System;
using System.Collections.Generic;
using System.Text.Json;
using Microsoft.AspNetCore.Http;

namespace risk_calculator_webapp
{
    public class RiskAlertService
    {
        private const string ALERTS_SESSION_KEY = "RiskAlerts";
        private readonly IHttpContextAccessor _httpContextAccessor;

        public RiskAlertService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public void AddAlert(string alertMessage)
        {
            var alerts = GetAlerts();
            alerts.Add(alertMessage);
            SetAlerts(alerts);
        }
        
        public List<string> GetAlerts()
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            List<string> alerts = null;
            if (session != null)
            {
                var json = session.GetString(ALERTS_SESSION_KEY);
                if (!string.IsNullOrEmpty(json))
                {
                    alerts = JsonSerializer.Deserialize<List<string>>(json);
                }
            }
            if (alerts == null)
            {
                alerts = new List<string>();
                SetAlerts(alerts);
            }
            return alerts;
        }
        
        public void ClearAlerts()
        {
            SetAlerts(new List<string>());
        }
        
        private void SetAlerts(List<string> alerts)
        {
            var session = _httpContextAccessor.HttpContext?.Session;
            if (session != null)
            {
                var json = JsonSerializer.Serialize(alerts);
                session.SetString(ALERTS_SESSION_KEY, json);
            }
        }
    }
}
