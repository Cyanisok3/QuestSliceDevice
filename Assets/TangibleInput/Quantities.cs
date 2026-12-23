using System.Text.RegularExpressions;

namespace TangibleInput
{
    // Shared lexical rules. The caller decides whether a value is allowed for a task.
    public static class Quantities
    {
        public const string Centimetres = @"(?:cm|厘米|公分|centimet(?:er|re)s?)";
        public const string Millimetres = @"(?:mm|毫米|millimet(?:er|re)s?)";
        const string Number = @"(\d+(?:\.\d+)?)";

        public static MatchCollection FindCentimetres(string text) =>
            Regex.Matches(text, Number + @"\s*" + Centimetres, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);
        public static MatchCollection FindMillimetres(string text) =>
            Regex.Matches(text, Number + @"\s*" + Millimetres, RegexOptions.IgnoreCase | RegexOptions.CultureInvariant);

        internal const string Units = "(?<cm>" + Centimetres + ")|(?<mm>" + Millimetres +
            @")|(?<m>met(?:er|re)s?|m|米)|(?<min>minutes?|mins?|分钟)|(?<sec>seconds?|secs?|s|秒)|(?<deg>degrees?|°|度)";
    }
}
