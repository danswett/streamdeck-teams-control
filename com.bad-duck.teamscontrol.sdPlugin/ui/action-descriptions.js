/*
 * What each key does, shown in its property inspector.
 *
 * Hand-written, not generated: these say what the key does, what its state
 * means and when it is available, which is more than the one-line tooltip the
 * action list shows and cannot be derived from it.
 *
 * Every action must have an entry, and every entry must match a real action -
 * tests/marketplace.test.ts fails on either.
 */
globalThis.ACTION_DESCRIPTIONS = {
	"com.bad-duck.teamscontrol.direct-mode":
		"Enables or disables Direct mode for every control in this plugin, without restarting Stream Deck. OFF means disabled; WAITING means enabled but unavailable; ACTIVE means the Teams Direct connection is usable. The port is shared by all Direct Mode keys. This button never opens or closes Teams' debugging port.",

	"com.bad-duck.teamscontrol.mute":
		"Mutes and unmutes your microphone. The key follows the live state, so it stays correct when you mute in Teams itself, from a keyboard shortcut, or on a headset.",

	"com.bad-duck.teamscontrol.camera":
		"Turns your camera on or off. The key follows the live state, including changes made in Teams itself.",

	"com.bad-duck.teamscontrol.camera-select":
		"Switches Teams to the webcam chosen below, without toggling your camera on or off. The list comes from Windows and includes virtual cameras. The key shows availability, not the currently selected webcam.",

	"com.bad-duck.teamscontrol.camera-swap":
		"Swaps between two different webcams. If Teams is using the first camera, selects the second; otherwise selects the first. Reads Teams on every press, so changes made elsewhere stay in sync. Both devices must be available. Preserves video on/off; the key shows availability, not the selected webcam. Advanced Settings allows certain video settings to be set per camera if necessary.",

	"com.bad-duck.teamscontrol.hand":
		"Raises or lowers your hand. It lives in Teams' React flyout, which the key opens, clicks and closes in one press. That flyout cannot be read without opening it, so the key shows whatever your last press set.",

	"com.bad-duck.teamscontrol.react-like":
		"Sends a Like reaction. Reactions live in Teams' React flyout, which the key opens, clicks and closes in one press. A reaction is momentary, so the key shows no state.",
	"com.bad-duck.teamscontrol.react-love":
		"Sends a Love reaction. Reactions live in Teams' React flyout, which the key opens, clicks and closes in one press. A reaction is momentary, so the key shows no state.",
	"com.bad-duck.teamscontrol.react-applause":
		"Sends an Applause reaction. Reactions live in Teams' React flyout, which the key opens, clicks and closes in one press. A reaction is momentary, so the key shows no state.",
	"com.bad-duck.teamscontrol.react-laugh":
		"Sends a Laugh reaction. Reactions live in Teams' React flyout, which the key opens, clicks and closes in one press. A reaction is momentary, so the key shows no state.",
	"com.bad-duck.teamscontrol.react-wow":
		"Sends a Wow reaction. Reactions live in Teams' React flyout, which the key opens, clicks and closes in one press. A reaction is momentary, so the key shows no state.",

	"com.bad-duck.teamscontrol.blur":
		"Turns background blur on or off. It sits in Teams' video options flyout, which the key opens and closes for you. That flyout cannot be read without opening it, so the key shows whatever your last press set.",

	"com.bad-duck.teamscontrol.music-mode":
		"Turns Teams' High fidelity music mode on or off from the audio options flyout. Teams only shows the switch there once you tick 'Display in the microphone dropdown menu' under High fidelity music mode in its device settings. The key lights while music mode is on; Teams only reveals the setting while that flyout is open, so the key learns it from your first press. If you were typing a chat message, the cursor stays where it was.",

	"com.bad-duck.teamscontrol.share":
		"Opens Teams' share tray, and stops sharing when you already are. The key follows the live state.",

	"com.bad-duck.teamscontrol.chat":
		"Shows or hides the meeting chat pane. Teams reports no state for this button, so the key does not light up.",

	"com.bad-duck.teamscontrol.people":
		"Shows or hides the participant roster. Teams reports no state for this button, so the key does not light up.",

	"com.bad-duck.teamscontrol.record":
		"Starts or stops recording the meeting from Teams' More menu, which also starts or stops transcription where your organization pairs the two. Teams asks you to confirm in its own dialog before it starts or stops a recording, so answer it in Teams. The key turns red while the meeting is being recorded or transcribed, whoever started it. Only works where Teams lets you record.",

	"com.bad-duck.teamscontrol.annotate":
		"Starts or stops annotation while you share your screen or a window, so attendees can draw on what you share. Teams keeps the button on its sharing bar, which folds away while the mouse is elsewhere, so the key opens that bar to press it. The key stays dim when you are not sharing and lights up while annotation is on. Pair it with the Annotate tool keys to pick the laser pointer, pen, highlighter or eraser. A deck shared through PowerPoint Live has its own pen, laser and highlighter keys instead.",

	"com.bad-duck.teamscontrol.annotate-laser":
		"Selects the laser pointer on a shared screen or window while annotation is on, so you can point without drawing. The key stays dim until annotation starts, then lights while the laser is the tool in use, including when you pick it in Teams.",

	"com.bad-duck.teamscontrol.annotate-pen":
		"Selects the pen on a shared screen or window while annotation is on. The key stays dim until annotation starts, then lights while the pen is the tool in use, including when you pick it in Teams. Color and thickness are chosen in Teams.",

	"com.bad-duck.teamscontrol.annotate-highlighter":
		"Selects the highlighter on a shared screen or window while annotation is on. The key stays dim until annotation starts, then lights while the highlighter is the tool in use, including when you pick it in Teams. Color and thickness are chosen in Teams.",

	"com.bad-duck.teamscontrol.annotate-eraser":
		"Selects the eraser on a shared screen or window while annotation is on, to remove what has been drawn. The key stays dim until annotation starts, then lights while the eraser is the tool in use, including when you pick it in Teams.",

	"com.bad-duck.teamscontrol.leave":
		"Leaves the meeting. This cannot be undone, so the key offers a press-and-hold guard below: with it on, the key must be held for about a second, and a quick tap is ignored rather than reported as an error. Off by default.",

	"com.bad-duck.teamscontrol.ppt-prev":
		"Goes back one slide. As the presenter this moves the deck for everyone; as an attendee it moves your view only, and the Sync key brings you back. Available whenever a deck is being presented.",

	"com.bad-duck.teamscontrol.ppt-next":
		"Advances one slide. As the presenter this moves the deck for everyone; as an attendee it moves your view only, and the Sync key brings you back. Available whenever a deck is being presented.",

	"com.bad-duck.teamscontrol.ppt-slide-current":
		"Shows the slide you are presenting on the touch strip, bordered in red the way Teams marks the live slide. It is the live slide rather than a thumbnail of it, so a build that has not fired yet is missing here too, and ink appears as you draw it. Turn the dial to move through the deck, and press it for grid view. Moving through the deck needs presenter view open; the picture itself does not. Off until you turn it on, and the picture never leaves this computer.",

	"com.bad-duck.teamscontrol.ppt-slide-next":
		"Shows the slide after the one you are presenting, so you can see what is coming without leaving the current slide. It comes from the presenter-view filmstrip, so presenter view has to be open, and it shows that slide fully built. Off until you turn it on, and the picture never leaves this computer.",

	"com.bad-duck.teamscontrol.timer-dial":
		"Shows the meeting timer on the touch strip: the time left, and a bar that starts full and empties as it runs. Press to start or pause it, and hold to reset it to the beginning. Teams publishes only the time remaining and never the length the timer was set to, so the bar is measured against the longest time seen since the timer appeared — setting a shorter timer part-way through leaves the bar reading low until the next reset.",

	"com.bad-duck.teamscontrol.ppt-status":
		"Shows how far through the deck you are, as \"3/19\". Not pressable: everything you might want to do to a slide already has its own key. It can also show the slide itself above the count — off until you turn it on, refreshed when you change slide, and the picture never leaves this computer.",

	"com.bad-duck.teamscontrol.ppt-ink-color-dial":
		"Turns the selected pen, highlighter or laser through its colors. The palette belongs to the tool rather than to Teams - the pen and the highlighter offer different sets - so the dial reads whichever one is in front of it, and wraps at the ends. Turning shows the color you are heading for; it is applied when you stop. Goes quiet for the cursor and the eraser, which have no color.",

	"com.bad-duck.teamscontrol.ppt-ink-thickness-dial":
		"Sets how thick the selected pen or highlighter draws, over Teams' own range of 1 to 6. Turning shows the thickness you are heading for; it is applied when you stop. Goes quiet for the laser, the cursor and the eraser, none of which have a thickness.",


	"com.bad-duck.teamscontrol.ppt-sync":
		"Returns you to the slide the presenter is on, after you have moved through the deck privately. Attendee only. Teams only offers this while you are actually out of step, so the key reads 'In sync' the rest of the time.",

	"com.bad-duck.teamscontrol.ppt-grid":
		"Opens the grid of slide thumbnails, and closes it again. A real toggle, so the key stays lit while the grid is open. Opening the grid removes every other PowerPoint Live control from Teams' UI, which makes this the one key that keeps working while it is up.",

	"com.bad-duck.teamscontrol.ppt-high-contrast":
		"Switches the slides to high contrast for you only - the presenter and everyone else see them unchanged. A toggle, so the key shows whether it is on.",


	"com.bad-duck.teamscontrol.ppt-take-control":
		"Takes control of a deck someone else is presenting. Attendee only, and the one key that changes your role: a successful press makes you the presenter, which dims this key and lights up the presenter keys.",

	"com.bad-duck.teamscontrol.ppt-popout":
		"Moves the shared content into its own window, so you can put it on another screen.",


	"com.bad-duck.teamscontrol.ppt-laser":
		"Selects the laser pointer. The drawing tools are a single-select group, so the key lights while this is the active tool and follows the tool you pick in Teams' own toolbar. The key is drawn in the color the pointer will actually use. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-pen":
		"Selects the pen. The drawing tools are a single-select group, so the key lights while this is the active tool and follows the tool you pick in Teams' own toolbar. The key is drawn in the color the pen will actually draw in. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-highlighter":
		"Selects the highlighter. The drawing tools are a single-select group, so the key lights while this is the active tool and follows the tool you pick in Teams' own toolbar. The key is drawn in the color the highlighter will actually draw in. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-eraser":
		"Selects the eraser, which removes annotations you have drawn. The key lights while it is the active tool. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-cursor":
		"Puts the drawing tools away and goes back to the ordinary cursor. The key lights while no drawing tool is in use. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-private-view":
		"Lets attendees move through the deck on their own, or stops them. The key shows the current setting: the eye is struck through while private viewing is off. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-hide-presenter-view":
		"Shows or hides your notes and thumbnails, on your own screen only. The key shows the current state: the podium is struck through while presenter view is up, because pressing it will hide it. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-refresh":
		"Reloads the deck so you present the latest saved version, after it has been edited during the meeting. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-copy-link":
		"Copies a link to the deck you are presenting to the clipboard, through Teams' Share flyout. Presenter only.",

	"com.bad-duck.teamscontrol.ppt-layout-content":
		"Shows the slides on their own, without your camera placed on them. Presenter only, and offered only while a different layout is in use.",

	"com.bad-duck.teamscontrol.ppt-layout-cameo":
		"Places your camera feed onto the slide. Presenter only, and needs your camera on: Teams still lists the option with the camera off but disables it, so the key dims.",

	"com.bad-duck.teamscontrol.ppt-stop-presenting":
		"Stops sharing the deck, which ends the presentation for everyone. A press opens the \"Stop presenting?\" dialog Teams shows; keep the key held to answer it, or release and answer on screen. Presenter only."
};
