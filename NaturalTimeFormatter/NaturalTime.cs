using System.Globalization;
using NaturalTimeFormatter.Interfaces;
using NaturalTimeFormatter.Models;

namespace NaturalTimeFormatter
{
    public static class NaturalTime
    {
        /// <summary>Creates a formatter for the given culture with default settings.</summary>
        public static INaturalTimeFormatter CreateFormatter(CultureInfo culture)
        {
            return new LocalizedNaturalTimeFormatter(culture);
        }

        /// <summary>Creates a formatter for the given culture with the given settings.</summary>
        public static INaturalTimeFormatter CreateFormatter(CultureInfo culture, NaturalTimeOptions options)
        {
            return new LocalizedNaturalTimeFormatter(culture, options);
        }

        /// <summary>
        /// Creates a formatter from settings alone: the culture comes from
        /// <see cref="NaturalTimeOptions.Language"/>, or the current UI culture when it is null.
        /// </summary>
        public static INaturalTimeFormatter CreateFormatter(NaturalTimeOptions options)
        {
            if (options is null) throw new ArgumentNullException(nameof(options));
            var culture = options.Language is null
                ? CultureInfo.CurrentUICulture
                : CultureInfo.GetCultureInfo(options.Language);
            return new LocalizedNaturalTimeFormatter(culture, options);
        }
    }
}
