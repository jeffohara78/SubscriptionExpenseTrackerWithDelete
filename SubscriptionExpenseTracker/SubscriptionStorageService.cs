using System.Text.Json;
using SubscriptionTracker.Models;

namespace SubscriptionTracker.Services;

public class SubscriptionStorageService
{
    private readonly string _filePath = "subscriptions.json";

    public List<Subscription> LoadSubscriptions()
    { 
        if (!File.Exists(_filePath))
            return new List<Subscription>();

        string json = File.ReadAllText(_filePath);

        return JsonSerializer.Deserialize<List<Subscription>>(json)
                ?? new List<Subscription>();
    }

    public void SaveSubscriptions(List<Subscription> subscriptions)
    {
        string json = JsonSerializer.Serialize(subscriptions, new JsonSerializerOptions
        { 
            WriteIndented = true
        });

        File.WriteAllText(_filePath, json);
    }

}