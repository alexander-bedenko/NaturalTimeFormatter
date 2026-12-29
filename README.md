# NaturalTimeFormatter

**NaturalTimeFormatter** is a lightweight and extensible .NET library for displaying human-friendly time expressions like:

- `5 minutes ago`
- `in 2 days`
- `yesterday at 14:20`
- `the day before yesterday at 09:15`
- `2 weeks ago` / `in a minute`

Fully localized and suitable for use in:
- 🟢 Telegram bots
- 🟢 Web APIs
- 🟢 Blazor
- 🟢 WPF / WinForms
- 🟢 ASP.NET

---

## 🌟 Features

- ✅ Easy-to-read natural time formatting
- 🔢 Correct plural forms for Slavic languages (ru, uk, be, pl, cs) (`1 минуту`, `2 минуты`, `5 минут`)
- 🌍 Localization support (currently: `ru`, `en`, `de`, `pl`, `fr`, `es`, `it`, `nl`, `be`, `uk`, `cs`, `pt`, `sv`, `fi`, `tr`, `ko`, `ja`, `zh`, `zh-Hant`, `vi`, `id`, `hi`, `ro`, `hu`; unknown cultures fall back to English)
- 🧩 Extensible formatter interface
- 🤏 Optional short style (`5 min ago`, `5 мин. назад`)
- 📅 Optional day-of-week (`on Friday at 14:20`, `last Friday at 14:20`) and full-date modes
- 💡 Suitable for both frontend and backend projects
- 📦 Lightweight — no external dependencies
- 🖥️ Targets .NET 8 and .NET Standard 2.0; tested on .NET 8, .NET 10 and .NET Framework 4.8

---

## 🔧 Example Usage

```csharp
var formatter = NaturalTime.CreateFormatter(new CultureInfo("ru"));

Console.WriteLine(formatter.Format(DateTimeOffset.Now.AddMinutes(-5))); // "5 минут назад"
Console.WriteLine(formatter.Format(DateTimeOffset.Now.AddHours(-2)));   // "2 часа назад"

// Pass a reference time to format relative to something other than now:
var now = new DateTimeOffset(2025, 6, 15, 12, 0, 0, TimeSpan.Zero);
Console.WriteLine(formatter.Format(now.AddDays(1), now));               // "завтра в 12:00"
```

Times may use any UTC offset. Days and clock times are shown in the local time zone, or in the
offset of the reference time if you pass one, so UTC values from a database work as they are.

---

## ⚙️ Options

```csharp
var formatter = NaturalTime.CreateFormatter(new CultureInfo("en"), new NaturalTimeOptions
{
    // 3–6 calendar days away: "on Friday at 14:20" instead of "in 4 days",
    // "last Friday at 14:20" instead of "3 days ago"
    UseDayOfWeek = true,

    // A year or more away: "11 May 2024 at 12:00" instead of "a year ago"
    AbsoluteDateAfter = TimeSpan.FromDays(365),
});

// Short phrases for chats, lists and small screens: "5 min ago", "in 2 h", "1 d ago"
var compact = NaturalTime.CreateFormatter(new CultureInfo("en"), new NaturalTimeOptions { Style = NaturalTimeStyle.Short });

// Or take the culture from the options (null = CultureInfo.CurrentUICulture):
var german = NaturalTime.CreateFormatter(new NaturalTimeOptions { Language = "de" });
```

| Option | Default | Effect |
|---|---|---|
| `Style` | `Full` | `Short` gives a number and an abbreviated unit, also for yesterday and tomorrow; `UseDayOfWeek` then has no effect. |
| `UseDayOfWeek` | `false` | Times 3–6 calendar days away are shown as a weekday with the time; past ones read "last Friday". |
| `AbsoluteDateAfter` | `null` | Times at least this far away are shown as a full date in the culture's format. |
| `Language` | `null` | Culture name used by `CreateFormatter(NaturalTimeOptions)`; `null` means the current UI culture. |


---

## 📄 License

This project is licensed under the [MIT License](LICENSE).
