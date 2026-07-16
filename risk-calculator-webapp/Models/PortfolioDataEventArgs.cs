namespace risk_calculator_webapp.Models
{
    /// <summary>
    /// Event arguments passed when portfolio data is loaded.
    /// </summary>
    public class PortfolioDataEventArgs
    {
        public decimal TotalValue { get; set; }
        public decimal TotalVaR { get; set; }
        public decimal RiskRatio { get; set; }
        public Dictionary<string, decimal> Holdings { get; set; } = new();
        public DateTime LastUpdated { get; set; }
    }
}
