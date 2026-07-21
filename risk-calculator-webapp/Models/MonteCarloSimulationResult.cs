namespace risk_calculator_webapp.Models
{
    /// <summary>
    /// Result of a Monte Carlo simulation run.
    /// </summary>
    public class MonteCarloSimulationResult
    {
        public int SimulationCount { get; set; }
        public decimal VaR95 { get; set; }
        public decimal VaR99 { get; set; }
        public decimal ExpectedReturn { get; set; }
        public long ExecutionTimeMs { get; set; }
        public DateTime Timestamp { get; set; }
    }
}
