using System.Globalization;
using System.Resources;
using NaturalTimeFormatter.Interfaces;
using NaturalTimeFormatter.Models;

namespace NaturalTimeFormatter
{
    public class LocalizedNaturalTimeFormatter : INaturalTimeFormatter
    {
        private static readonly ResourceManager _resources =
            new ResourceManager("NaturalTimeFormatter.Resources.NaturalTimeFormatter", typeof(LocalizedNaturalTimeFormatter).Assembly);

        private readonly CultureInfo _culture;
        private readonly Func<int, string?> _pluralForm;
        private readonly bool _short;
        private readonly bool _useDayOfWeek;
        private readonly TimeSpan? _absoluteDateAfter;

        public LocalizedNaturalTimeFormatter(CultureInfo culture)
            : this(culture, null)
        {
        }

        public LocalizedNaturalTimeFormatter(CultureInfo culture, NaturalTimeOptions? options)
        {
            _culture = culture ?? throw new ArgumentNullException(nameof(culture));
            _pluralForm = GetPluralRule(culture);
            _short = options?.Style == NaturalTimeStyle.Short;
            _useDayOfWeek = options?.UseDayOfWeek ?? false;
            _absoluteDateAfter = options?.AbsoluteDateAfter;
        }

        private string _(string key) => _resources.GetString(key, _culture) ?? $"[{key}]";

        /// <summary>
        /// Picks the grammatically correct plural variant ("Key_One", "Key_Few"),
        /// falling back to the base key (the "many" form) when no variant exists.
        /// </summary>
        private string Plural(string key, int count)
        {
            var form = _pluralForm(count);
            var template = form is null ? null : _resources.GetString($"{key}_{form}", _culture);
            return string.Format(template ?? _(key), count);
        }

        private static Func<int, string?> GetPluralRule(CultureInfo culture)
        {
            var language = culture.Name.Split('-')[0].ToLowerInvariant();
            switch (language)
            {
                case "ru":
                case "be":
                case "uk":
                    return n =>
                    {
                        var mod10 = n % 10;
                        var mod100 = n % 100;
                        if (mod10 == 1 && mod100 != 11) return "One";
                        if (mod10 is >= 2 and <= 4 && mod100 is < 12 or > 14) return "Few";
                        return null;
                    };
                case "pl":
                    return n =>
                    {
                        if (n == 1) return "One";
                        var mod10 = n % 10;
                        var mod100 = n % 100;
                        if (mod10 is >= 2 and <= 4 && mod100 is < 12 or > 14) return "Few";
                        return null;
                    };
                case "cs":
                case "sk":
                    return n => n switch
                    {
                        1 => "One",
                        >= 2 and <= 4 => "Few",
                        _ => null
                    };
                case "ro":
                    // "5 minute" and "105 minute", but "20 de minute".
                    return n => n == 1 ? "One" : n % 100 is >= 1 and <= 19 ? "Few" : null;
                default:
                    return n => n == 1 ? "One" : null;
            }
        }

        /// <summary>
        /// Like ToOffset, but returns the value unchanged where ToOffset would throw
        /// (within hours of DateTimeOffset.MinValue or MaxValue).
        /// </summary>
        private static DateTimeOffset ToOffsetOrSame(DateTimeOffset value, TimeSpan offset)
        {
            var ticks = value.UtcTicks + offset.Ticks;
            return ticks < DateTime.MinValue.Ticks || ticks > DateTime.MaxValue.Ticks
                ? value
                : value.ToOffset(offset);
        }

        private string FormatShort(TimeSpan distance, bool isFuture)
        {
            var days = distance.TotalDays;
            var (unit, count) =
                distance.TotalMinutes < 60 ? ("Minutes", distance.TotalMinutes) :
                distance.TotalHours < 24 ? ("Hours", distance.TotalHours) :
                days < 7 ? ("Days", days) :
                days < 30 ? ("Weeks", days / 7) :
                days < 360 ? ("Months", days / 30) :
                ("Years", Math.Max(1, days / 365));

            return Plural(isFuture ? $"ShortIn{unit}" : $"Short{unit}Ago", (int)count);
        }

        public string Format(DateTimeOffset inputTime, DateTimeOffset? referenceTime = null)
        {
            // Calendar days and clock times only make sense in one time zone: the reference's.
            // For the local zone, ToLocalTime also applies the daylight saving rules of the input's date.
            inputTime = referenceTime.HasValue
                ? ToOffsetOrSame(inputTime, referenceTime.Value.Offset)
                : inputTime.ToLocalTime();
            referenceTime ??= DateTimeOffset.Now;
            var delta = inputTime - referenceTime.Value;
            var isFuture = delta.TotalSeconds > 0;
            var absDelta = delta.Duration();

            if (absDelta.TotalSeconds < 60)
            {
                return _("JustNow");
            }

            if (_absoluteDateAfter.HasValue && absDelta >= _absoluteDateAfter.Value)
            {
                return inputTime.ToString(_("DateTimeFormat"), _culture);
            }

            if (_short)
            {
                return FormatShort(absDelta, isFuture);
            }

            if (absDelta.TotalMinutes < 60)
            {
                var minutes = (int)absDelta.TotalMinutes;
                if (minutes == 1)
                    return _(isFuture ? "InMinute" : "MinuteAgo");
                return Plural(isFuture ? "InMinutes" : "MinutesAgo", minutes);
            }

            if (absDelta.TotalHours < 24)
            {
                var hours = (int)absDelta.TotalHours;
                if (hours == 1)
                    return _(isFuture ? "InHour" : "HourAgo");
                return Plural(isFuture ? "InHours" : "HoursAgo", hours);
            }

            var inputDate = inputTime.Date;
            var referenceDate = referenceTime.Value.Date;
            var time = inputTime.ToString("HH:mm", _culture);

            if (inputDate == referenceDate)
                return string.Format(_("TodayAt"), time);

            if (inputDate == referenceDate.AddDays(-1))
                return string.Format(_("YesterdayAt"), time);

            if (inputDate == referenceDate.AddDays(-2))
                return string.Format(_("DayBeforeYesterdayAt"), time);

            if (inputDate == referenceDate.AddDays(1))
                return string.Format(_("TomorrowAt"), time);

            if (inputDate == referenceDate.AddDays(2))
                return string.Format(_("DayAfterTomorrowAt"), time);

            if (_useDayOfWeek && Math.Abs((inputDate - referenceDate).TotalDays) < 7)
                return string.Format(_($"{(isFuture ? "DayOfWeekAt" : "LastDayOfWeekAt")}_{inputTime.DayOfWeek}"), time);

            if (absDelta.TotalDays < 7)
            {
                var days = (int)absDelta.TotalDays;
                return Plural(isFuture ? "InDays" : "DaysAgo", days);
            }

            if (absDelta.TotalDays < 30)
            {
                var weeks = (int)(absDelta.TotalDays / 7);
                if (weeks == 1)
                    return _(isFuture ? "InWeek" : "WeekAgo");
                return Plural(isFuture ? "InWeeks" : "WeeksAgo", weeks);
            }

            // 12 months of 30 days: from here on it reads as a year, not "12 months".
            if (absDelta.TotalDays < 360)
            {
                var months = (int)(absDelta.TotalDays / 30);
                if (months == 1)
                    return _(isFuture ? "InMonth" : "MonthAgo");
                return Plural(isFuture ? "InMonths" : "MonthsAgo", months);
            }

            var years = Math.Max(1, (int)(absDelta.TotalDays / 365));
            if (years == 1)
                return _(isFuture ? "InYear" : "YearAgo");
            return Plural(isFuture ? "InYears" : "YearsAgo", years);
        }
    }
}
