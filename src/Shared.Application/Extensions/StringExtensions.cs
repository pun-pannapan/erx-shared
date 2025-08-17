using System.Text;

namespace Shared.Application.Extensions;

public static class StringExtensions
{
    public static string ToBase64String(this string value)
    {
        var bytes = Encoding.UTF8.GetBytes(value);
        return Convert.ToBase64String(bytes);
    }

    public static string FromBase64String(this string value)
    {
        var data = Convert.FromBase64String(value);
        return Encoding.UTF8.GetString(data);
    }

    public static decimal GetSimilarity(this string str1, string str2)
    {
        if (string.IsNullOrEmpty(str1) || string.IsNullOrEmpty(str2))
        {
            return 0;
        }

        var matrix = new int[str1.Length + 1, str2.Length + 1];

        for (var i = 0; i <= str1.Length; i++)
        {
            matrix[i, 0] = i;
        }

        for (var j = 0; j <= str2.Length; j++)
        {
            matrix[0, j] = j;
        }

        for (var i = 1; i <= str1.Length; i++)
        {
            for (var j = 1; j <= str2.Length; j++)
            {
                var cost = (str1[i - 1] == str2[j - 1]) ? 0 : 1;

                matrix[i, j] = Math.Min(
                    Math.Min(matrix[i - 1, j] + 1, matrix[i, j - 1] + 1),
                    matrix[i - 1, j - 1] + cost);
            }
        }

        var maxLen = Math.Max(str1.Length, str2.Length);

        return (maxLen - matrix[str1.Length, str2.Length]) / (decimal)maxLen;
    }

    public static string NormalizeText(this string value) => string.IsNullOrWhiteSpace(value) ? value : value.ToUpperInvariant().Replace(" ", string.Empty);
}
