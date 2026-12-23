using System.Collections.Generic;

namespace TangibleInput
{
    // Offset and length use the original .NET string (UTF-16 code units).
    public sealed class Claim
    {
        public string Field { get; }
        public string Value { get; }
        public string Unit { get; }
        public string Operator { get; }
        public int Revision { get; }
        public int Start { get; }
        public int Length { get; }
        public string Quote { get; }

        internal Claim(string field, string value, TaskEvent edit, int start, int length, string unit = null,
            string comparison = null)
        {
            Field = field;
            Value = value;
            Unit = unit;
            Operator = comparison;
            Revision = edit.Revision;
            Start = start;
            Length = length;
            Quote = edit.Text.Substring(start, length);
        }
    }

    public sealed class TaskDraft
    {
        public string RequestId { get; }
        public int Revision { get; }
        public IReadOnlyList<Claim> Claims { get; }

        internal TaskDraft(TaskEvent latest, List<Claim> claims)
        {
            RequestId = latest.RequestId;
            Revision = latest.Revision;
            Claims = claims.AsReadOnly();
        }
    }

    public interface ITaskParser
    {
        // Return null for an empty or cancelled request. Parsing never mutates the input.
        TaskDraft Parse(IEnumerable<TaskEvent> edits);
    }
}
