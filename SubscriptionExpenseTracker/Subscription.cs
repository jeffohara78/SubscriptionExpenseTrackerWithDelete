namespace SubscriptionTracker.Models;

public class Subscription
{ 
    public int Id { get; set; }

    public string Name { get; set; } = "";

    public string Category { get; set; } = "";

    public string RenewalFrequency { get; set; } = "";

    public string PriorityLevel { get; set; } = "";

    public string Status { get; set; } = "";

    public decimal Cost {  get; set; }

    public bool IsEssential { get; set; }

    public bool IsUsedOften { get; set; }

    public DateTime DateAdded { get; set; } = DateTime.Now;
}