using System.Globalization;
using System.Resources;
using NaturalTimeFormatter.Models;

namespace NaturalTimeFormatter.UnitTests
{
    public class LanguageTests
    {
        private static readonly DateTimeOffset Now = new(2025, 6, 15, 12, 0, 0, TimeSpan.Zero);

        private static string Format(string culture, int minutes, NaturalTimeStyle style = NaturalTimeStyle.Full) =>
            NaturalTime.CreateFormatter(new CultureInfo(culture), new NaturalTimeOptions { Style = style }).Format(Now.AddMinutes(minutes), Now);

        [Theory]
        [InlineData("zh-TW", -5, "5 分鐘前")]
        [InlineData("zh-HK", 120, "2 小時後")]
        [InlineData("zh-Hant", -14 * 1440, "2 週前")]
        [InlineData("zh-CN", -5, "5 分钟前")]
        [InlineData("zh-SG", 120, "2 小时后")]
        [InlineData("zh", -30 * 1440, "一个月前")]
        [InlineData("zh-TW", 30 * 1440, "一個月後")]
        [InlineData("vi-VN", -5, "5 phút trước")]
        [InlineData("vi", 1440, "ngày mai lúc 12:00")]
        [InlineData("id-ID", -5, "5 menit yang lalu")]
        [InlineData("id", 120, "dalam 2 jam")]
        [InlineData("hi-IN", -120, "2 घंटे पहले")]
        [InlineData("hi", 60, "एक घंटे में")]
        [InlineData("hu-HU", -5, "5 perccel ezelőtt")]
        [InlineData("hu", 5, "5 perc múlva")]
        [InlineData("hu", -1440, "tegnap 12:00-kor")]
        [InlineData("ro-RO", -1, "acum un minut")]
        [InlineData("ro", -2, "acum 2 minute")]
        [InlineData("ro", -19, "acum 19 minute")]
        [InlineData("ro", -20, "acum 20 de minute")]
        [InlineData("ro", 21 * 60, "peste 21 de ore")]
        [InlineData("ro", -100 * 365 * 1440, "acum 100 de ani")]
        [InlineData("ro", -101 * 365 * 1440, "acum 101 ani")]
        public void ShouldFormatFull(string culture, int minutes, string expected)
        {
            Assert.Equal(expected, Format(culture, minutes));
        }

        [Theory]
        [InlineData("zh-TW", -120, "2 小時前")]
        [InlineData("vi", 120, "2 giờ nữa")]
        [InlineData("id", -5, "5 mnt lalu")]
        [InlineData("hi", -120, "2 घं॰ पहले")]
        [InlineData("hu", -5, "5 perce")]
        [InlineData("ro", -1440, "acum 1 zi")]
        [InlineData("ro", 3 * 1440, "peste 3 zile")]
        [InlineData("ro", -20 * 365 * 1440, "acum 20 de ani")]
        public void ShouldFormatShort(string culture, int minutes, string expected)
        {
            Assert.Equal(expected, Format(culture, minutes, NaturalTimeStyle.Short));
        }

        [Theory]
        [InlineData("en")] [InlineData("de")] [InlineData("fr")] [InlineData("es")] [InlineData("it")] [InlineData("nl")]
        [InlineData("pt")] [InlineData("sv")] [InlineData("fi")] [InlineData("tr")] [InlineData("ru")] [InlineData("uk")]
        [InlineData("be")] [InlineData("pl")] [InlineData("cs")] [InlineData("ja")] [InlineData("ko")] [InlineData("zh")]
        [InlineData("zh-Hant")] [InlineData("vi")] [InlineData("id")] [InlineData("hi")] [InlineData("ro")] [InlineData("hu")]
        public void ShouldTranslateEveryKey(string culture)
        {
            var resources = new ResourceManager("NaturalTimeFormatter.Resources.NaturalTimeFormatter", typeof(NaturalTime).Assembly);
            var own = resources.GetResourceSet(new CultureInfo(culture), true, false);
            Assert.NotNull(own);

            foreach (System.Collections.DictionaryEntry entry in resources.GetResourceSet(CultureInfo.InvariantCulture, true, false)!)
            {
                var key = (string)entry.Key;
                Assert.False(string.IsNullOrEmpty(own!.GetString(key)), $"{culture} has no {key}");
            }
        }
    }
}
