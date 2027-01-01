using System;
using System.Collections.Generic;

namespace Foundation.Core
{
    public enum State { Idle, Hover, Focus, Pressed, Disabled, Selected, Busy, Error, Cooldown }
    public sealed class Navigation
    {
        readonly Stack<(string owner,string focus)> frames = new Stack<(string,string)>();
        public string Owner => frames.Count == 0 ? null : frames.Peek().owner;
        public string Focus => frames.Count == 0 ? null : frames.Peek().focus;
        public event Action Changed;

        public bool Open(string screen, string first)
        {
            if (string.IsNullOrEmpty(screen) || string.IsNullOrEmpty(first)) return false;
            foreach (var frame in frames) if (frame.owner == screen) return false;
            frames.Push((screen, first));
            Changed?.Invoke();
            return true;
        }

        public bool Close(string owner)
        {
            if (frames.Count == 0 || Owner != owner) return false;
            frames.Pop();
            Changed?.Invoke();
            return true;
        }

        public void Remember(string owner, string focus)
        {
            if (Owner != owner || frames.Count == 0 || string.IsNullOrEmpty(focus)) return;
            frames.Pop();
            frames.Push((owner,focus));
        }

        public bool CanSubmit(string owner, State state, bool newPress) =>
            frames.Count > 0 && Owner == owner && newPress &&
            (state == State.Idle || state == State.Focus || state == State.Hover || state == State.Selected);
    }
}
