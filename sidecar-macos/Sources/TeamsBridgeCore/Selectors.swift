import Foundation

struct ControlSpec {
    var automationId = ""

    /**
     * Accessible name to match when there is no identifier to go on.
     *
     * One control needs this: the button that answers Teams' "Stop presenting?"
     * confirmation, whose buttons carry no DOM id at all. Localized, unlike an
     * identifier, which is why it is the last resort rather than the first.
     */
    var name: String?

    /// Keeps a name match inside a particular part of the page - the
    /// confirmation dialog - so it cannot pick up a toolbar button that happens
    /// to read the same. Chromium publishes this as AXDOMClassList on macOS and
    /// as ClassName on Windows.
    var withinClass: String?

    var menu: String?
    var submenu: String?
    var menuItemAutomationId: String?
    var menuItemToggleAutomationId: String?
    var menuItemName: String?
    var menuItemOffName: String?
    var requiresRole: String?
    var activePattern: String?
    var inactivePattern: String?
    var activeWhenPresentAutomationId: String?
    var offAutomationId: String?
    var offName: String?
    var surface: String?
    var colorFromName = false
    var stateFromSelection = false
    var stateFromFullDescription = false

    /**
     * Another control whose state decides whether this one is looked for in
     * Teams' other windows. The Windows sidecar needs this because it searches
     * one window at a time; every walk here already covers all of them, so it
     * is carried for parity and read nowhere.
     */
    var otherWindowsWhile: String?

    /**
     * Teams may answer this menu item with a dialog of its own - "Stop
     * recording?" - which Escape or a press on the popup's container would
     * cancel, so the menu is closed without either. See gentleDismissal.
     */
    var mayOpenDialog = false

    /**
     * What a folded window still shows when this control is out of sight in
     * it: Teams' sharing bar folds down to "Stop sharing" and lays out
     * annotation only while hovered. The Windows sidecar posts a mouse move
     * into that window to open it; macOS has no way to hover a window without
     * moving the pointer, so this is carried for parity and read nowhere.
     */
    var revealHostAutomationId: String?

    var activeRegex: NSRegularExpression? { Self.compile(activePattern) }
    var inactiveRegex: NSRegularExpression? { Self.compile(inactivePattern) }
    var menuItemRegex: NSRegularExpression? { Self.compile(menuItemName) }
    var menuItemOffRegex: NSRegularExpression? { Self.compile(menuItemOffName) }
    var offRegex: NSRegularExpression? { Self.compile(offName) }
    var nameRegex: NSRegularExpression? { Self.compile(name) }

    /// Whether the state comes from the control's own localized name, which is
    /// what language detection and label capture need to see.
    var publishesLabel: Bool {
        !stateFromSelection && !stateFromFullDescription && (menu ?? "").isEmpty &&
            (activeRegex != nil || inactiveRegex != nil)
    }

    static func compile(_ pattern: String?) -> NSRegularExpression? {
        guard let pattern, !pattern.isEmpty else { return nil }
        return try? NSRegularExpression(pattern: pattern, options: [.caseInsensitive])
    }

    func matches(_ regex: NSRegularExpression?, text: String) -> Bool {
        guard let regex, !text.isEmpty else { return false }
        let range = NSRange(text.startIndex..., in: text)
        return regex.firstMatch(in: text, options: [], range: range) != nil
    }
}

/**
 * How a shared deck is recognized and read.
 *
 * Defaults match the Windows sidecar's PowerPointLive section, and - as there -
 * the whole block is overlayable, because the ids change when Teams updates and
 * selectors.json is where that gets corrected without a rebuild. macOS used to
 * hard-code these in Swift, which meant the file's own advice ("after a Teams
 * update, correct the ids below") fixed Windows and silently did nothing here.
 */
struct PowerPointLiveConfig {
    var rootAutomationId = "ppt-previewer-root"
    var presenterMarkerAutomationId = "stopPresentingPptBtn"
    var attendeeMarkerAutomationId = "takeControlPptBtn"
    var slidePositionPattern = #"^\s*(\d+)\s*(?:of|/)\s*(\d+)\s*$"#
    var toolColorPattern = #"^[^:]+:\s*([^,]+?)\s*(?:,|$)"#
    var toolThicknessPattern = #"Thickness\s*(\d+)"#

    /// The container named after the live slide; the slide is the 16:9 image inside it.
    var slideContainerAutomationId = "slideshow-app-container"

    /**
     * The thickness slider in a drawing tool's flyout, matched by name because
     * Teams generates its DOM id per render.
     */
    var inkThicknessPattern = #"^\s*Ink thickness\s*$"#

    /**
     * The laser's arrow options, which share the pen's flyout and are radio
     * buttons like every colour swatch - so they have to be told apart by name.
     */
    var arrowOptionPattern = #"^(No arrow|Single arrow|Double arrows)$"#

    /**
     * Roles a filmstrip slide may carry. Chromium does not map list items to a
     * single macOS role, so the slide-sized descendants of an AXList with any
     * of these roles count. Overlayable once a Mac capture says which it is.
     */
    var filmstripItemRoles = ["AXGroup", "AXStaticText", "AXRow", "AXCell", "AXButton", "AXRadioButton"]

    var slidePositionRegex: NSRegularExpression? { ControlSpec.compile(slidePositionPattern) }
    var toolColorRegex: NSRegularExpression? { ControlSpec.compile(toolColorPattern) }
    var toolThicknessRegex: NSRegularExpression? { ControlSpec.compile(toolThicknessPattern) }
    var inkThicknessRegex: NSRegularExpression? { ControlSpec.compile(inkThicknessPattern) }
    var arrowOptionRegex: NSRegularExpression? { ControlSpec.compile(arrowOptionPattern) }
}

/**
 * The meeting timer, matching the Windows sidecar's TimerSpec.
 *
 * None of its controls carry an identifier, and the remaining time exists only
 * in the accessible name of the button holding them: "Timer controls, 4 min,
 * 57 sec remaining". Every pattern is therefore matched against a localized
 * string, and every one is overlayable for that reason.
 */
struct TimerConfig {
    var controlsPattern = #"^\s*Timer controls\b"#
    var pausePattern = #"^\s*Pause timer\s*$"#
    var resumePattern = #"^\s*Resume timer\s*$"#
    var resetPattern = #"^\s*Reset timer\s*$"#
    /// What the toggle becomes once time is up. Matched to recognise expiry and
    /// never pressed: it ends the timer for everyone in the meeting.
    var cancelPattern = #"^\s*Cancel timer for everyone\s*$"#
    var hoursPattern = #"(\d+)\s*hr"#
    var minutesPattern = #"(\d+)\s*min"#
    var secondsPattern = #"(\d+)\s*sec"#
}

public struct SelectorConfig {
    var version = 2
    var meetingProbeAutomationId = "microphone-button"
    var fullToolbarAutomationId = "callingButtons-showMoreBtn"

    /// The pre-join screen's Join button, which Teams renders with this DOM id.
    /// While it is on screen the meeting can start at any moment, so the helper
    /// looks more often (#66). Empty turns that off. Matches the Windows sidecar.
    var preJoinAutomationId = "prejoin-join-button"

    /**
     * Any one of these proves a meeting window.
     *
     * While a flyout is open Teams drops the whole meeting toolbar from the
     * accessibility tree and exposes only the popup, so probing for the mic
     * button alone reads as "meeting ended" every time a menu is opened - and
     * every control, the reaction that is sitting right there in the open
     * flyout included, then answers "not in a meeting". That is what testers
     * hit on #7: the first reaction worked, the flyout stayed open, and
     * nothing worked again until it was closed by hand.
     *
     * The last two live in the reactions flyout, so they survive exactly the
     * case the mic button does not. Matches the Windows sidecar's MeetingMarkers.
     */
    var meetingMarkerAutomationIds = [
        "microphone-button", "hangup-button", "raisehands-button", "like-button",
    ]

    var controls: [String: ControlSpec] = [:]
    var powerPointLive = PowerPointLiveConfig()
    var timer = TimerConfig()

    /// The markers actually searched for, with the probe always among them.
    /// Overriding one without the other should narrow a meeting's definition,
    /// never leave it unable to recognise the window it is configured for.
    var meetingMarkers: [String] {
        var seen = Set<String>()
        return ([meetingProbeAutomationId] + meetingMarkerAutomationIds)
            .filter { !$0.isEmpty && seen.insert($0).inserted }
    }

    /**
     * Identifiers that exist only while one of our own flyouts is open.
     *
     * Used to tell "a menu is covering the toolbar", which is recoverable, from
     * "the meeting ended", which is not. Taken from the control map rather than
     * hard-coded so an overlay that renames a menu item keeps working, and
     * templated entries are skipped because '{arg}' matches nothing on its own.
     */
    var flyoutItemAutomationIds: [String] {
        var seen = Set<String>()
        var out: [String] = []
        for spec in controls.values {
            guard let menu = spec.menu, !menu.isEmpty else { continue }
            for id in [spec.menuItemAutomationId, spec.menuItemToggleAutomationId] {
                guard let id, !id.isEmpty, !id.contains("{arg}") else { continue }
                if seen.insert(id).inserted { out.append(id) }
            }
        }
        return out.sorted()
    }
}

public enum Defaults {
    public static func config() -> SelectorConfig {
        var c = SelectorConfig()
        c.controls = [
            "mute": ControlSpec(
                automationId: "microphone-button",
                activePattern: #"unmute"#,
                inactivePattern: #"^\s*mute\b"#
            ),
            "camera": ControlSpec(
                automationId: "video-button",
                activePattern: #"camera\s+off"#,
                inactivePattern: #"camera\s+on"#
            ),
            // The camera's menu item carries the device id as its DOM id, as on
            // Windows. Whether Teams for Mac uses AVFoundation's uniqueID for it
            // is the first thing to confirm on a Mac; the overlay can retarget it.
            "camera-select": ControlSpec(menu: "video-button-configure", menuItemAutomationId: "{arg}"),
            "camera-swap": ControlSpec(menu: "video-button-configure", menuItemAutomationId: "{arg}"),
            "leave": ControlSpec(automationId: "hangup-button"),
            "share": ControlSpec(
                automationId: "share-button",
                activePattern: #"stop\s+(sharing|presenting)"#,
                inactivePattern: #"^\s*share\b"#
            ),
            "chat": ControlSpec(automationId: "chat-button"),
            "people": ControlSpec(automationId: "roster-button"),
            // Matches the Windows sidecar's defaults; see sidecar/Defaults.cs.
            "record": ControlSpec(
                menu: "callingButtons-showMoreBtn",
                menuItemAutomationId: "recording-button",
                activeWhenPresentAutomationId: "recording-indicator-custom",
                otherWindowsWhile: "share",
                mayOpenDialog: true
            ),
            "annotate": ControlSpec(
                automationId: "annotation-button",
                activeWhenPresentAutomationId: "annotationClickThroughButton",
                otherWindowsWhile: "share",
                revealHostAutomationId: "share-button"
            ),
            "annotate-laser": annotationTool("InkToolButtonId-7"),
            "annotate-pen": annotationTool("InkToolButtonId-1"),
            "annotate-highlighter": annotationTool("InkToolButtonId-5"),
            "annotate-eraser": annotationTool("InkToolButtonId-6"),
            "hand": ControlSpec(
                menu: "reaction-menu-button",
                menuItemAutomationId: "raisehands-button"
            ),
            "react-like": ControlSpec(menu: "reaction-menu-button", menuItemAutomationId: "like-button"),
            "react-love": ControlSpec(menu: "reaction-menu-button", menuItemAutomationId: "heart-button"),
            "react-applause": ControlSpec(menu: "reaction-menu-button", menuItemAutomationId: "applause-button"),
            "react-laugh": ControlSpec(menu: "reaction-menu-button", menuItemAutomationId: "laugh-button"),
            "react-wow": ControlSpec(menu: "reaction-menu-button", menuItemAutomationId: "surprised-button"),
            "blur": ControlSpec(
                menu: "video-button-configure",
                menuItemName: #"^\s*standard\s+blur\s*$|Standardunschärfe|Standardblur"#,
                menuItemOffName: #"^\s*no\s+background\s+effect\s*$|Kein Hintergrundeffekt"#
            ),
            "music-mode": ControlSpec(
                menu: "audio-button-configure",
                menuItemName: #"^\s*high\s+fidelity\s+music\s+mode\s*$"#
            ),
            "ppt-prev": ControlSpec(automationId: "prevSlideButton", surface: "slideShow"),
            "ppt-next": ControlSpec(automationId: "nextSlideButton", surface: "slideShow"),
            "ppt-grid": ControlSpec(
                automationId: "gridViewToolbarButton",
                activeWhenPresentAutomationId: "fluent-grid-view",
                offName: #"^\s*close\s+grid\s+view\s*$"#,
                surface: "slideShow"
            ),
            "ppt-sync": ControlSpec(automationId: "syncToPresenterToolbarButton", surface: "slideShow"),
            "ppt-popout": ControlSpec(automationId: "popout-content-button"),
            "ppt-take-control": ControlSpec(automationId: "takeControlPptBtn", requiresRole: "attendee"),
            "ppt-high-contrast": ControlSpec(
                menu: "toolbarChangeViewButton",
                menuItemAutomationId: "toolbarHighContrastOverflowButton",
                surface: "slideShow"
            ),
            "ppt-stop-presenting": ControlSpec(automationId: "stopPresentingPptBtn", requiresRole: "presenter"),
            // Teams asks before ending a presentation for everyone, and the key
            // answers that dialog when it is held down. The dialog's buttons
            // carry no DOM id, so this is the one control matched by name -
            // and therefore the one control that needs editing if Teams is not
            // in English.
            "ppt-stop-presenting-confirm": ControlSpec(
                name: #"^\s*Stop presenting\s*$"#,
                withinClass: "ui-dialog",
                requiresRole: "presenter"
            ),
            "ppt-private-view": ControlSpec(
                automationId: "toggleEnablePrivateViewingButton",
                requiresRole: "presenter",
                activePattern: #"^\s*Prevent\b"#,
                inactivePattern: #"^\s*Allow\b"#,
                stateFromFullDescription: true
            ),
            "ppt-refresh": ControlSpec(
                automationId: "toolbarRefreshButton",
                requiresRole: "presenter",
                surface: "slideShow"
            ),
            "ppt-cursor": ControlSpec(
                automationId: "ink-tool-4",
                requiresRole: "presenter",
                surface: "slideShow",
                colorFromName: true,
                stateFromSelection: true
            ),
            "ppt-laser": ControlSpec(
                automationId: "ink-tool-3",
                requiresRole: "presenter",
                surface: "slideShow",
                colorFromName: true,
                stateFromSelection: true
            ),
            "ppt-pen": ControlSpec(
                automationId: "ink-tool-0",
                requiresRole: "presenter",
                surface: "slideShow",
                colorFromName: true,
                stateFromSelection: true
            ),
            "ppt-highlighter": ControlSpec(
                automationId: "ink-tool-1",
                requiresRole: "presenter",
                surface: "slideShow",
                colorFromName: true,
                stateFromSelection: true
            ),
            "ppt-eraser": ControlSpec(
                automationId: "ink-tool-2",
                requiresRole: "presenter",
                surface: "slideShow",
                colorFromName: true,
                stateFromSelection: true
            ),
            "ppt-copy-link": ControlSpec(
                menu: "toolbarShareButton",
                menuItemAutomationId: "toolbarShareButtonMenuListCopyLinkItem",
                requiresRole: "presenter",
                surface: "slideShow"
            ),
            "ppt-hide-presenter-view": ControlSpec(
                menu: "toolbarChangeViewButton",
                menuItemAutomationId: "toolbarPresenterUIHideOverflowButton",
                menuItemToggleAutomationId: "toolbarPresenterUIShowOverflowButton",
                requiresRole: "presenter",
                activeWhenPresentAutomationId: "notes-pane-parent",
                surface: "slideShow"
            ),
            "ppt-layout-content": ControlSpec(
                menu: "ppt-sharing-layout-toolbar",
                menuItemAutomationId: "pptContentOnlyButton",
                requiresRole: "presenter"
            ),
            "ppt-layout-cameo": ControlSpec(
                menu: "ppt-sharing-layout-toolbar",
                menuItemAutomationId: "pptCameoButton",
                requiresRole: "presenter"
            ),
        ]
        return c
    }

    /// One of the drawing tools on the annotation layer; see sidecar/Defaults.cs.
    private static func annotationTool(_ automationId: String) -> ControlSpec {
        ControlSpec(automationId: automationId, stateFromSelection: true, otherWindowsWhile: "share")
    }

    public static func overlay(_ base: SelectorConfig, json: String) -> SelectorConfig {
        guard let data = json.data(using: .utf8),
              let obj = try? JSONSerialization.jsonObject(with: data) as? [String: Any] else {
            return base
        }
        var cfg = base
        if let v = obj["meetingProbeAutomationId"] as? String, !v.isEmpty {
            cfg.meetingProbeAutomationId = v
        }
        if let v = obj["fullToolbarAutomationId"] as? String, !v.isEmpty {
            cfg.fullToolbarAutomationId = v
        }
        if let v = obj["preJoinAutomationId"] as? String {
            cfg.preJoinAutomationId = v
        }
        if let v = obj["meetingMarkerAutomationIds"] as? [String] {
            let kept = v.filter { !$0.isEmpty }
            if !kept.isEmpty { cfg.meetingMarkerAutomationIds = kept }
        }
        if let ppt = obj["powerPointLive"] as? [String: Any] {
            if let v = ppt["rootAutomationId"] as? String, !v.isEmpty {
                cfg.powerPointLive.rootAutomationId = v
            }
            if let v = ppt["presenterMarkerAutomationId"] as? String, !v.isEmpty {
                cfg.powerPointLive.presenterMarkerAutomationId = v
            }
            if let v = ppt["attendeeMarkerAutomationId"] as? String, !v.isEmpty {
                cfg.powerPointLive.attendeeMarkerAutomationId = v
            }
            if let v = ppt["slidePositionPattern"] as? String, !v.isEmpty {
                cfg.powerPointLive.slidePositionPattern = v
            }
            if let v = ppt["toolColorPattern"] as? String, !v.isEmpty {
                cfg.powerPointLive.toolColorPattern = v
            }
            if let v = ppt["toolThicknessPattern"] as? String, !v.isEmpty {
                cfg.powerPointLive.toolThicknessPattern = v
            }
            if let v = ppt["slideContainerAutomationId"] as? String, !v.isEmpty {
                cfg.powerPointLive.slideContainerAutomationId = v
            }
            if let v = ppt["inkThicknessPattern"] as? String, !v.isEmpty {
                cfg.powerPointLive.inkThicknessPattern = v
            }
            if let v = ppt["arrowOptionPattern"] as? String, !v.isEmpty {
                cfg.powerPointLive.arrowOptionPattern = v
            }
            if let v = ppt["filmstripItemRoles"] as? [String] {
                let kept = v.filter { !$0.isEmpty }
                if !kept.isEmpty { cfg.powerPointLive.filmstripItemRoles = kept }
            }
        }
        if let timer = obj["timer"] as? [String: Any] {
            func take(_ key: String, _ path: WritableKeyPath<TimerConfig, String>) {
                if let v = timer[key] as? String, !v.isEmpty { cfg.timer[keyPath: path] = v }
            }
            take("controlsPattern", \.controlsPattern)
            take("pausePattern", \.pausePattern)
            take("resumePattern", \.resumePattern)
            take("resetPattern", \.resetPattern)
            take("cancelPattern", \.cancelPattern)
            take("hoursPattern", \.hoursPattern)
            take("minutesPattern", \.minutesPattern)
            take("secondsPattern", \.secondsPattern)
        }
        guard let controls = obj["controls"] as? [String: Any] else { return cfg }
        for (key, raw) in controls {
            guard let o = raw as? [String: Any] else { continue }
            var spec = cfg.controls[key] ?? ControlSpec()
            if let v = o["automationId"] as? String { spec.automationId = v }
            if let v = o["name"] as? String { spec.name = v }
            if let v = o["withinClass"] as? String { spec.withinClass = v }
            if let v = o["menu"] as? String { spec.menu = v }
            if let v = o["submenu"] as? String { spec.submenu = v }
            if let v = o["menuItemAutomationId"] as? String { spec.menuItemAutomationId = v }
            if let v = o["menuItemToggleAutomationId"] as? String { spec.menuItemToggleAutomationId = v }
            if let v = o["menuItemName"] as? String { spec.menuItemName = v }
            if let v = o["menuItemOffName"] as? String { spec.menuItemOffName = v }
            if let v = o["requiresRole"] as? String { spec.requiresRole = v }
            if let v = o["activePattern"] as? String { spec.activePattern = v }
            if let v = o["inactivePattern"] as? String { spec.inactivePattern = v }
            if let v = o["activeWhenPresentAutomationId"] as? String { spec.activeWhenPresentAutomationId = v }
            if let v = o["offAutomationId"] as? String { spec.offAutomationId = v }
            if let v = o["offName"] as? String { spec.offName = v }
            if let v = o["surface"] as? String { spec.surface = v }
            if let v = o["colorFromName"] as? Bool { spec.colorFromName = v }
            if let v = o["stateFromSelection"] as? Bool { spec.stateFromSelection = v }
            if let v = o["stateFromFullDescription"] as? Bool { spec.stateFromFullDescription = v }
            if let v = o["otherWindowsWhile"] as? String { spec.otherWindowsWhile = v }
            if let v = o["mayOpenDialog"] as? Bool { spec.mayOpenDialog = v }
            if let v = o["revealHostAutomationId"] as? String { spec.revealHostAutomationId = v }
            cfg.controls[key] = spec
        }
        return cfg
    }
}

func fillArg(_ template: String?, _ arg: String?, forRegex: Bool = false) -> String? {
    guard let template, template.contains("{arg}") else { return template }
    let value = arg ?? ""
    let inserted = forRegex ? NSRegularExpression.escapedPattern(for: value) : value
    return template.replacingOccurrences(of: "{arg}", with: inserted)
}
