namespace NaturalTimeFormatter.Models
{
    /// <summary>
    /// Settings that change how <see cref="NaturalTime"/> formatters phrase a time.
    /// </summary>
    public class NaturalTimeOptions
    {
        /// <summary>
        /// Culture name to format in, such as "ru" or "en-US". If null, the current UI culture is used.
        /// Only read by <see cref="NaturalTime.CreateFormatter(NaturalTimeOptions)"/>.
        /// </summary>
        public string? Language { get; set; }

        /// <summary>
        /// Length of the phrases. <see cref="NaturalTimeStyle.Short"/> always gives a number and
        /// an abbreviated unit, so <see cref="UseDayOfWeek"/> has no effect with it. Default Full.
        /// </summary>
        public NaturalTimeStyle Style { get; set; }

        /// <summary>
        /// When true, times 3 to 6 calendar days away are shown with the day of the week,
        /// such as "on Friday at 14:20" or "last Friday at 14:20", instead of "in 5 days" or
        /// "3 days ago". Default false.
        /// </summary>
        public bool UseDayOfWeek { get; set; }

        /// <summary>
        /// When set, times at least this far from the reference time are shown as a full date,
        /// such as "15 Mar 2024 at 10:00", instead of "2 years ago". Default null (never).
        /// </summary>
        public TimeSpan? AbsoluteDateAfter { get; set; }
    }
}
