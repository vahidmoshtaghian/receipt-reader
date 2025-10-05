namespace Core.Domain.Extension;

public static class StringExtensions
{
    public static string ConvertPersianToEnglishNumber(this string input)
    {
        if (string.IsNullOrEmpty(input))
            return string.Empty;
        input = input.Replace(",", "");

        string[] persianDigits = ["۰", "۱", "۲", "۳", "۴", "۵", "۶", "۷", "۸", "۹"];
        string[] englishDigits = ["0", "1", "2", "3", "4", "5", "6", "7", "8", "9"];

        for (var i = 0; i < persianDigits.Length; i++)
            input = input.Replace(persianDigits[i], englishDigits[i]);

        return input;
    }
}