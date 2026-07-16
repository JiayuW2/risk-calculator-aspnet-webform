namespace risk_calculator_webapp.Models
{
    /// <summary>
    /// Result DTO for VaR calculations.
    /// </summary>
    public class VaRCalculationResult
    {
        public string Symbol { get; set; } = "";
        public decimal Amount { get; set; }
        public decimal VaR { get; set; }
        public decimal CreditRisk { get; set; }
        public string RiskLevel { get; set; } = "";
        public DateTime CalculatedAt { get; set; }
    }
}
