using System;
using System.Globalization;

public static class FormInput
{
    public static DateTime ParseDate(string value)
    {
        return DateTime.ParseExact(
            value.Trim(),
            new[] { "yyyy-MM-dd", "dd-MMM-yyyy", "MM/dd/yyyy", "dd/MM/yyyy" },
            CultureInfo.InvariantCulture,
            DateTimeStyles.None);
    }

    public static DateTime ParseTimestamp(string value)
    {
        return DateTime.ParseExact(
            value.Trim(),
            new[]
            {
                "yyyy-MM-dd HH:mm",
                "yyyy-MM-dd HH:mm:ss",
                "yyyy-MM-ddTHH:mm",
                "yyyy-MM-ddTHH:mm:ss",
                "dd-MMM-yyyy HH:mm"
            },
            CultureInfo.InvariantCulture,
            DateTimeStyles.None);
    }

    public static int ParseInt(string value)
    {
        return int.Parse(value.Trim(), CultureInfo.InvariantCulture);
    }

    public static decimal ParseDecimal(string value)
    {
        return decimal.Parse(value.Trim(), CultureInfo.InvariantCulture);
    }

    public static object ParseNullableDecimal(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return DBNull.Value;
        }

        return decimal.Parse(value.Trim(), CultureInfo.InvariantCulture);
    }
}
