namespace PulseGEO.ViewModels.Subscription;

public class SubscriptionViewModel
{
    public string OrganizationName { get; set; } = string.Empty;
    public string ActiveTier { get; set; } = "Free Trial";
    public IList<SubscriptionPlan> Plans { get; set; } = new List<SubscriptionPlan>();
}

public class SubscriptionPlan
{
    public string Name { get; set; } = string.Empty;
    public decimal MonthlyPriceInr { get; set; }
    public string FormattedPrice { get; set; } = string.Empty;
    public IList<string> Features { get; set; } = new List<string>();
    public bool IsCurrent { get; set; }
}
