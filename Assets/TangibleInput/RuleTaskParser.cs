using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace TangibleInput
{
    // Offline baseline. These are text spans, never application commands or device bindings.
    public sealed class RuleTaskParser : ITaskParser
    {
        static Regex Pattern(string pattern) => new Regex(pattern,
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant, TimeSpan.FromMilliseconds(250));

        static readonly Regex Verb = Pattern(
            @"\b(?:compare|contrast|inspect|explore|examine|show|measure|mark|select|check|find|rotate|move|filter|count|highlight|display|locate|identify|calculate|plot|change|set|zoom|look at)\b|比较|对比|查看|浏览|观察|标出|标记|测量|计算|选择|定位|旋转|筛选|显示|判断|查找");
        static readonly Regex Negated = Pattern(@"(?:\b(?:don't|do not|never|not)\s*|不要|别|不)$");
        static readonly Regex NegativeValue = Pattern(@"(?:\b(?:not|except|exclude)\s*|不要\s*|不是\s*|排除\s*)$");
        static readonly Regex Tool = Pattern(
            @"(?<op>\b(?:avoid|without|do not use|don't use|never use|use|prefer)\s+(?:the\s+|a\s+)?|不要使用|不使用|不要用|别用|不用|使用|用)(?<item>[a-z][a-z0-9_-]*|[\u4e00-\u9fff]{1,12})");
        static readonly Regex Quantity = Pattern(
            @"(?<op>\b(?:first|last|at least|at most|above|below|does not exceed|not exceeding|exceeds?|over|under|greater than|less than)\s*|(?:前|后|不超过|超过|至少|至多|大于|小于|[<>]=?)\s*)?" +
            @"(?<n>[-+]?\d+(?:\.\d+)?|\b(?:one|two|three|four|five|six|seven|eight|nine|ten)\b|[零一二三四五六七八九十两]{1,3})\s*(?:" +
            Quantities.Units + @")(?![a-z])");
        static readonly Regex Names = new Regex(@"(?<![A-Za-z0-9])(?:[A-Z]\d*|\d+[A-Z])(?![A-Za-z0-9])");
        static readonly Regex Unresolved = Pattern(@"\b(?:it|this one|that one|there|those)\b|那个|这个|那里|它");
        static readonly Regex Stop = Pattern(
            @"[,.;!?，。；！？、]|\b(?:whether|if|at|in|on|from|for|during|within|to|and|then|using|with|without|above|below|over|under|exceeds?|by|between)\b|是否|在|并且|然后|再|超过|大于|小于|改为|改成");
        static readonly string[] Words = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine", "ten" };
        static readonly string[] Units = { "cm", "mm", "m", "min", "sec", "deg" };

        public TaskDraft Parse(IEnumerable<TaskEvent> edits)
        {
            var input = TaskInput.Replay(edits);
            if (!input.Active) return null;
            var claims = new List<Claim>();
            foreach (var edit in input.History)
            {
                if (edit.Kind == EditKind.Replace) claims.Clear();
                var changes = Extract(edit);
                if (edit.Kind == EditKind.Amend)
                {
                    foreach (var group in changes.Where(IsQuantity).GroupBy(Slot).ToList())
                    {
                        var previous = claims.Where(c => Slot(c) == group.Key).ToArray();
                        if (previous.Length == 1 && group.Count() == 1)
                            claims.Remove(previous[0]);
                        else if (previous.Length != 0)
                        {
                            // No safe way to choose which of several values was corrected.
                            claims.RemoveAll(c => Slot(c) == group.Key);
                            foreach (var c in group)
                                changes[changes.IndexOf(c)] = new Claim("unknown", c.Quote, edit, c.Start, c.Length);
                        }
                    }
                    foreach (var c in changes)
                    {
                        if (IsPreference(c)) claims.RemoveAll(old => IsPreference(old) && old.Value == c.Value);
                        if (c.Field == "goal" || c.Field == "avoidGoal")
                            claims.RemoveAll(old => (old.Field == "goal" || old.Field == "avoidGoal") && old.Value == c.Value);
                    }
                }
                foreach (var c in changes)
                {
                    if (c.Field.StartsWith("exclude.", StringComparison.Ordinal))
                        claims.RemoveAll(old => "exclude." + old.Field == c.Field && old.Value == c.Value && old.Unit == c.Unit);
                    else if (IsQuantity(c))
                        claims.RemoveAll(old => old.Field == "exclude." + c.Field && old.Value == c.Value && old.Unit == c.Unit);
                    claims.RemoveAll(old => old.Field == c.Field && old.Value == c.Value && old.Unit == c.Unit &&
                                            old.Operator == c.Operator);
                    claims.Add(c);
                }
            }
            return new TaskDraft(input.Latest, claims);
        }

        static bool IsPreference(Claim c) => c.Field == "exclude" || c.Field == "use" || c.Field == "prefer";
        static bool IsQuantity(Claim c) => c.Unit != null;
        static string Slot(Claim c) => c.Field == "first.duration" || c.Field == "last.duration" ? "duration" : c.Field;

        static List<Claim> Extract(TaskEvent edit)
        {
            var text = edit.Text;
            var result = new List<Claim>();
            void Add(string field, Match match, string value = null) =>
                result.Add(new Claim(field, value ?? match.Value, edit, match.Index, match.Length));
            foreach (Match m in Quantity.Matches(text))
            {
                string unit = Units.First(u => m.Groups[u].Success);
                string op = m.Groups["op"].Value.Trim().ToLowerInvariant();
                string field = unit == "sec" || unit == "min" ? "duration" : unit == "deg" ? "angle" : "length";
                if (op != "")
                {
                    if (op == "first" || op == "前") field = "first." + field;
                    else if (op == "last" || op == "后") field = "last." + field;
                    else field = "limit." + field;
                }
                var negation = NegativeValue.Match(text.Substring(0, m.Index));
                int start = negation.Success ? negation.Index : m.Index;
                result.Add(new Claim(negation.Success ? "exclude." + field : field, Number(m.Groups["n"].Value),
                    edit, start, m.Index + m.Length - start, unit, field.StartsWith("limit.", StringComparison.Ordinal) ? op : null));
            }
            foreach (Match m in Unresolved.Matches(text)) Add("unknown", m);
            foreach (Match m in Tool.Matches(text))
            {
                var item = m.Groups["item"];
                // “Use the first three minutes” refers to a quantity, not a named tool.
                if (result.Any(c => item.Index < c.Start + c.Length && c.Start < item.Index + item.Length))
                    continue;
                string op = m.Groups["op"].Value.ToLowerInvariant();
                string field = op.StartsWith("prefer", StringComparison.Ordinal) ? "prefer" :
                    op.StartsWith("use", StringComparison.Ordinal) || op == "用" || op == "使用" ? "use" : "exclude";
                Add(field, m, item.Value.ToLowerInvariant());
            }
            foreach (Match m in Names.Matches(text))
            {
                if (m.Value == "I" || (m.Value == "A" && m.Index == 0 && text.Length > 2 && char.IsLower(text[2]))) continue;
                if (!result.Any(c => m.Index >= c.Start && m.Index < c.Start + c.Length))
                    Add("target", m);
            }
            foreach (Match verb in Verb.Matches(text))
            {
                var negative = Negated.Match(text.Substring(0, verb.Index));
                if (negative.Success)
                    result.Add(new Claim("avoidGoal", verb.Value.ToLowerInvariant(), edit, negative.Index, negative.Length + verb.Length));
                else Add("goal", verb, verb.Value.ToLowerInvariant());

                int start = verb.Index + verb.Length;
                // A leading time window can modify the noun that follows it, e.g. 前两分钟的密度.
                var prefix = result.FirstOrDefault(c => c.Start == start && IsQuantity(c));
                if (prefix != null && start + prefix.Length < text.Length && text[start + prefix.Length] == '的')
                    start += prefix.Length + 1;
                var stop = Stop.Match(text, start);
                int end = stop.Success ? stop.Index : text.Length;
                foreach (var c in result)
                    if (c.Start >= start && c.Start < end) end = c.Start;
                while (start < end && char.IsWhiteSpace(text[start])) start++;
                while (end > start && char.IsWhiteSpace(text[end - 1])) end--;
                if (end > start)
                    result.Add(new Claim("target", text.Substring(start, end - start), edit, start, end - start));
            }
            if (result.Count == 0) result.Add(new Claim("unknown", text, edit, 0, text.Length));
            return result.OrderBy(c => c.Start).ToList();
        }

        static string Number(string raw)
        {
            int n = Array.IndexOf(Words, raw.ToLowerInvariant());
            if (n >= 0) return n.ToString();
            const string digits = "零一二三四五六七八九";
            string cn = raw.Replace('两', '二');
            if (cn.Length == 1 && digits.Contains(cn)) return digits.IndexOf(cn[0]).ToString();
            int ten = cn.IndexOf('十');
            if (ten >= 0 && ten <= 1 && cn.Length <= ten + 2)
            {
                int tens = ten == 0 ? 1 : digits.IndexOf(cn[0]);
                int ones = cn.Length == ten + 1 ? 0 : digits.IndexOf(cn[ten + 1]);
                if (tens > 0 && ones >= 0) return (tens * 10 + ones).ToString();
            }
            return raw;
        }
    }
}
