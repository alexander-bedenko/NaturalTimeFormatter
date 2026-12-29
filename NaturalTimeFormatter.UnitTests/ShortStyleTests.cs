using System.Globalization;
using NaturalTimeFormatter.Models;

namespace NaturalTimeFormatter.UnitTests
{
    public class ShortStyleTests
    {
        private static readonly DateTimeOffset Now = new(2025, 6, 15, 12, 0, 0, TimeSpan.Zero);

        // One distance per unit, then the counts that need other plural forms.
        private static readonly double[] Days = { 5 / 1440.0, 5 / 24.0, 5, 21, 150, 5 * 365, 1 / 1440.0, 1 / 24.0, 1, 7, 30, 365, 2, 14, 60, 2 * 365, 21 * 365 };

        private static string Format(string culture, TimeSpan offset, NaturalTimeOptions? options = null)
        {
            options ??= new NaturalTimeOptions();
            options.Style = NaturalTimeStyle.Short;
            return NaturalTime.CreateFormatter(new CultureInfo(culture), options).Format(Now + offset, Now);
        }

        [Theory]
        [InlineData("en", -5, "5 min ago")]
        [InlineData("en", 120, "in 2 h")]
        [InlineData("en", -1439, "23 h ago")]
        [InlineData("en", -1440, "1 d ago")]
        [InlineData("en", -2 * 1440, "2 d ago")]
        [InlineData("en", 7 * 1440, "in 1 wk")]
        [InlineData("en", -30 * 1440, "1 mo ago")]
        [InlineData("en", -362 * 1440, "1 yr ago")]
        [InlineData("et", -5, "5 min ago")]
        [InlineData("ru", -5, "5 мин. назад")]
        [InlineData("ru", 120, "через 2 ч")]
        [InlineData("ru", -365 * 1440, "1 г. назад")]
        [InlineData("ru", -2 * 365 * 1440, "2 г. назад")]
        [InlineData("ru", -5 * 365 * 1440, "5 л. назад")]
        [InlineData("de", -1440, "vor 1 Tag")]
        [InlineData("de", -3 * 1440, "vor 3 Tagen")]
        [InlineData("fr", 365 * 1440, "dans 1 an")]
        [InlineData("pl", 1440, "za 1 dzień")]
        [InlineData("pl", -2 * 365 * 1440, "2 lata temu")]
        [InlineData("cs", -1440, "před 1 dnem")]
        [InlineData("cs", 3 * 1440, "za 3 dny")]
        [InlineData("cs", 5 * 1440, "za 5 dní")]
        [InlineData("ja", -5, "5分前")]
        [InlineData("zh", 120, "2 小时后")]
        public void ShouldFormatShort(string culture, int minutes, string expected)
        {
            Assert.Equal(expected, Format(culture, TimeSpan.FromMinutes(minutes)));
        }

        [Theory]
        [InlineData("de")] [InlineData("fr")] [InlineData("es")] [InlineData("it")] [InlineData("nl")] [InlineData("pt")]
        [InlineData("sv")] [InlineData("fi")] [InlineData("tr")] [InlineData("ru")] [InlineData("uk")] [InlineData("be")]
        [InlineData("pl")] [InlineData("cs")] [InlineData("ja")] [InlineData("ko")] [InlineData("zh")]
        [InlineData("zh-Hant")] [InlineData("vi")] [InlineData("id")] [InlineData("hi")] [InlineData("ro")] [InlineData("hu")]
        public void ShouldTranslateEveryUnit(string culture)
        {
            foreach (var days in Days)
            {
                foreach (var sign in new[] { -1, 1 })
                {
                    var offset = TimeSpan.FromMinutes(Math.Round(days * 1440) * sign);
                    var phrase = Format(culture, offset);
                    Assert.DoesNotContain("[", phrase);
                    // A missing translation would fall back to English.
                    Assert.NotEqual(Format("en", offset), phrase);
                }
            }
        }

        [Fact]
        public void ShouldKeepJustNow()
        {
            Assert.Equal("just now", Format("en", TimeSpan.FromSeconds(-30)));
        }

        [Fact]
        public void ShouldCombineWithOtherOptions()
        {
            Assert.Equal("3 d ago", Format("en", TimeSpan.FromDays(-3), new NaturalTimeOptions { UseDayOfWeek = true }));
            Assert.Equal("11 May 2024 at 12:00",
                Format("en", TimeSpan.FromDays(-400), new NaturalTimeOptions { AbsoluteDateAfter = TimeSpan.FromDays(365) }));
        }
    }
}
