using System;
using System.Collections.Generic;

namespace TangibleInput
{
    public enum EditKind { Submit, Amend, Replace, Cancel }

    // Text is evidence. Never normalize the persisted event or strip whitespace.
    public sealed class TaskEvent
    {
        public string RequestId { get; }
        public int Revision { get; }
        public EditKind Kind { get; }
        public string Text { get; }

        public TaskEvent(string requestId, int revision, EditKind kind, string text)
        {
            if (string.IsNullOrWhiteSpace(requestId) || revision < 1 ||
                !Enum.IsDefined(typeof(EditKind), kind) || text == null ||
                (kind != EditKind.Cancel && string.IsNullOrWhiteSpace(text)))
                throw new ArgumentException("Invalid request ID, revision, edit or text.");
            RequestId = requestId;
            Revision = revision;
            Kind = kind;
            Text = text;
        }
    }

    // One log per request. Retries are idempotent, conflicting edits are rejected.
    public sealed class TaskInput
    {
        readonly List<TaskEvent> history = new List<TaskEvent>();
        public IReadOnlyList<TaskEvent> History => history.AsReadOnly();
        public TaskEvent Latest => history.Count == 0 ? null : history[history.Count - 1];
        public bool Active => Latest != null && Latest.Kind != EditKind.Cancel;

        public bool Append(TaskEvent edit)
        {
            if (edit == null) throw new ArgumentNullException(nameof(edit));
            if (Latest != null && edit.RequestId != Latest.RequestId)
                throw new ArgumentException("Use a separate log for each request.");
            if (edit.Revision <= history.Count)
            {
                var old = history[edit.Revision - 1];
                if (old.Kind == edit.Kind && old.Text == edit.Text) return false;
                throw new ArgumentException("Conflicting revision.");
            }
            if (edit.Revision != history.Count + 1 ||
                (history.Count == 0 ? edit.Kind != EditKind.Submit : !Active || edit.Kind == EditKind.Submit))
                throw new ArgumentException("Expected an initial submission or the next active edit.");
            history.Add(edit);
            return true;
        }

        public static TaskInput Replay(IEnumerable<TaskEvent> events)
        {
            var log = new TaskInput();
            foreach (var edit in events) log.Append(edit);
            return log;
        }
    }
}
