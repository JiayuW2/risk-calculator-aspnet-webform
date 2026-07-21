namespace risk_calculator_webapp.Models
{
    /// <summary>
    /// Event arguments for portfolio data loaded events.
    /// Migrated from risk_calculator_webapp.Controls.PortfolioDataEventArgs.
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
