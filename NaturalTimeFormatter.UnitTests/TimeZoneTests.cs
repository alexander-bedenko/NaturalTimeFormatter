using System.Globalization;
using NaturalTimeFormatter.Models;

namespace NaturalTimeFormatter.UnitTests
{
    public class TimeZoneTests
    {
        private static string Format(string input, string reference, NaturalTimeOptions? options = null) =>
            NaturalTime.CreateFormatter(new CultureInfo("en"), options ?? new NaturalTimeOptions())
                .Format(Parse(input), Parse(reference));

        private static DateTimeOffset Parse(string value) => DateTimeOffset.Parse(value, CultureInfo.InvariantCulture);

        [Theory]
        // Yesterday 00:30 in UTC+3, but two dates back in UTC.
        [InlineData("2025-06-14T21:30:00Z", "2025-06-16T01:00:00+03:00", "yesterday at 00:30")]
        [InlineData("2025-06-15T00:30:00+03:00", "2025-06-16T01:00:00+03:00", "yesterday at 00:30")]
        // Negative offset, future.
        [InlineData("2025-06-17T03:00:00Z", "2025-06-15T21:00:00-05:00", "tomorrow at 22:00")]
        public void ShouldUseReferenceOffsetForDayAndTime(string input, string reference, string expected)
        {
            Assert.Equal(expected, Format(input, reference));
        }

        [Fact]
        public void ShouldUseReferenceOffsetForWeekdayAndFullDate()
        {
            Assert.Equal("last Thursday at 00:30",
                Format("2025-06-11T21:30:00Z", "2025-06-16T01:00:00+03:00", new NaturalTimeOptions { UseDayOfWeek = true }));
            Assert.Equal("1 Jan 2024 at 01:00",
                Format("2023-12-31T22:00:00Z", "2025-06-16T01:00:00+03:00", new NaturalTimeOptions { AbsoluteDateAfter = TimeSpan.FromDays(365) }));
        }

        [Theory]
        // One of the two is on the other side of a daylight saving change in zones that have one.
        [InlineData("2024-01-15T12:00:00Z")]
        [InlineData("2024-07-15T12:00:00Z")]
        public void ShouldUseLocalTimeWhenNoReferenceGiven(string input)
        {
            var formatter = NaturalTime.CreateFormatter(new CultureInfo("en"), new NaturalTimeOptions { AbsoluteDateAfter = TimeSpan.Zero });
            var local = TimeZoneInfo.ConvertTime(Parse(input), TimeZoneInfo.Local);
            Assert.Equal(local.ToString("d MMM yyyy 'at' HH:mm", new CultureInfo("en")), formatter.Format(Parse(input)));
        }

        [Fact]
        public void ShouldNotThrowForExtremeValues()
        {
            var formatter = NaturalTime.CreateFormatter(new CultureInfo("en"));
            var west = Parse("2025-06-15T12:00:00-05:00");
            var east = Parse("2025-06-15T12:00:00+05:00");
            Assert.EndsWith("years ago", formatter.Format(DateTimeOffset.MinValue, west));
            Assert.StartsWith("in ", formatter.Format(DateTimeOffset.MaxValue, east));
            Assert.EndsWith("years ago", formatter.Format(DateTimeOffset.MinValue));
            Assert.StartsWith("in ", formatter.Format(DateTimeOffset.MaxValue));
        }
    }
}
