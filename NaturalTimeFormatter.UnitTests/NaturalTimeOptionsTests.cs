using System.Globalization;
using NaturalTimeFormatter.Models;

namespace NaturalTimeFormatter.UnitTests
{
    public class NaturalTimeOptionsTests
    {
        // A Sunday.
        private static readonly DateTimeOffset Now = new(2025, 6, 15, 12, 0, 0, TimeSpan.Zero);

        private static string Format(string culture, TimeSpan offset, NaturalTimeOptions options) =>
            NaturalTime.CreateFormatter(new CultureInfo(culture), options).Format(Now + offset, Now);

        [Theory]
        [InlineData("ru", -3, "в прошлый четверг в 12:00")]
        [InlineData("ru", 2, "послезавтра в 12:00")]
        [InlineData("ru", -2, "позавчера в 12:00")]
        [InlineData("ru", -7, "неделю назад")]
        [InlineData("ru", 3, "в среду в 12:00")]
        [InlineData("ru", -5, "в прошлый вторник в 12:00")]
        [InlineData("en", 4, "on Thursday at 12:00")]
        [InlineData("de", 6, "am Samstag um 12:00")]
        [InlineData("pl", 3, "w środę o 12:00")]
        [InlineData("cs", -6, "minulé pondělí v 12:00")]
        [InlineData("fi", -5, "viime tiistaina klo 12.00")]
        [InlineData("uk", 5, "у п'ятницю о 12:00")]
        [InlineData("ja", 5, "金曜日の12:00")]
        [InlineData("et", 5, "on Friday at 12:00")]
        [InlineData("et", -3, "last Thursday at 12:00")]
        [InlineData("ru", 4, "в четверг в 12:00")]
        [InlineData("ru", -4, "в прошлую среду в 12:00")]
        [InlineData("cs", 3, "ve středu v 12:00")]
        [InlineData("fi", 3, "keskiviikkona klo 12.00")]
        [InlineData("sv", 4, "på torsdag kl. 12:00")]
        [InlineData("sv", -3, "i torsdags kl. 12:00")]
        [InlineData("pl", -4, "w zeszłą środę o 12:00")]
        [InlineData("uk", -4, "минулої середи о 12:00")]
        public void ShouldUseDayOfWeekWhenEnabled(string culture, int days, string expected)
        {
            var options = new NaturalTimeOptions { UseDayOfWeek = true };
            Assert.Equal(expected, Format(culture, TimeSpan.FromDays(days), options));
        }

        [Theory]
        [InlineData("en")] [InlineData("de")] [InlineData("fr")] [InlineData("es")] [InlineData("it")] [InlineData("nl")]
        [InlineData("pt")] [InlineData("sv")] [InlineData("fi")] [InlineData("tr")] [InlineData("ru")] [InlineData("uk")]
        [InlineData("be")] [InlineData("pl")] [InlineData("cs")] [InlineData("ja")] [InlineData("ko")] [InlineData("zh")]
        [InlineData("zh-Hant")] [InlineData("vi")] [InlineData("id")] [InlineData("hi")] [InlineData("ro")] [InlineData("hu")]
        public void ShouldPhraseEveryPastAndFutureWeekdayDifferently(string culture)
        {
            var formatter = NaturalTime.CreateFormatter(new CultureInfo(culture), new NaturalTimeOptions { UseDayOfWeek = true });
            var phrases = new HashSet<string>();
            for (var day = 0; day < 7; day++)
            {
                // Same weekday both times: 3 days before one reference, 4 days after the other.
                var target = Now.AddDays(day);
                phrases.Add(formatter.Format(target, target.AddDays(3)));
                phrases.Add(formatter.Format(target, target.AddDays(-4)));
            }

            Assert.Equal(14, phrases.Count);
            Assert.DoesNotContain(phrases, p => p.Contains("["));
        }

        [Fact]
        public void ShouldNotUseDayOfWeekByDefault()
        {
            Assert.Equal("3 дня назад", Format("ru", TimeSpan.FromDays(-3), new NaturalTimeOptions()));
        }

        [Fact]
        public void ShouldUseDayOfWeekByCalendarDayNotElapsedHours()
        {
            // Sunday 23:00 → Saturday 01:00: only 5 days 2 hours elapse, but it is 6 calendar days ahead.
            var reference = new DateTimeOffset(2025, 6, 15, 23, 0, 0, TimeSpan.Zero);
            var input = new DateTimeOffset(2025, 6, 21, 1, 0, 0, TimeSpan.Zero);
            var formatter = NaturalTime.CreateFormatter(new CultureInfo("en"), new NaturalTimeOptions { UseDayOfWeek = true });
            Assert.Equal("on Saturday at 01:00", formatter.Format(input, reference));
        }

        [Theory]
        [InlineData("en", -400, "11 May 2024 at 12:00")]
        [InlineData("de", -400, "11. Mai 2024 um 12:00")]
        [InlineData("ja", -400, "2024年5月11日 12:00")]
        [InlineData("en", 400, "20 Jul 2026 at 12:00")]
        [InlineData("en", -200, "6 months ago")]
        public void ShouldShowFullDateAfterThreshold(string culture, int days, string expected)
        {
            var options = new NaturalTimeOptions { AbsoluteDateAfter = TimeSpan.FromDays(365) };
            Assert.Equal(expected, Format(culture, TimeSpan.FromDays(days), options));
        }

        [Fact]
        public void ShouldKeepJustNowWithAnyThreshold()
        {
            var options = new NaturalTimeOptions { AbsoluteDateAfter = TimeSpan.Zero };
            Assert.Equal("just now", Format("en", TimeSpan.FromSeconds(-10), options));
        }

        [Fact]
        public void ShouldTakeCultureFromLanguageOption()
        {
            var formatter = NaturalTime.CreateFormatter(new NaturalTimeOptions { Language = "de" });
            Assert.Equal("vor 5 Minuten", formatter.Format(Now.AddMinutes(-5), Now));
        }

        [Fact]
        public void ShouldUseCurrentUICultureWhenLanguageIsNull()
        {
            var previous = CultureInfo.CurrentUICulture;
            try
            {
                CultureInfo.CurrentUICulture = new CultureInfo("ru");
                var formatter = NaturalTime.CreateFormatter(new NaturalTimeOptions());
                Assert.Equal("5 минут назад", formatter.Format(Now.AddMinutes(-5), Now));
            }
            finally
            {
                CultureInfo.CurrentUICulture = previous;
            }
        }
    }
}
