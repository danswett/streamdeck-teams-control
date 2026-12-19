using TeamsBridge;
using Xunit;

namespace TeamsBridge.Tests;

/// <summary>
/// Controls that live outside the meeting window, or that Teams answers with a
/// dialog: annotation sits on the presenter toolbar Teams shows as a window of
/// its own while sharing, and "Stop recording?" must survive the menu cleanup.
/// </summary>
public class ScopedControlTests
{
    private static readonly Dictionary<string, bool> Sharing = new() { ["share"] = true };
    private static readonly Dictionary<string, bool> NotSharing = new() { ["share"] = false };
    private static readonly Dictionary<string, bool> ShareUnread = new();

    [Fact]
    public void A_scoped_control_looks_elsewhere_only_while_its_control_reads_on()
    {
        var annotate = Defaults.Config().Controls["annotate"];

        Assert.True(TeamsClient.MayLookElsewhere(annotate, Sharing));
        Assert.False(TeamsClient.MayLookElsewhere(annotate, NotSharing));
        // Unread is not on: the search stays where it is cheap.
        Assert.False(TeamsClient.MayLookElsewhere(annotate, ShareUnread));
    }

    [Fact]
    public void An_unscoped_control_never_asks_to_look_elsewhere()
    {
        var people = Defaults.Config().Controls["people"];

        Assert.False(TeamsClient.MayLookElsewhere(people, Sharing));
        Assert.False(TeamsClient.IsGatedOff(people, NotSharing));
    }

    [Fact]
    public void A_scoped_control_is_off_only_when_its_control_reads_off_not_when_unread()
    {
        // Annotation ends with the share, so a key must not stay lit with the
        // last reading once sharing stops. Unread says nothing either way.
        var annotate = Defaults.Config().Controls["annotate"];

        Assert.True(TeamsClient.IsGatedOff(annotate, NotSharing));
        Assert.False(TeamsClient.IsGatedOff(annotate, Sharing));
        Assert.False(TeamsClient.IsGatedOff(annotate, ShareUnread));
    }

    [Fact]
    public void Scoped_controls_are_read_after_the_control_they_depend_on()
    {
        // The gate is read off this pass's states, so the control it names has
        // to have been read first - whatever order the file lists them in.
        var controls = new Dictionary<string, ControlSpec>
        {
            ["annotate"] = new() { AutomationId = "annotation-button", OtherWindowsWhile = "share" },
            ["mute"] = new() { AutomationId = "microphone-button" },
            ["share"] = new() { AutomationId = "share-button" },
            ["chat"] = new() { AutomationId = "chat-button" }
        };

        var order = TeamsClient.ReadingOrder(controls).Select(kv => kv.Key).ToArray();

        Assert.Equal(new[] { "mute", "share", "chat", "annotate" }, order);
    }

    [Fact]
    public void The_built_in_scopes_all_name_a_control_that_reads_state()
    {
        var controls = Defaults.Config().Controls;
        foreach (var (key, spec) in controls)
        {
            if (string.IsNullOrEmpty(spec.OtherWindowsWhile)) continue;
            Assert.True(controls.TryGetValue(spec.OtherWindowsWhile!, out var gate), $"{key} names a missing control");
            Assert.True(gate!.ActiveRegex is not null || !string.IsNullOrEmpty(gate.ActiveWhenPresentAutomationId),
                $"{key} depends on '{spec.OtherWindowsWhile}', which never reads on");
            Assert.True(string.IsNullOrEmpty(gate.OtherWindowsWhile), $"{key} depends on a control that is itself scoped");
        }
    }

    [Theory]
    [InlineData("record")]
    [InlineData("annotate")]
    public void Direct_mode_leaves_dialog_raising_and_other_window_controls_to_UI_Automation(string target)
    {
        // The menu walk closes its menu with Escape, which would land on "Stop
        // recording?"; and the page it drives is the meeting's, not the
        // presenter toolbar's.
        Assert.True(DomActuator.LeavesToUiAutomation(Defaults.Config().Controls[target]));
    }

    [Theory]
    [InlineData("mute")]
    [InlineData("people")]
    [InlineData("react-like")]
    public void Direct_mode_still_takes_ordinary_controls(string target)
    {
        Assert.False(DomActuator.LeavesToUiAutomation(Defaults.Config().Controls[target]));
    }

    [Fact]
    public void Each_dialog_or_scope_flag_alone_sends_a_control_to_UI_Automation()
    {
        Assert.True(DomActuator.LeavesToUiAutomation(new ControlSpec { Menu = "more", MenuItemAutomationId = "x", MayOpenDialog = true }));
        Assert.True(DomActuator.LeavesToUiAutomation(new ControlSpec { AutomationId = "x", OtherWindowsWhile = "share" }));
        Assert.False(DomActuator.LeavesToUiAutomation(new ControlSpec { AutomationId = "x" }));
    }

    [Theory]
    [InlineData(0, 0, true)]
    [InlineData(99, 49, true)]
    [InlineData(100, 10, false)]
    [InlineData(10, 50, false)]
    [InlineData(-1, 10, false)]
    [InlineData(10, -1, false)]
    public void A_click_outside_the_window_it_is_posted_to_is_refused(int x, int y, bool inside)
    {
        // A posted click lands at its coordinates in whatever window it is
        // posted to; a control in another window would otherwise take the
        // click somewhere unrelated in the meeting.
        Assert.Equal(inside, InputPoster.IsInside(100, 50, x, y));
    }

    [Fact]
    public void One_walk_of_the_other_windows_covers_every_scoped_control()
    {
        // Recording's indicator, annotation's button and layer, and the folded
        // bar's Stop sharing - plus the probe that tells that bar from the
        // compact view. Recording's menu item is reached through its menu, and
        // unscoped controls are never searched for out there.
        var ids = TeamsClient.ScopedIds(Defaults.Config().Controls, "microphone-button");

        Assert.Equal(
            new[]
            {
                "InkToolButtonId-1", "InkToolButtonId-5", "InkToolButtonId-6", "InkToolButtonId-7",
                "annotation-button", "annotationClickThroughButton",
                "microphone-button", "recording-indicator-custom", "share-button"
            },
            ids.Order(StringComparer.Ordinal).ToArray());
        Assert.DoesNotContain("roster-button", ids);
    }

    [Fact]
    public void The_probe_is_only_searched_for_elsewhere_when_a_reveal_host_needs_it()
    {
        var controls = new Dictionary<string, ControlSpec>
        {
            ["x"] = new() { AutomationId = "x-button", OtherWindowsWhile = "share" },
            ["y"] = new() { AutomationId = "y-button" }
        };

        Assert.Equal(new[] { "x-button" }, TeamsClient.ScopedIds(controls, "probe"));
    }

    [Fact]
    public void The_folded_sharing_bar_is_the_window_with_Stop_sharing_but_no_microphone()
    {
        // As captured live: the compact view shows both, the chat window
        // neither, and the folded bar only Stop sharing.
        IReadOnlyCollection<string> compact = new[] { "microphone-button", "share-button" };
        IReadOnlyCollection<string> chat = Array.Empty<string>();
        IReadOnlyCollection<string> folded = new[] { "share-button" };

        Assert.Equal(2, TeamsClient.PickRevealHost(new[] { compact, chat, folded }, "share-button", "microphone-button"));
        // Unfolded, it shows the microphone too and needs no hovering.
        Assert.Equal(-1, TeamsClient.PickRevealHost(new[] { compact, chat, compact }, "share-button", "microphone-button"));
    }

    [Fact]
    public void Only_a_press_whose_result_lands_in_another_window_speeds_up_the_poll()
    {
        var controls = Defaults.Config().Controls;
        Assert.True(TeamsClient.ShowsResultElsewhere(controls["annotate"]));
        Assert.True(TeamsClient.ShowsResultElsewhere(controls["record"]));
        // Presence-based, but read in the meeting window at the next snapshot.
        Assert.False(TeamsClient.ShowsResultElsewhere(controls["ppt-grid"]));
        Assert.False(TeamsClient.ShowsResultElsewhere(controls["mute"]));
        // Selection changes on the spot, and the post-press re-read sees it.
        Assert.False(TeamsClient.ShowsResultElsewhere(controls["annotate-pen"]));
    }

    [Fact]
    public void Only_a_press_on_the_folding_sharing_bar_folds_its_window_afterwards()
    {
        // The annotation layer is not a bar that folds: telling it it lost
        // focus could only disturb the drawing it is there for.
        var controls = Defaults.Config().Controls;
        Assert.True(TeamsClient.FoldsAfterPress(controls["annotate"]));
        foreach (var tool in AnnotationTools) Assert.False(TeamsClient.FoldsAfterPress(controls[tool]));
        Assert.False(TeamsClient.FoldsAfterPress(controls["mute"]));
    }

    private static readonly string[] AnnotationTools =
        ["annotate-laser", "annotate-pen", "annotate-highlighter", "annotate-eraser"];

    [Fact]
    public void Annotation_tools_read_their_selection_on_the_layer_while_sharing()
    {
        var controls = Defaults.Config().Controls;
        foreach (var tool in AnnotationTools)
        {
            var spec = controls[tool];
            Assert.True(spec.StateFromSelection, $"{tool} should read state from its selection");
            // Searched for beyond the meeting window only while sharing, and
            // left to UI Automation, since the layer is not the meeting's page.
            Assert.True(TeamsClient.MayLookElsewhere(spec, Sharing), tool);
            Assert.False(TeamsClient.MayLookElsewhere(spec, NotSharing), tool);
            Assert.True(TeamsClient.IsGatedOff(spec, NotSharing), tool);
            Assert.True(DomActuator.LeavesToUiAutomation(spec), tool);
            // Only on the layer, which annotation opens: nothing to hover open.
            Assert.Null(spec.RevealHostAutomationId);
            // Not PowerPoint Live's: no ink color, role or slide-show surface.
            Assert.False(spec.ColorFromName, tool);
            Assert.Null(spec.RequiresRole);
            Assert.Null(spec.Surface);
            Assert.Null(spec.Validate());
        }

        // As captured: laser, pen, highlighter and eraser.
        Assert.Equal(
            new[] { "InkToolButtonId-7", "InkToolButtonId-1", "InkToolButtonId-5", "InkToolButtonId-6" },
            AnnotationTools.Select(tool => controls[tool].AutomationId).ToArray());
    }
}
