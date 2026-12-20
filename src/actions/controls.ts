import streamDeck, { action, type KeyDownEvent, type SendToPluginEvent } from "@elgato/streamdeck";
import type { JsonValue } from "@elgato/utils";

import { bridge, type TeamsState } from "../bridge";
import { cameraArgument, type CameraSettings } from "../camera-settings";
import {
	renderEmoji,
	renderGlyph,
	renderHandFrame,
	renderReaction,
	renderReactionFrame,
	renderSimple,
	renderToggle,
	renderTool
} from "../icons";
import { GuardedAction, TeamsAction, usable } from "./base";

@action({ UUID: "com.bad-duck.teamscontrol.mute" })
export class MuteAction extends TeamsAction {
	protected override targetFor(): string {
		return "mute";
	}

	protected override draw(state: TeamsState): string {
		// `mute` is true when muted. The slashed glyph already communicates the
		// state, so both sides stay white rather than turning red.
		return renderToggle({
			onKey: "micOff",
			offKey: "mic",
			onTone: "on",
			offTone: "on",
			unknownKey: "mic",
			active: state.states["mute"],
			available: usable(state, "mute")
		});
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.camera" })
export class CameraAction extends TeamsAction {
	protected override targetFor(): string {
		return "camera";
	}

	protected override draw(state: TeamsState): string {
		// `camera` is true when the camera is on; the off glyph carries the slash.
		return renderToggle({
			onKey: "camera",
			offKey: "cameraOff",
			onTone: "on",
			offTone: "on",
			active: state.states["camera"],
			available: usable(state, "camera")
		});
	}
}

abstract class WebcamAction extends TeamsAction<CameraSettings> {
	protected abstract override targetFor(): string;

	/** Each webcam action has its own mark, so it reads apart from the Camera key beside it. */
	protected abstract glyph(): string;

	protected override draw(state: TeamsState): string {
		return renderSimple(this.glyph(), usable(state, this.targetFor()));
	}

	override async onSendToPlugin(ev: SendToPluginEvent<JsonValue, CameraSettings>): Promise<void> {
		if (typeof ev.payload !== "object" || ev.payload === null ||
			!("event" in ev.payload) ||
			(ev.payload.event !== "webcams" && ev.payload.event !== "webcams-second")) return;

		const result = await bridge.cameras();
		// The user may have selected another key while enumeration was running.
		if (streamDeck.ui.action?.id !== ev.action.id) return;
		await streamDeck.ui.sendToPropertyInspector({
			event: ev.payload.event,
			items: (result.cameras ?? []).map((camera) => ({ label: camera.name, value: camera.id })),
			error: result.ok ? "" : result.error ?? "Could not load webcams"
		});
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.camera-select" })
export class SelectCameraAction extends WebcamAction {
	protected override targetFor(): string {
		return "camera-select";
	}

	protected override glyph(): string {
		return "cameraSelect";
	}

	protected override argFor(settings: CameraSettings): string | undefined {
		return cameraArgument(settings, false);
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.camera-swap" })
export class SwapCameraAction extends WebcamAction {
	protected override targetFor(): string {
		return "camera-swap";
	}

	protected override glyph(): string {
		return "cameraSwap";
	}

	protected override argFor(settings: CameraSettings): string | undefined {
		return cameraArgument(settings, true);
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.hand" })
export class HandAction extends TeamsAction {
	protected override targetFor(): string {
		return "hand";
	}

	protected override draw(state: TeamsState): string {
		// Uses the raised-hand emoji rather than a monochrome glyph, matching
		// how the reaction keys read.
		return renderEmoji("hand", usable(state, "hand"));
	}

	override async onKeyDown(ev: KeyDownEvent): Promise<void> {
		// Raising a hand reads as an upward motion, so this one lifts straight
		// up rather than wobbling like the reactions.
		if (usable(bridge.state, "hand")) {
			void this.playFrames(ev.action, (t) => renderHandFrame(t));
		}
		await super.onKeyDown(ev);
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.blur" })
export class BlurAction extends TeamsAction {
	protected override targetFor(): string {
		return "blur";
	}

	protected override draw(state: TeamsState): string {
		if (!usable(state, "blur")) return renderGlyph("blur", "unavailable");
		return renderGlyph("blur", state.states["blur"] ? "accent" : "on");
	}
}

/**
 * High fidelity music mode, a switch in Teams' audio options flyout. Like
 * blur, its state can only be read while that flyout is open, so the key
 * learns it from each press and stays white until the first one.
 */
@action({ UUID: "com.bad-duck.teamscontrol.music-mode" })
export class MusicModeAction extends TeamsAction {
	protected override targetFor(): string {
		return "music-mode";
	}

	protected override draw(state: TeamsState): string {
		if (!usable(state, "music-mode")) return renderGlyph("music", "unavailable");
		return renderGlyph("music", state.states["music-mode"] ? "accent" : "on");
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.share" })
export class ShareAction extends TeamsAction {
	protected override targetFor(): string {
		return "share";
	}

	protected override draw(state: TeamsState): string {
		return renderToggle({
			onKey: "shareStop",
			offKey: "share",
			onTone: "accent",
			offTone: "on",
			active: state.states["share"],
			available: usable(state, "share")
		});
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.chat" })
export class ChatAction extends TeamsAction {
	protected override targetFor(): string {
		return "chat";
	}

	protected override draw(state: TeamsState): string {
		return renderSimple("chat", usable(state, "chat"));
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.people" })
export class PeopleAction extends TeamsAction {
	protected override targetFor(): string {
		return "people";
	}

	protected override draw(state: TeamsState): string {
		return renderSimple("people", usable(state, "people"));
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.record" })
export class RecordAction extends TeamsAction {
	protected override targetFor(): string {
		return "record";
	}

	protected override draw(state: TeamsState): string {
		// Lit red while the meeting is being recorded or transcribed, by anyone:
		// that is what Teams' own indicator says, and the key reads it from there.
		// Stopping goes through Teams' "Stop recording?", answered in Teams.
		return renderToggle({
			onKey: "recordStop",
			offKey: "record",
			onTone: "danger",
			offTone: "on",
			active: state.states["record"],
			available: usable(state, "record")
		});
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.annotate" })
export class AnnotateAction extends TeamsAction {
	protected override targetFor(): string {
		return "annotate";
	}

	protected override draw(state: TeamsState): string {
		// Only offered while a screen or window is shared. Highlighted while
		// annotation is on, like background effects: the glyph has no "off" form.
		if (!usable(state, "annotate")) return renderGlyph("annotate", "unavailable");
		const on = state.states["annotate"];
		if (on === undefined) return renderGlyph("annotate", "unknown");
		return renderGlyph("annotate", on ? "accent" : "on");
	}
}

/**
 * One of the drawing tools on the layer Teams opens over a shared screen while
 * annotation is on. Like PowerPoint Live's, they are a single-select group, so
 * the key lights while its tool is the one in use, including a tool picked in
 * Teams itself. Drawn with PowerPoint Live's artwork in its default ink, which
 * is also what annotation starts with: red laser and pen, yellow highlighter.
 */
abstract class AnnotationToolAction extends TeamsAction {
	protected abstract readonly control: string;
	/** The PowerPoint Live tool whose artwork this key shares. */
	protected abstract readonly art: string;

	protected override targetFor(): string {
		return this.control;
	}

	protected override draw(state: TeamsState): string {
		return renderTool(this.art, {
			available: usable(state, this.control),
			active: state.states[this.control] ?? false
		});
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.annotate-laser" })
export class AnnotateLaserAction extends AnnotationToolAction {
	protected override readonly control = "annotate-laser";
	protected override readonly art = "ppt-laser";
}

@action({ UUID: "com.bad-duck.teamscontrol.annotate-pen" })
export class AnnotatePenAction extends AnnotationToolAction {
	protected override readonly control = "annotate-pen";
	protected override readonly art = "ppt-pen";
}

@action({ UUID: "com.bad-duck.teamscontrol.annotate-highlighter" })
export class AnnotateHighlighterAction extends AnnotationToolAction {
	protected override readonly control = "annotate-highlighter";
	protected override readonly art = "ppt-highlighter";
}

@action({ UUID: "com.bad-duck.teamscontrol.annotate-eraser" })
export class AnnotateEraserAction extends AnnotationToolAction {
	protected override readonly control = "annotate-eraser";
	protected override readonly art = "ppt-eraser";
}

/**
 * Base for the five meeting reactions. Each is its own action so they can be
 * dragged onto the deck individually, matching how Teams presents them.
 */
abstract class ReactionAction extends TeamsAction {
	protected abstract readonly reaction: string;

	protected override targetFor(): string {
		return this.reaction;
	}

	protected override draw(state: TeamsState): string {
		return renderReaction(this.reaction, usable(state, this.reaction));
	}

	override async onKeyDown(ev: KeyDownEvent): Promise<void> {
		// Started without awaiting so the key pops immediately; sending the
		// reaction involves opening a Teams flyout and takes noticeably longer.
		if (usable(bridge.state, this.reaction)) {
			void this.playFrames(ev.action, (t) => renderReactionFrame(this.reaction, t));
		}
		await super.onKeyDown(ev);
	}
}

@action({ UUID: "com.bad-duck.teamscontrol.react-like" })
export class ReactLikeAction extends ReactionAction {
	protected override readonly reaction = "react-like";
}

@action({ UUID: "com.bad-duck.teamscontrol.react-love" })
export class ReactLoveAction extends ReactionAction {
	protected override readonly reaction = "react-love";
}

@action({ UUID: "com.bad-duck.teamscontrol.react-applause" })
export class ReactApplauseAction extends ReactionAction {
	protected override readonly reaction = "react-applause";
}

@action({ UUID: "com.bad-duck.teamscontrol.react-laugh" })
export class ReactLaughAction extends ReactionAction {
	protected override readonly reaction = "react-laugh";
}

@action({ UUID: "com.bad-duck.teamscontrol.react-wow" })
export class ReactWowAction extends ReactionAction {
	protected override readonly reaction = "react-wow";
}

@action({ UUID: "com.bad-duck.teamscontrol.leave" })
export class LeaveAction extends GuardedAction {
	protected override targetFor(): string {
		return "leave";
	}

	protected override draw(state: TeamsState): string {
		return renderSimple("leave", usable(state, "leave"), "danger");
	}
}
