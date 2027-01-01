using System.Collections.Generic;

namespace Foundation.Networking
{
    // Construct on the server only, one instance per validated attacker/action/window.
    public sealed class HitWindow
    {
        readonly HashSet<int> targets = new HashSet<int>();
        readonly long start, end;
        public HitWindow(long start, long end) { this.start = start; this.end = end; }
        public bool Accept(long tick, int target, bool validatedContact) =>
            validatedContact && start <= tick && tick < end && targets.Add(target);
    }
}
