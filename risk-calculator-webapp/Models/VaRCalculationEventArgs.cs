namespace risk_calculator_webapp.Models
{
    /// <summary>
    /// Event arguments for VaR calculation completed events.
    /// </summary>
    public class VaRCalculationEventArgs
    {
        public VaRCalculationResult Result { get; set; } = new();
    }
}
