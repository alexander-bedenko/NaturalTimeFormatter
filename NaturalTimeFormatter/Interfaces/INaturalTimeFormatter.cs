namespace NaturalTimeFormatter.Interfaces
{
    /// <summary>
    /// Interface for formatting DateTimeOffset values into a natural language representation.
    /// </summary>
    public interface INaturalTimeFormatter
    {
        /// <summary>
        /// Describes <paramref name="inputTime"/> relative to <paramref name="referenceTime"/>.
        /// Days and clock times are given in the reference time's UTC offset,
        /// or in the local time zone when no reference is passed.
        /// </summary>
        /// <param name="inputTime">The time to describe, in any UTC offset.</param>
        /// <param name="referenceTime">The time to compare with. If null, the current local time.</param>
        string Format(DateTimeOffset inputTime, DateTimeOffset? referenceTime = null);
    }
}
