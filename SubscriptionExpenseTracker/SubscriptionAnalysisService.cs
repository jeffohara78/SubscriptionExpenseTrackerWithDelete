namespace SubscriptionTracker.Services;

public class SubscriptionAnalysisService
{
    public string DeterminePriority(bool isEssential, bool isUsedOften, decimal cost)
    {
        if (isEssential && isUsedOften)
            return "Keep";

        if (isEssential)
            return "Review";

        if (!isUsedOften && cost >= 20)
            return "Cancel Candidate";

        if (!isUsedOften)
            return "Review";

        return "Keep";
    }

    public string ExplainPriority(string priority)
    {
        if (priority == "Keep")
            return "This subscription appears useful enough to keep.";

        if (priority == "Review")
            return "This subscription may still be useful, but is should be reviewed.";

        return "This subscription may be a good candidate to cancel or replace.";
    }
}