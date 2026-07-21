using System.Collections.Generic;

namespace risk_calculator_webapp
{
    /// <summary>
    /// Scoped service that replaces ASP.NET Web Forms Session state (e.g. Session["LastSimulationResults"])
    /// and ViewState (e.g. ViewState["SimulationHistory"]) for per-circuit/per-user state in Blazor Server.
    /// </summary>
    public class SimulationStateService
    {
        public MonteCarloResult? LastSimulationResult { get; set; }

        public List<MonteCarloResult> SimulationHistory { get; set; } = new();

        /// <summary>
        /// Number of times the portfolio page has been viewed in this session.
        /// </summary>
        public int PortfolioViewCount { get; set; }

        /// <summary>
        /// Last time the portfolio page was viewed.
        /// </summary>
        public DateTime? LastPortfolioView { get; set; }

        /// <summary>
        /// Current portfolio data (symbol → value).
        /// </summary>
        public Dictionary<string, decimal> PortfolioData { get; set; } = new();

        /// <summary>
        /// Last time portfolio data was updated.
        /// </summary>
        public DateTime? PortfolioLastUpdated { get; set; }

        public void AddResult(MonteCarloResult result)
        {
            LastSimulationResult = result;
            SimulationHistory.Add(result);
        }

        public void ClearHistory()
        {
            LastSimulationResult = null;
            SimulationHistory.Clear();
        }
    }
}
