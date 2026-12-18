import Foundation

/**
 * When the helper looks at Teams again, from what it last found.
 *
 * Joining from the pre-join screen starts the meeting in a window that is
 * already open, so nothing announces it, and an idle helper only looks every
 * fifteen seconds - which is how long a meeting could take to reach the keys
 * after Join was pressed (#66). While the pre-join screen is up the helper
 * looks every couple of seconds instead, and keeps doing so briefly after it
 * goes, because the meeting toolbar appears a moment after the screen leaves.
 *
 * Every macOS look walks every Teams window, so this is kept to the screen's
 * lifetime rather than made the idle rate.
 */
public struct PollSchedule {
    public var meeting: TimeInterval
    public var idle: TimeInterval
    /// While a missing meeting is being re-checked; see MeetingPresence.
    public var confirm: TimeInterval
    public var preJoin: TimeInterval
    /// How long after the pre-join screen was last seen the quicker pace lasts.
    public var joinGrace: TimeInterval

    public init(
        meeting: TimeInterval,
        idle: TimeInterval = 15,
        confirm: TimeInterval = 0.5,
        preJoin: TimeInterval = 2,
        joinGrace: TimeInterval = 20
    ) {
        self.meeting = meeting
        self.idle = idle
        self.confirm = confirm
        self.preJoin = preJoin
        self.joinGrace = joinGrace
    }

    public func next(inMeeting: Bool, confirmingEnd: Bool, preJoinSeenAt: Date?, now: Date = Date()) -> TimeInterval {
        if confirmingEnd { return confirm }
        if inMeeting { return meeting }
        if let seen = preJoinSeenAt, now.timeIntervalSince(seen) < joinGrace { return preJoin }
        return idle
    }
}
