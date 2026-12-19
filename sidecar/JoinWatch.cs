namespace TeamsBridge;

/// <summary>
/// Which Teams windows discovery should keep looking at promptly, because a
/// meeting may be about to start in one of them (#66).
///
/// Joining from the pre-join screen reuses that window rather than opening a
/// new one, so nothing marks the moment the meeting starts: no window opens,
/// and the title need not change. Discovery trusts a "not a meeting" result
/// for <see cref="UsualRecheckMs"/>, and the loop stops looking quickly once
/// a window has been open for a few seconds, so a meeting joined after more
/// than eight seconds on the pre-join screen reached the keys only at the next
/// idle poll, up to fifteen seconds later.
///
/// So a window seen showing the pre-join screen is looked at on every poll,
/// and the loop polls quickly while one is open. A window that has only just
/// opened is also looked at again within a second, since its accessibility
/// tree is often not built when it is first seen, and waiting out the usual
/// recheck could let the burst of looking end before it was recognized.
/// </summary>
internal sealed class JoinWatch
{
    /// <summary>How long a "not a meeting" result is normally trusted.</summary>
    public const int UsualRecheckMs = 8_000;

    /// <summary>How long a window counts as newly opened.</summary>
    public const int FreshMs = 10_000;

    /// <summary>How often a newly opened window is looked at again.</summary>
    public const int FreshRecheckMs = 1_000;

    /// <summary>
    /// The longest a pre-join window keeps discovery looking quickly, from when
    /// it was first seen. Long enough to sit on the pre-join screen and then in
    /// the lobby; after that, the usual idle poll still finds the meeting.
    /// </summary>
    public const int PreJoinMs = 15 * 60_000;

    private readonly Dictionary<IntPtr, long> _firstSeen = new();
    private readonly Dictionary<IntPtr, long> _preJoin = new();
    private bool _started;

    /// <summary>True while a window that showed the pre-join screen is still open and watched.</summary>
    public bool AwaitingJoin => _preJoin.Count > 0;

    /// <summary>When the pre-join screen was last seen in any window, or 0 if never.</summary>
    public long PreJoinSeenAt { get; private set; }

    /// <summary>Records the Teams windows open now, and forgets the rest.</summary>
    public void Update(IReadOnlyCollection<IntPtr> open, long now)
    {
        // Windows already open when watching starts have not just opened, and
        // searching the main window every second - about 200 ms a time - would
        // cost far more than it could find.
        var seenAt = _started ? now : now - FreshMs;
        _started = true;
        foreach (var window in open)
        {
            if (window != IntPtr.Zero) _firstSeen.TryAdd(window, seenAt);
        }

        foreach (var window in _firstSeen.Keys.Where(w => !open.Contains(w)).ToList())
            _firstSeen.Remove(window);

        foreach (var (window, since) in _preJoin.ToList())
        {
            if (!open.Contains(window) || now - since >= PreJoinMs) _preJoin.Remove(window);
        }
    }

    /// <summary>How long a "not a meeting" result for this window may be trusted.</summary>
    public long RecheckMs(IntPtr window, long now)
    {
        if (_preJoin.ContainsKey(window)) return 0;
        return _firstSeen.TryGetValue(window, out var since) && now - since < FreshMs
            ? FreshRecheckMs
            : UsualRecheckMs;
    }

    /// <summary>Records that a window is showing the pre-join screen.</summary>
    public void SawPreJoin(IntPtr window, long now)
    {
        if (window == IntPtr.Zero) return;
        _preJoin.TryAdd(window, now);
        PreJoinSeenAt = now;
    }

    /// <summary>Stops watching a window once it hosts the meeting.</summary>
    public void Joined(IntPtr window) => _preJoin.Remove(window);
}

/// <summary>How long the worker waits between looks in each situation; see Program.WorkerLoop.</summary>
internal readonly record struct PollIntervals(int Meeting, int Idle, int Chase, int PreJoin, int InkFlyout, int Result)
{
    public static PollIntervals For(int pollMs) => new(
        Meeting: Math.Max(pollMs, 3000),
        Idle: Math.Max(pollMs, 15_000),
        Chase: Math.Clamp(pollMs, 250, 600),
        PreJoin: Math.Clamp(pollMs, 1000, 2000),
        InkFlyout: Math.Clamp(pollMs, 150, 500),
        Result: Math.Clamp(pollMs, 1000, 2000));

    /// <summary>The wait after a look that found these.</summary>
    public int Next(bool inkFlyoutOpen, bool inMeeting, bool chasing, bool awaitingJoin, bool awaitingResult = false) =>
        inkFlyoutOpen ? InkFlyout
        : inMeeting ? (awaitingResult ? Result : Meeting)
        : chasing ? Chase
        : awaitingJoin ? PreJoin
        : Idle;
}
