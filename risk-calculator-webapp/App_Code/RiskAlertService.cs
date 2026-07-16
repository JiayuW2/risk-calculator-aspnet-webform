using System;
using System.Collections.Generic;
using Microsoft.Extensions.Caching.Memory;

namespace risk_calculator_webapp
{
    public class RiskAlertService
    {
        private const string ALERTS_SESSION_KEY = "RiskAlerts";
        private readonly IMemoryCache _cache;

        public RiskAlertService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public void AddAlert(string alertMessage)
        {
            var alerts = GetAlerts();
            alerts.Add(alertMessage);
            SetAlerts(alerts);
        }

        public List<string> GetAlerts()
        {
            if (!_cache.TryGetValue(ALERTS_SESSION_KEY, out List<string> alerts))
            {
                alerts = new List<string>();
                SetAlerts(alerts);
            }
            return alerts;
        }

        public void ClearAlerts()
        {
            _cache.Set(ALERTS_SESSION_KEY, new List<string>());
        }

        private void SetAlerts(List<string> alerts)
        {
            _cache.Set(ALERTS_SESSION_KEY, alerts);
        }
    }
}
