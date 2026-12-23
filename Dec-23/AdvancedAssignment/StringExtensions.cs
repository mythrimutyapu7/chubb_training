namespace AdvancedAssignment;

static class StringExtensions
{
    public static int WordCount(this string text)
    {
        return text.Split(' ', StringSplitOptions.RemoveEmptyEntries).Length;
    }

    public static string ReverseText(this string text)
    {
        char[] chars = text.ToCharArray();

        Array.Reverse(chars);

        return new string(chars);
    }

    public static bool IsPalindrome(this string text)
    {
        return text == text.ReverseText();
    }

    public static string RemoveSpaces(this string text)
    {
        return text.Replace(" ", "");
    }
}