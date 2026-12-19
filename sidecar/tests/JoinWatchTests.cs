using TeamsBridge;
using Xunit;

namespace TeamsBridge.Tests;

/// <summary>
/// #66: joining from the pre-join screen happens inside a window that is already
/// open, so nothing announces it. These pin down that such a window keeps being
/// looked at, and the loop keeps looking quickly, for as long as it stays open.
/// </summary>
public class JoinWatchTests
{
    private static readonly IntPtr Main = new(0x1001);
    private static readonly IntPtr PreJoin = new(0x2002);

    [Fact]
    public void A_window_showing_the_pre_join_screen_is_looked_at_on_every_poll()
    {
        var watch = new JoinWatch();
        watch.Update([Main, PreJoin], now: 0);
        watch.SawPreJoin(PreJoin, now: 500);

        Assert.True(watch.AwaitingJoin);
        Assert.Equal(0, watch.RecheckMs(PreJoin, now: 60_000));
        Assert.Equal(500, watch.PreJoinSeenAt);
    }

    [Fact]
    public void A_window_that_has_only_just_opened_is_looked_at_again_within_a_second()
    {
        var watch = new JoinWatch();
        watch.Update([Main], now: 0);
        watch.Update([Main, PreJoin], now: 20_000);

        // Its tree is often not built when it is first seen, and the usual
        // eight seconds would let the burst of looking end before it was.
        Assert.Equal(JoinWatch.FreshRecheckMs, watch.RecheckMs(PreJoin, now: 20_500));
        Assert.Equal(JoinWatch.UsualRecheckMs, watch.RecheckMs(PreJoin, now: 20_000 + JoinWatch.FreshMs));
        Assert.Equal(JoinWatch.UsualRecheckMs, watch.RecheckMs(Main, now: 20_500));
        Assert.False(watch.AwaitingJoin);
    }

    [Fact]
    public void Windows_already_open_when_watching_starts_are_not_treated_as_newly_opened()
    {
        var watch = new JoinWatch();
        watch.Update([Main], now: 5000);

        Assert.Equal(JoinWatch.UsualRecheckMs, watch.RecheckMs(Main, now: 5500));

        watch.Update([Main, PreJoin], now: 6000);
        Assert.Equal(JoinWatch.FreshRecheckMs, watch.RecheckMs(PreJoin, now: 6500));
    }

    [Fact]
    public void Closing_the_pre_join_window_ends_the_watch()
    {
        var watch = new JoinWatch();
        watch.Update([Main, PreJoin], now: 0);
        watch.SawPreJoin(PreJoin, now: 1000);

        watch.Update([Main], now: 30_000);

        Assert.False(watch.AwaitingJoin);
        Assert.Equal(JoinWatch.UsualRecheckMs, watch.RecheckMs(PreJoin, now: 30_000));
    }

    [Fact]
    public void Finding_the_meeting_in_it_ends_the_watch()
    {
        var watch = new JoinWatch();
        watch.Update([Main, PreJoin], now: 0);
        watch.SawPreJoin(PreJoin, now: 1000);

        watch.Joined(PreJoin);

        Assert.False(watch.AwaitingJoin);
    }

    [Fact]
    public void A_window_left_on_the_pre_join_screen_is_not_watched_forever()
    {
        var watch = new JoinWatch();
        watch.Update([Main, PreJoin], now: 0);
        watch.SawPreJoin(PreJoin, now: 1000);
        // Seen again and again; the watch still runs from when it was first seen.
        watch.SawPreJoin(PreJoin, now: JoinWatch.PreJoinMs - 1000);

        watch.Update([Main, PreJoin], now: 1000 + JoinWatch.PreJoinMs - 1);
        Assert.True(watch.AwaitingJoin);

        watch.Update([Main, PreJoin], now: 1000 + JoinWatch.PreJoinMs);
        Assert.False(watch.AwaitingJoin);
    }

    [Fact]
    public void The_reported_sequence_finds_the_meeting_within_a_second_of_joining()
    {
        // Teams opens the pre-join window at 0, the user waits twelve seconds -
        // past the eight-second burst - and presses Join. Before #66 the next
        // look after the burst was the fifteen-second idle poll.
        var watch = new JoinWatch();
        var intervals = PollIntervals.For(700);
        watch.Update([Main], now: -60_000);
        watch.Update([Main, PreJoin], now: 0);
        watch.SawPreJoin(PreJoin, now: 1200);

        const long joinedAt = 12_000;
        watch.Update([Main, PreJoin], now: joinedAt);
        var chasing = joinedAt < 8_000;

        Assert.Equal(0, watch.RecheckMs(PreJoin, joinedAt));
        Assert.True(intervals.Next(inkFlyoutOpen: false, inMeeting: false, chasing, watch.AwaitingJoin) <= 1000);
    }
}

public class PollIntervalTests
{
    [Fact]
    public void Looks_quickly_while_the_pre_join_screen_is_open_once_the_burst_is_over()
    {
        var intervals = PollIntervals.For(700);

        Assert.Equal(1000, intervals.Next(false, false, chasing: false, awaitingJoin: true));
        Assert.Equal(15_000, intervals.Next(false, false, chasing: false, awaitingJoin: false));
    }

    [Fact]
    public void The_burst_and_the_meeting_keep_their_own_intervals()
    {
        var intervals = PollIntervals.For(700);

        Assert.Equal(600, intervals.Next(false, false, chasing: true, awaitingJoin: true));
        Assert.Equal(3000, intervals.Next(false, inMeeting: true, chasing: false, awaitingJoin: true));
        Assert.Equal(500, intervals.Next(inkFlyoutOpen: true, inMeeting: true, chasing: false, awaitingJoin: false));
    }

    [Fact]
    public void Looks_every_second_in_a_meeting_while_a_press_result_is_expected()
    {
        var intervals = PollIntervals.For(700);

        Assert.Equal(1000, intervals.Next(false, inMeeting: true, chasing: false, awaitingJoin: false, awaitingResult: true));
        Assert.Equal(3000, intervals.Next(false, inMeeting: true, chasing: false, awaitingJoin: false, awaitingResult: false));
        // An open ink flyout still wins, and outside a meeting nothing is awaited.
        Assert.Equal(500, intervals.Next(true, inMeeting: true, chasing: false, awaitingJoin: false, awaitingResult: true));
        Assert.Equal(15_000, intervals.Next(false, inMeeting: false, chasing: false, awaitingJoin: false, awaitingResult: true));
    }

    [Theory]
    [InlineData(150, 1000)]
    [InlineData(1500, 1500)]
    [InlineData(5000, 2000)]
    public void The_pre_join_interval_stays_between_one_and_two_seconds(int poll, int expected)
    {
        Assert.Equal(expected, PollIntervals.For(poll).PreJoin);
    }
}
