using SubscriptionTracker.Models;
using SubscriptionTracker.Services;

namespace SubscriptionTracker;

public class AppManager
{
    private readonly SubscriptionAnalysisService _analysisService;
    private readonly SubscriptionStorageService _storageService;

    private List<Subscription> _subscriptions;
    private int _nextSubscriptionId;

    public AppManager()
    { 
        _analysisService = new SubscriptionAnalysisService();
        _storageService = new SubscriptionStorageService();

        _subscriptions = _storageService.LoadSubscriptions();

        _nextSubscriptionId = _subscriptions.Count > 0
            ? _subscriptions.Max(s => s.Id) + 1
            : 1001;
    }

    public void Run()
    {
        bool running = true;

        while (running)
        {
            Console.Clear();
            ShowHeader("Subscription Expense Tracker");

            Console.WriteLine("1. Add New Subscription");
            Console.WriteLine("2. View All Subscriptions");
            Console.WriteLine("3. View Subscription Details");
            Console.WriteLine("4. View Spending Dashboard");
            Console.WriteLine("5. Delete Subscription");
            Console.WriteLine("6. Exit");
            Console.WriteLine();

            Console.Write("Choose an option: ");
            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1":
                    AddSubscription();
                    break;
                case "2":
                    ViewAllSubscriptions();
                    break;
                case "3":
                    ViewSubscriptionDetailsMenu();
                    break;
                case "4":
                    ViewDashboard();
                    break;
                case "5":
                    DeleteSubscription();
                    break;
                case "6":
                    _storageService.SaveSubscriptions(_subscriptions);
                    running = false;
                    break;
                default:
                    ReturnToMainMenu("Invalid option. Please choose 1 through 6.");
                    break;
            }
        }
    }

    private void AddSubscription()
    {
        Console.Clear();
        ShowHeader("Add New Subscription");

        Console.Write("Subscription name: ");
        string name = Console.ReadLine() ?? "";

        Console.Write("Category: ");
        string category = Console.ReadLine() ?? "";

        Console.Write("Monthly cost, or 0 to return: ");
        decimal cost = ReadDecimalOrReturn();

        if (cost == 0)
            return;

        Console.Write("Renewal Frequency: ");
        string renewalFrequency = Console.ReadLine() ?? "";

        Console.Write("Is this subscription essential? yes/no or 0 to return: ");
        bool isEssential = ReadYesNoOrReturn();

        Console.Write("Do you use it often? yes/no or 0 to return: ");
        bool isUsedOften = ReadYesNoOrReturn();

        string priority = _analysisService.DeterminePriority(isEssential, isUsedOften, cost);

        Subscription subscription = new Subscription
        {
            Id = _nextSubscriptionId++,
            Name = name,
            Category = category,
            Cost = cost,
            RenewalFrequency = renewalFrequency,
            IsEssential = isEssential,
            IsUsedOften = isUsedOften,
            PriorityLevel = priority,
            DateAdded = DateTime.Now
        };

        _subscriptions.Add(subscription);
        _storageService.SaveSubscriptions(_subscriptions);

        Console.Clear();
        ShowHeader("Subscription added");

        Console.WriteLine($"Subscription ID: {subscription.Id}");
        Console.WriteLine($"Name: {subscription.Name}");
        Console.WriteLine($"Priority: {subscription.PriorityLevel}");
        Console.WriteLine();
        Console.WriteLine(_analysisService.ExplainPriority(subscription.PriorityLevel));

        ReturnToMainMenu();
    }

    private void ViewAllSubscriptions()
    {
        Console.Clear();
        ShowHeader("All Subscriptions");

        if (_subscriptions.Count == 0)
        {
            ReturnToMainMenu("No subscriptions have been added yet.");
            return;
        }

        foreach (Subscription subscription in _subscriptions)
        {
            Console.WriteLine("----------------------------------------");
            Console.WriteLine($"ID:       {subscription.Id}");
            Console.WriteLine($"Name:     {subscription.Name}");
            Console.WriteLine($"Category: {subscription.Category}");
            Console.WriteLine($"Cost:     {subscription.Cost}");
            Console.WriteLine($"Priority: {subscription.PriorityLevel}");
            Console.WriteLine($"Status:   {subscription.Status}");
            Console.WriteLine("----------------------------------------");
            Console.WriteLine();

        }

        ReturnToMainMenu();
    }

    private void ViewSubscriptionDetailsMenu()
    {
        Console.Clear();
        ShowHeader("View Subscription Details");

        if (_subscriptions.Count == 0)
        {
            ReturnToMainMenu("No subscriptions are available.");
            return;
        }

        Console.WriteLine("Choose a Subscription ID to view full details.");
        Console.WriteLine("Enter 0 to return to the main menu.");
        Console.WriteLine();

        foreach (Subscription subscription in _subscriptions)
        {
            Console.WriteLine($"ID: {subscription.Id} | {subscription.Name} | {subscription.PriorityLevel}");
        }

        Console.WriteLine();
        Console.Write("Enter Subscription ID: ");

        int selectedId = ReadNumberOrReturn();

        if (selectedId == 0)
            return;

        Subscription? selectedSubscription =
            _subscriptions.FirstOrDefault(s => s.Id == selectedId);

        if (selectedSubscription == null)
        {
            ReturnToMainMenu("Subscription ID not found.");
            return;
        }

        ShowSubscriptionDetails(selectedSubscription);
    }

    private void ShowSubscriptionDetails(Subscription subscription)
    {
        Console.Clear();
        ShowHeader($"Subscription Details #{subscription.Id}");

        Console.WriteLine($"Name:              {subscription.Name}");
        Console.WriteLine($"Category:          {subscription.Category}");
        Console.WriteLine($"Cost:              ${subscription.Cost}");
        Console.WriteLine($"Renewal Frequency: {subscription.RenewalFrequency}");
        Console.WriteLine($"Essential:         {FormatBool(subscription.IsEssential)}");
        Console.WriteLine($"Used Often:        {FormatBool(subscription.IsUsedOften)}");
        Console.WriteLine($"Priority:          {subscription.PriorityLevel}");
        Console.WriteLine($"Status:            {subscription.Status}");
        Console.WriteLine($"Date Added:        {subscription.DateAdded}");
        Console.WriteLine();
        Console.WriteLine(_analysisService.ExplainPriority(subscription.PriorityLevel));

        ReturnToMainMenu();
    }

    private void ViewDashboard()
    {
        Console.Clear();
        ShowHeader("Spending Dashboard");

        if (_subscriptions.Count == 0)
        {
            ReturnToMainMenu("No dashboard data is available yet.");
            return;
        }

        decimal totalMonthlyCost = _subscriptions.Sum(s => s.Cost);
        decimal estimatedYearlyCost = totalMonthlyCost * 12;

        int keepCount = _subscriptions.Count(s => s.PriorityLevel == "Keep");
        int reviewCount = _subscriptions.Count(s => s.PriorityLevel == "Review");
        int cancelCandidateCount = _subscriptions.Count(s => s.PriorityLevel == "Cancel Candidate");

        Console.WriteLine("Spending Summary");
        Console.WriteLine("----------------");
        Console.WriteLine($"Monthly Total: ${totalMonthlyCost}");
        Console.WriteLine($"Yearly Estimate: ${estimatedYearlyCost}");
        Console.WriteLine();

        Console.WriteLine("Priority Summary");
        Console.WriteLine("----------------");
        Console.WriteLine($"Keep:              {keepCount}");
        Console.WriteLine($"Review:            {reviewCount}");
        Console.WriteLine($"Cancel Candidates: {cancelCandidateCount}");
        Console.WriteLine();

        if (cancelCandidateCount > 0)
        {
            Console.WriteLine("You may have subscriptions worth reviewing for cancellation.");
        }
        else
        {
            Console.WriteLine("No obvious cancellation candidates were found.");
        }

        ReturnToMainMenu();
    }

    // Updated: 06/22/2026
    // Allows the user to delete a subscription by ID when it is no longer active.
    private void DeleteSubscription()
    {
        Console.Clear();
        ShowHeader("Delete Subscription");

        if (_subscriptions.Count == 0)
        {
            ReturnToMainMenu("No subscriptions are available to delete.");
            return;
        }

        Console.WriteLine("Choose the Subscription ID you want to delete.");
        Console.WriteLine("Enter 0 to return to the Main Menu.");
        Console.WriteLine();

        foreach (Subscription subscription in _subscriptions)
        {
            Console.WriteLine($"ID: {subscription.Id} | {subscription.Name} | ${subscription.Cost} | {subscription.Status}");
        }

        Console.WriteLine();
        Console.Write("Enter Subscription ID to delete, or 0 to return to Main Menu: ");

        int selectedId = ReadNumberOrReturn();

        if (selectedId == 0)
            return;

        Subscription? subscriptionToDelete =
            _subscriptions.FirstOrDefault(s => s.Id == selectedId);

        if (subscriptionToDelete == null)
        {
            ReturnToMainMenu("Subscription ID not found.");
            return;
        }

        Console.WriteLine();
        Console.WriteLine($"You selected: {subscriptionToDelete.Name}");
        Console.WriteLine("Are you sure you want to delete this subscription? yes/no");
        Console.Write("Choice: ");

        bool confirmDelete = ReadYesNoOrReturn();

        if (!confirmDelete)
        {
            ReturnToMainMenu("Delete canceled.");
            return;
        }

        _subscriptions.Remove(subscriptionToDelete);
        _storageService.SaveSubscriptions(_subscriptions);

        ReturnToMainMenu("Subscription deleted successfully.");
    }

    private void ShowHeader(string title)
    {
        Console.WriteLine("========================================");
        Console.WriteLine(title.ToUpper());
        Console.WriteLine("========================================");
        Console.WriteLine();
    }

    private int ReadNumberOrReturn()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (input == "0")
                return 0;

            if (int.TryParse(input,out int number))
                return number;

            Console.Write("Please enter a valid number, or 0 to return: ");
        }
    }

    private decimal ReadDecimal()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (decimal.TryParse(input, out decimal number))
                return number;

            Console.Write("Please enter a valid dollar amount: ");
        }
    }

    // Updated: 06/22/2026
    // Allows yes/no questions to also accept 0 for returning to the Main Menu.
    private bool ReadYesNoOrReturn()
    {
        while (true)
        {
            string input = (Console.ReadLine() ?? "").Trim().ToLower();

            if (input == "0")
                return false;

            if (input == "yes" || input == "y")
                return true;

            if (input == "no" || input == "n")
                return false;

            Console.Write("Please enter yes, no, or 0 to return: ");
        }
    }

    private void ReturnToMainMenu(string message = "")
    {
        if (!string.IsNullOrWhiteSpace(message))
        { 
            Console.WriteLine(message);
            Console.WriteLine();
        }

        Console.WriteLine("Enter 0 to return to the main menu.");

        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (input == "0")
                return;

            Console.Write("Please enter a 0 to return: ");
        }
    }

    // Updated: 06/22/2026
    // Allows decimal input while giving the user a 0 escape option.
    private decimal ReadDecimalOrReturn()
    {
        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (input == "0")
                return 0;

            if (decimal.TryParse(input, out decimal number))
                return number;

            Console.Write("Please enter a valid dollar amount, or 0 to return: ");
        }
    }

    // Updated: 06/22/2026
    // Converts true/false values into user-friendly Yes/No text.
    private string FormatBool(bool value)
    {
        return value ? "Yes" : "No";
    }
}