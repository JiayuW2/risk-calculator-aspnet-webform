namespace risk_calculator_webapp.Models
{
    /// <summary>
    /// Result of a VaR calculation.
    /// </summary>
    public class VaRCalculationResult
    {
        public string Symbol { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public decimal VaR { get; set; }
        public decimal CreditRisk { get; set; }
        public string RiskLevel { get; set; } = string.Empty;
        public DateTime CalculatedAt { get; set; }
    }
}
