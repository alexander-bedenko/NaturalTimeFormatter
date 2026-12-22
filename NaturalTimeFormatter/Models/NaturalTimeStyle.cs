namespace NaturalTimeFormatter.Models
{
    /// <summary>How long the phrases are.</summary>
    public enum NaturalTimeStyle
    {
        /// <summary>Full phrases: "5 minutes ago", "yesterday at 14:20".</summary>
        Full = 0,

        /// <summary>A number and an abbreviated unit: "5 min ago", "1 d ago".</summary>
        Short = 1,
    }
}
