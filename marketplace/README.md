# Marketplace submission

Everything Maker Console asks for, kept beside the product so a submission can
be reproduced rather than reassembled from memory.

Regenerate the images with:

```bash
node tools/generate-marketplace.ts
```

They are rendered from the same glyph set the keys use, so the listing always
shows the artwork that actually ships.

| File | Purpose | Required size |
|---|---|---|
| `app-icon-288.png` | App icon | 288 × 288 PNG |
| `thumbnail.png` | Thumbnail | 1920 × 960 PNG |
| `gallery-1-live-state.png` | Gallery 1 of 7 | 1920 × 960 PNG |
| `gallery-2-meeting-controls.png` | Gallery 2 of 7 | 1920 × 960 PNG |
| `gallery-3-presenting.png` | Gallery 3 of 7 | 1920 × 960 PNG |
| `gallery-4-watching.png` | Gallery 4 of 7 | 1920 × 960 PNG |
| `gallery-5-profiles.png` | Gallery 5 of 7 | 1920 × 960 PNG |
| `gallery-6-decks.png` | Gallery 6 of 7 | 1920 × 960 PNG |
| `gallery-7-no-meeting.png` | Gallery 7 of 7 | 1920 × 960 PNG |
| `demo.mp4` | Gallery video | 1920 × 1080 MP4, under 250 MB |

Elgato requires three gallery items and allows up to ten. Seven is the point at
which the two halves of the plugin — meetings and PowerPoint Live — are both
shown in both roles, without repeating a layout, and a reader can find their own
deck in the set.

The deck item draws the grids rather than listing seven product names, because
the shapes are recognizable at a glance and the list is not. It is generated
from the same `tools/decks.ts` table the layouts are built from, so it cannot
advertise a deck the plugin does not ship a layout for.

The video is generated too, by `node tools/build-demo-frames.ts` followed by
the ffmpeg line it prints. Every key in it is drawn by the same functions the
plugin uses, so it cannot show artwork the product does not ship. It contains
no Teams interface on purpose: that artwork is Microsoft's, and a mock-up of it
would go stale on their release schedule rather than ours.

Product file: `dist/com.bad-duck.teamscontrol.streamDeckPlugin`, built by
`npm run pack` and attached to every GitHub release by the release workflow.

---

## Name

```
Teams Meeting Controls
```

22 characters. No maker name, no price wording, no product category, no special
characters — see [product guidelines](https://docs.elgato.com/guidelines/products).

## Description

The first 250 characters are what search engines show, so the opening sentences
carry the requirements and the differentiator rather than a preamble.

```
Control Microsoft Teams from your Stream Deck: mute, camera, webcam switching, background blur, raise hand, reactions, screen share, chat, people and leave. Every key shows the real state of the meeting, so a muted mic looks muted before you press it.

Change Camera switches Teams to the webcam you pick, capture cards and virtual cameras included, and Swap Camera flips between two. Neither turns your video on or off.

Full PowerPoint Live control too. Watching a deck? Move through slides at your own pace, jump back in sync, open grid view, or pop the deck into its own window, without touching anyone else's view. Presenting? Slide navigation, laser pointer, pen, highlighter and eraser, presenter view, private view and stop sharing, with a live slide counter. Keys follow your role.

On a Stream Deck + or + XL the dials set ink color and thickness, move through the deck and run the meeting timer, and the touch strip shows the current and next slide.

Three bundled profiles can follow the meeting: meeting controls when you join, attendee or presenter tools when a deck goes up, and back again when it ends.

Teams never needs focus: keep working while you mute, react or raise your hand. Nothing is typed into the app you are using, and no hotkeys are taken. Keys dim when no meeting is running.

Requires Windows 10 or later (macOS in preview), Stream Deck 7.1 or later, and the Microsoft Teams desktop app. Not affiliated with or endorsed by Microsoft.
```

1,466 characters.

That is within the 1,500 limit and above the 250 minimum, and the opening two
sentences run to 251 characters, so the search-engine snippet reads as complete
sentences rather than breaking mid-clause. Maker Console accepted the 1,497 that
was here before, which is the count this file and the test both use: line
breaks as one character each.

1.11.4 brought it in line with the listing, which had been edited in place to
say macOS is in preview. That claim is the rolling `macos-test` prerelease, not
the Marketplace package, which still declares Windows only. The 36 characters
came from dropping "Every Stream Deck gets its own set." from the profiles
paragraph.

1.11.0 rewrote it for the webcam actions. They go in the opening, because search
weighs those characters most, and "meetings" and "the five" came out to keep it
at 251. The copy also stopped saying Teams "is never pulled to the front": when
a menu has to be closed through UI Automation, which happens most while a deck
is on screen, Teams comes forward for up to about 200 ms before the focus guard
puts your window back
([#20](https://github.com/danswett/streamdeck-teams-control/issues/20)). Room
came from the role and profile sentences, which kept their point and lost their
second clause.

Character counts are asserted by `tests/marketplace.test.ts`, which also checks
that the copy does not name a control the plugin no longer ships — an earlier
version of this description advertised a zoom key months after it was removed,
and claimed 20 translation languages when 19 ship plus an off switch.

## Tags

`teams`, `microsoft teams`, `meetings`, `mute`, `camera`, `video call`,
`conferencing`, `work from home`, `productivity`, `windows`, `powerpoint`,
`presentation`, `slides`

## Identity

These must agree, because the `Author` field is shown in both Stream Deck and
Marketplace, and Elgato's guidelines ask for the organization name.

| Where | Value |
|---|---|
| Maker organization | Bad Duck Software |
| Marketplace handle | `@badduck` |
| Marketplace listing | https://marketplace.elgato.com/product/teams-meeting-controls-cd033891-69c4-4ee7-95e5-f07773b6fb95 |
| Product ID | `cd033891-69c4-4ee7-95e5-f07773b6fb95` |
| Manifest `Author` | `Bad Duck Software` |
| Manifest `URL` | https://bad-duck.com |
| Manifest `SupportURL` | https://github.com/danswett/streamdeck-teams-control/issues |
| Plugin UUID | `com.bad-duck.teamscontrol` |
| Support email (Maker Console) | support@bad-duck.com |

The UUID is reverse-DNS on the organization's own domain. **It cannot be changed
once the plugin is published** — Elgato's guidelines list changing a UUID after
publishing as something not to do — so it was settled before the first
submission rather than after.

`URL` is the organization's site, not the Marketplace listing and not the
repository. The [manifest schema](https://schemas.elgato.com/streamdeck/plugins/manifest.json)
defines it as "Link to the plugin's website" and gives `https://elgato.com` and
`https://corsair.com` as the examples; Elgato's own plugins follow that. Linking
back to Marketplace would be circular, because the field is surfaced inside
Stream Deck to someone who has already installed the plugin. Bug reports belong
on `SupportURL` instead, and a domain we control can be repointed without
shipping a new version.

## Additional links

| Label | URL |
|---|---|
| Website | https://bad-duck.com |
| Source code | https://github.com/danswett/streamdeck-teams-control |
| Support | https://github.com/danswett/streamdeck-teams-control/issues |
| Privacy | https://github.com/danswett/streamdeck-teams-control#privacy |

## Pricing

Free.

## Release notes

The product is **published**, so a submission is a new version of an existing
listing rather than a first publication. Use the version notes below; they
describe what changed, which is what an existing user opens the listing to find
out.

**The published listing is on 1.11.6**, published 2026-11-06 and carrying 1.11.5;
1.11.4 before it included 1.11.2 and 1.11.3. So the 1.14.0 copy below is the
whole delta. 1.12.0, 1.12.1 and 1.13.0 were released on GitHub and never
submitted; 1.14.0 carries them.

**Maker Console paused submissions for the holidays** (seen 2026-12-19: a
"Holiday closure" banner, and Create version disabled), reopening in the new
year. 1.14.0 is ready to go in then: upload the package attached to the
[v1.14.0 release](https://github.com/danswett/streamdeck-teams-control/releases/tag/v1.14.0),
paste the 1.14.0 notes, and replace the description on the General tab with the
one below - the published copy still says "No keystrokes are sent", which stops
being true with 1.14.0.

Before 1.11.1, the listing served 1.11.0.17, the macOS test build, submitted by
mistake in place of 1.11.0. It declared macOS only and could not be installed on
Windows. 1.11.1 replaced it, so the last version Windows users had before that
was 1.9.11, built from `release-1.9.x`. Before it, the six submissions after
1.5 — 1.8.2, 1.8.3, 1.9.4, 1.9.6, 1.9.7 and 1.9.8 — were all rejected; 1.8.2
came back on the action-list icons, which is what 1.9.9 fixed. 1.10.0 to 1.10.2
were released on GitHub and never submitted.

Maker Console stores the notes and the description as Markdown, and Marketplace
renders them: the listing draws its description through a `markdown-editor`
component, one `<p>` per paragraph, and the 1.5 and 1.8.2 notes on the listing
carry `**` headings. So paragraphs need a blank line between them, and notes
follow the shape those two were pasted in: a one-line summary, then **BOLD
CAPS** headings, each with a blank line after it. The description stays
unformatted; Elgato requires that of its first 250 characters, which search
engines show.

The first-release notes are kept further down for reference only — they describe
the plugin from scratch, which is the right shape for a first publication and
the wrong shape now.

### Version 1.14.0 — the next submission

Carries 1.12.0, 1.12.1 and 1.13.0, all released on GitHub and never submitted:
the Record Meeting and Annotate Screen keys (#65, #67, #74) and their
follow-ups (#77), the Annotate tool keys (#81), faster detection of a meeting
joined from the pre-join screen (#66, #73), profile following that survives a
rearranged or trimmed meeting profile (#71, #72, #75), and fewer Teams flashes
(#20, #80). New in 1.14.0 itself (#83, rebuilt from #37 with its author
credited): a High Fidelity Music Mode key, and a meeting-chat draft that keeps
its cursor and selection through any key press, both checked live with Direct
mode on and off. The description is as 1.13.0 left it: 1,466 characters, with
"Nothing is typed into the app you are using" in place of "No keystrokes are
sent". The Marketplace package remains Windows-only.

```
New Music Mode, Record, Annotate and drawing tool keys, a chat cursor that stays put, faster meeting detection, and profile following that copes with your own layouts.

**NEW KEYS**

Record Meeting starts or stops recording and turns red while the meeting is recorded or transcribed. Teams still asks you to confirm.

Annotate Screen starts or stops annotation while you share a screen or window, opening Teams' folded sharing bar for you.

Annotate: Laser Pointer, Pen, Highlighter and Eraser pick a drawing tool while annotation is on, and light while their tool is in use.

High Fidelity Music Mode turns Teams' music mode on or off. Tick "Display in the microphone dropdown menu" under it in Teams' device settings first.

**TYPING IN TEAMS**

A half-written chat message keeps its cursor and selection when you press a key.

**MEETING DETECTION**

Joining after a wait on the pre-join screen is picked up within about a second.

**PROFILE FOLLOWING**

A bundled profile you have rearranged or trimmed keeps following across meetings, and resumes by itself after a pause.

**FEWER FLASHES**

Closing a Teams menu while Teams is in the background usually no longer brings Teams to the front.

macOS remains a preview download on GitHub. This Marketplace package is for Windows.
```

### Version 1.13.0 — released on GitHub, never submitted; 1.14.0 carries it

The Annotate tool keys - Laser Pointer, Pen, Highlighter and Eraser (#67, #81,
checked live) - and fewer Teams flashes when the plugin closes a Teams menu
while Teams is in the background (#20, #80), which changed one sentence of the
description. It carried 1.12.0 and 1.12.1.

### Version 1.12.1 — released on GitHub, never submitted; 1.14.0 carries it

The Annotate follow-ups (#77, checked live): one search of Teams' other windows
per check while sharing instead of three, the Annotate key following Teams
about a second behind, and Teams' sharing bar folding away again after the key
presses it. It carried 1.12.0 - the Record Meeting and Annotate Screen keys,
faster pre-join detection and profile following for customized layouts - which
was also never submitted.

### Version 1.11.6 — submitted 2026-11-05

Includes 1.11.5's language support, verifies German against the labels reported
in #60, and carries #63's fix for following customized profiles across meetings.
The Marketplace package remains Windows-only; native macOS confirmation of
#52 is still pending.

```
German Teams status is now correct, and customized meeting profiles keep following across meetings.

**TEAMS LANGUAGE**

Mute, camera and share state follow Teams' display language automatically, with a Teams language override in any meeting key's settings. English and German are verified against real Teams labels. When a state cannot be read, the key shows a neutral gray icon instead of a wrong guess.

**PROFILE FOLLOWING**

Following now recognizes customized bundled layouts instead of pausing after the first meeting. The deck stays on the meeting layout while Teams is in the background and returns to your previous profile when the meeting ends.

If following was paused by an earlier build, turn "Follow the meeting between profiles" off and on once after updating.

macOS remains a preview download on GitHub. This Marketplace package is for Windows.
```

### Version 1.11.5 — released on GitHub for #60

Language packs (#61). Mute, camera and share state now come from one pack per
Teams display language, detected automatically from the toolbar labels and
overridable with a **Teams language** setting; a state that cannot be read is
drawn as a neutral gray icon instead of a guess. English is verified; German
ships unverified until a capture from a German Teams is checked in.

**Correction for whichever submission comes next.** The 1.11.4 notes' line
"Mute, camera and share state are recognized in German Teams" was not true:
#60 reported the German keys always showing muted and camera on. Replace it
with:

```
Mute, camera and share follow the language Teams is shown in, detected automatically or chosen in any meeting key's settings. German support is new and still being checked; English is fully supported.
```

### Version 1.11.4 — published

Carries the two GitHub releases that never went to Marketplace with it: 1.11.2
(Direct mode, per-webcam video settings, German state patterns, user selector
overrides) and 1.11.3 (Direct ink dials). New in 1.11.4 itself are Direct paths
for blur, grid view, the meeting timer and the Stop Presenting confirmation
(#51), and three profile-following fixes (#53, #54, #55).

```
Optional Direct mode keeps Teams in the background, webcams get their own video settings, and following the meeting works with your own profiles.

**DIRECT MODE**

A new Direct Mode key, off until you turn it on, lets the plugin work inside Teams rather than through its window. Reactions, menus, background blur, webcam switching, grid view, the meeting timer, the Stop Presenting confirmation and the ink dials then work with nothing popping up and without Teams taking focus, even while it is minimized. The guide linked from the key's settings explains the setup and its security tradeoff first.

**WEBCAM VIDEO SETTINGS**

Change Camera and Swap Camera can also turn mirroring, soft focus and brightness adjustment on or off for each webcam they switch to.

**PROFILES**

Following the meeting no longer asks again and again to install a profile you said no to, and offers the bundled profiles only once you turn following on. App-specific profiles no longer pull the deck away mid-meeting while Teams is in the background, and they resume as soon as the meeting ends.

**ALSO**

Mute, camera and share state are recognized in German Teams. A selectors file in your user folder can work around a Teams update without reinstalling the plugin.

A macOS preview is available from the project's GitHub releases.
```

1,312 characters.

What each claim rests on:

- **Direct Mode, off until turned on** — `directModeEnabled` defaults to false
  and the plugin never opens a debugging port itself
  ([docs/direct-mode.md](../docs/direct-mode.md)).
- **The listed operations without Teams taking focus, even minimized** — #51's
  live run on 2026-11-01 covered the timer and the Stop Presenting confirmation
  with Teams on screen and minimized: one write each, no Teams activation, no
  injected input. It found and fixed the minimized compact-view page being
  picked instead of the meeting. Blur and grid were run live in #51 earlier.
  The other Direct paths shipped in 1.11.2 (#42, #43) and 1.11.3 (#49, #50).
- **Webcam video settings** — #43; each camera in Change Camera and Swap Camera
  has Mirror, Soft focus and Adjust brightness, each defaulting to "Leave
  unchanged".
- **Profiles** — #53 (no repeated install prompts; profiles are not
  auto-installed), #54 (the deck is always handed back, so app-specific
  switching resumes) and #55 (an already-visible meeting layout is held, so an
  app-specific profile cannot take the deck while Teams is in the background).
  Reported by the tester on
  [#52](https://github.com/danswett/streamdeck-teams-control/issues/52).
- **German** — #33. **Selectors file** — #41,
  `%APPDATA%\com.bad-duck.teamscontrol\selectors.json`.
- **macOS preview** — the rolling
  [`macos-test`](https://github.com/danswett/streamdeck-teams-control/releases/tag/macos-test)
  prerelease. The Marketplace package itself still declares Windows only.

Paste the description from this file into the **Details** tab too. The
listing's copy was edited in place to mention the preview; this file now
carries that wording.

### Version 1.11.3 — released on GitHub, never submitted; 1.11.4 carries it

Direct mode for the PPT Live ink color and thickness dials (#49, #50) and the
persistent Direct setup documentation (#47).

### Version 1.11.2 — released on GitHub, never submitted; 1.11.4 carries it

Opt-in Direct mode (#42), per-webcam video settings and Direct camera control
(#43), selector overrides outside the plugin package (#41), German state
patterns (#33) and dependency updates.

### Version 1.11.1 — submitted, on the listing

Puts the Windows plugin back on the listing, carrying 1.11.0 with it, plus two
fixes: [#27](https://github.com/danswett/streamdeck-teams-control/pull/27), the
Background Blur key staying lit after blur was turned off, and
[#29](https://github.com/danswett/streamdeck-teams-control/pull/29), Teams
coming forward when a menu had to be closed through UI Automation.

The copy is the delta from 1.9.11, the last version Windows users could
install, so it repeats 1.11.0's webcam section: anyone on Windows is reading it
for the first time.

```
Installs on Windows again, and brings webcam switching with it.

**BACK ON WINDOWS**

The previous version, 1.11.0.17, was a macOS test build published by mistake. It could not be installed on Windows, and macOS is not supported yet. This version restores the Windows plugin, with everything 1.11.0 was meant to bring.

**SWITCH WEBCAMS!**

Two new keys in the Teams Meeting Controls category, for anyone with more than one camera.

Change Camera switches Teams to the webcam you pick in the key's settings. Give each camera its own key and move between them with a press.

Swap Camera flips between two webcams you pick, so one key takes you from a face camera to an overhead one and back.

The settings list every camera Windows reports, capture cards and virtual cameras included, and switching never turns your video on or off. Swap Camera checks which webcam Teams is using on every press, so changing camera in Teams itself never puts it out of step.

**STAYS OUT OF YOUR WAY**

Keys that open a Teams menu, such as reactions, raise hand and background blur, no longer pull Teams in front of the window you are working in. While a PowerPoint Live deck is on screen Teams can still appear for a moment, and your window comes straight back.

**FIXED**

The Background Blur key shows blur as off once you turn it off, instead of staying highlighted.
```

1,352 characters.

What each claim rests on, beyond 1.11.0's list below:

- **A macOS test build** — the package Marketplace serves for 1.11.0.17
  contains `bin/sidecar/TeamsBridge.app` and no `TeamsBridge.exe`, which is the
  rolling `macos-test` prerelease.
- **No longer pull Teams in front** — #29's live run, in a meeting with
  click-away forced off so every menu reached the fallbacks: 1.11.0 brought
  Teams forward on 5 of 5 menu presses, 65–77 ms each, and 1.11.1 on none.
  With click-away on, neither does.
- **Can still appear while a deck is on screen** — click-away and #29's
  posted click on the menu button are both skipped while presenting, because a
  stray click there can drive the presentation, so the UI Automation fallback
  still runs. [#20](https://github.com/danswett/streamdeck-teams-control/issues/20)
  stays open for it.
- **Blur shows as off** — #27's live run: 1.11.0 recorded blur as on after
  turning it off, and 1.11.1 records it as off.

The description is unchanged from 1.11.0. Paste it into the **Details** tab if
that was not done when 1.11.0.17 went in.

### Version 1.11.0 — released; 1.11.1 supersedes it

Submitted as the wrong package — the macOS test build 1.11.0.17 — so it never
reached Windows through the listing. 1.11.1 carries everything below.

Webcam switching, from
[#17](https://github.com/danswett/streamdeck-teams-control/pull/17), and the fix
for [#18](https://github.com/danswett/streamdeck-teams-control/issues/18): when a
flyout could only be closed through UI Automation, Teams was left in front of
whatever you were working in, and nothing put your window back. The
[2026-10-20 review](../docs/review-2026-10-20.md) covers both, with the live
measurements.

The copy is the delta from 1.9.11, the published version.

```
Webcam switching, and Teams stays out of your way.

**SWITCH WEBCAMS!**

Two new keys in the Teams Meeting Controls category, for anyone with more than one camera.

Change Camera switches Teams to the webcam you pick in the key's settings. Give each camera its own key and move between them with a press.

Swap Camera flips between two webcams you pick, so one key takes you from a face camera to an overhead one and back.

The settings list every camera Windows reports, capture cards and virtual cameras included, and switching never turns your video on or off. Swap Camera checks which webcam Teams is using on every press, so changing camera in Teams itself never puts it out of step.

**STAYS OUT OF YOUR WAY**

Keys that open a Teams menu, such as reactions, raise hand and background blur, could leave Teams in front of the window you were working in, especially while a PowerPoint Live deck was on screen. Your window now comes straight back.
```

950 characters.

What each claim rests on:

- **Capture cards and virtual cameras** — the list is Windows' video capture
  devices, and the live run listed a Cam Link 4K and NVIDIA Broadcast beside an
  ordinary webcam.
- **Never turns your video on or off** — `sidecar/test-cameras.ps1` checks the
  video state after every switch.
- **Especially with a deck on screen** — click-away is refused whenever a
  PowerPoint Live surface was seen in the last minute, so any menu that did not
  close on its own fell through to the UI Automation calls that bring Teams
  forward.
- **Comes straight back** rather than "never comes forward", because it still
  does for up to about 200 ms
  ([#20](https://github.com/danswett/streamdeck-teams-control/issues/20)).

The keys show whether the webcam can be switched, not which one is live, so the
copy says nothing about what they display.

The description above was rewritten for the webcam actions. A new version does
not refresh it, so paste it into the **Details** tab as well.

### Version 1.10.2 — released, never submitted; 1.11.0 supersedes it

macOS is withdrawn from the manifest. The Swift sidecar stays in the tree and
still builds in CI; the plugin simply stops claiming a platform it cannot serve
yet.

Two reasons, both measured against the Mach-O CI actually produced for 1.10.1
rather than assumed:

1. It is **arm64 only** — a thin Mach-O, `cputype 0x0100000C`. The manifest
   declared macOS 13, which runs on Intel Macs back to 2017, so those users
   would have installed the plugin and got nothing at all. Nobody caught this:
   it was developed and tested on Apple Silicon.
2. It is **ad-hoc signed** — identifier `TeamsBridge`, flags `0x20002` with the
   ad-hoc bit set, one CodeDirectory blob where a Developer ID signature carries
   a second CMS blob with the certificate chain. Ad-hoc executes on Apple
   Silicon when the file is not quarantined, which is exactly why a sideload
   worked and a Marketplace download might not.

The two blockers recorded under 1.10.0 about the description and the gallery
being Windows-only are resolved by this rather than fixed: there is no macOS
claim for them to contradict. They come back when macOS does.

The release workflow goes back to packing on Windows alone. Packing on macOS
existed to get the Mach-O into the bundle, and with nothing to ship there it was
only making a Swift breakage able to block a Windows release. `build` still
compiles the Swift on a macOS runner, deliberately as an independent job, so the
code cannot quietly stop building.

Nothing user-visible changes, so the copy is the 1,456-character block from
1.9.11 unaltered. What was in flight, and is now published, is 1.9.11 from
`release-1.9.x`; this branch is where the next one comes from.

### Version 1.10.1 — released, superseded by 1.10.2

Profile switching was going to be dead on arrival on Marketplace, and nowhere
else.

`src/profiles.ts` read `manifest.json` at runtime to find which bundled profile
path shipped. Elgato's [distribution
docs](https://docs.elgato.com/streamdeck/sdk/introduction/distribution/) make
the manifest a DRM-protected asset and say outright not to read it at run time,
and this plugin meets every DRM precondition: `SDKVersion` 3,
`Software.MinimumVersion` 7.1, CLI 1.9.0, `@elgato/streamdeck` 2.1.2. DRM is
applied when Maker Console processes an upload — so the GitHub build works, a
sideload works, and only the copy users actually download would have failed.

The failure is silent by construction. The read throws, the list comes back
empty, `profilePath()` returns null for every deck, and the plugin logs a line
nobody sees. No error reaches the user; the profiles simply never switch.

It has never shipped broken: 1.5, the published version, has no profiles at all.
It would have shipped broken in the next submission, where eighteen of them are
a headline.

`tools/build-profile.ts` now also writes `src/profiles.generated.json`, which
the bundle carries — Elgato's own suggested alternative. Same source, same
guarantee about paths matching files, no file access. `tests/profiles.test.ts`
fails if the embedded list and the manifest disagree, which is the only way they
can now drift.

**Still unverified, and worth doing before any submission:** that a DRM-processed
build behaves as expected. Maker Console will hand you one without publishing —
upload with "Publish after review" unselected, then download it from the
Versions tab. That is also how to answer the macOS signing question.

No user-facing copy: this changes nothing a reader of the listing would
recognize, and it ships alongside 1.10.0's notes.

### Version 1.10.0 — released, never submitted

macOS, from [#4](https://github.com/danswett/streamdeck-teams-control/issues/4)
and [#5](https://github.com/danswett/streamdeck-teams-control/pull/5). The
sidecar boundary turned out to be the whole port: `plugin.js` is unchanged, and
`sidecar-macos/` is a Swift binary speaking the same JSON-lines protocol over
`AXUIElement` that the .NET one speaks over UI Automation.

It is a first cut and says so — the meeting toolbar, reactions and live
mute/camera state work; slide thumbnails and ink color do not; `AXPress` raises
the Teams window for about 300 ms where Windows posts a message to a child
window and nothing moves.

**Do not submit this version without doing three things first.**

1. The description below still says "Requires Windows 10 or later" and names no
   other platform. It is written for the 1.9.9 submission and is wrong for this
   one.
2. The thumbnail and gallery are Windows-only in wording and imagery.
3. The macOS helper is neither signed nor notarized. A binary extracted from a
   Marketplace download carries the quarantine attribute, and an unsigned helper
   may simply refuse to launch — which would be a macOS-shaped repeat of the
   1.8.2 rejection. Verify an install from a downloaded `.streamDeckPlugin`, not
   a sideload, before this goes anywhere near review.

The copy below is written and counted so it is ready when those are done. It is
still a delta from 1.5, for the reason at the top of this section.

```
Everything since 1.5, and there is a lot of it.

PowerPoint Live, in twenty-five new actions. Watching a deck: move through slides at your own pace, jump back in sync, grid view, high contrast, or pop the deck into its own window, none of it touching anyone else's view. Presenting: slide navigation, laser pointer, pen, highlighter, eraser and cursor, ink color and thickness, presenter view, private viewing, present latest, copy link, layouts, and stop presenting. A live slide counter shows where you are, and keys follow your role.

Eighteen bundled profiles, three each for Mini, Stream Deck, +, Neo, XL and + XL, built for their own grids. They can follow the meeting: meeting controls when you join, attendee or presenter tools when a deck goes up, and back again when it ends. Mute is on every layout. Switching stays off until you turn it on, in any key's settings.

On a + or + XL the dials set ink color and thickness, move through the deck and run the new meeting timer, and the touch strip shows the current and next slide.

macOS support, as a first cut: the meeting toolbar, reactions and live mute and camera state. Slide thumbnails and ink color are Windows-only for now, and pressing a key briefly raises the Teams window.

Joining a meeting now reaches the keys in about four seconds rather than ten. Keys no longer go grey during a meeting that is still running, and a reaction can no longer advance your slides.
```

1,433 characters.

### Version 1.9.9 — the notes written for the 1.9.x submission

Submitted to fix what review asked for on 1.8.2: the icons in the Stream Deck
app's action list have to be white, and five of ours were not. The notes
themselves cover far more than that, for the reason given under the copy.

The PowerPoint Live drawing tools — laser pointer, pen, highlighter, eraser,
cursor — drew Teams' own artwork there, in Teams' own colors. That was a
deliberate choice and the wrong one: a red pen and a yellow highlighter read
well on a key, where the guidelines allow color, and read as a rule being
broken in a list that is meant to be monochrome. They now use plain white
Fluent glyphs in the list. The keys are untouched, so nothing on the deck
looks any different.

Two smaller things came out of the same pass. The ink color and ink thickness
dials had borrowed the pen and the highlighter for their list icons, which put
four entries in the list as two pairs of identical marks; they now have a
palette and a stack of lines. And the laser pointer's white stand-in was a
small filled dot, chosen back when Fluent had no laser glyph — it has one, at
the same 20px tier PowerPoint Live's own toolbar is drawn at, so it uses that.

The rule is now checked rather than remembered: `tests/marketplace.test.ts`
rasterizes every category and action icon and fails on any color other than
white, on a solid background, or on a blank icon. It reads pixels, not markup,
because the icons that broke the rule were PNGs with no markup to read.

```
Everything since 1.5, and most of it is PowerPoint Live.

Twenty-five new actions. Watching a deck: move through slides at your own pace, jump back in sync, open grid view, switch to high contrast, or pop the deck into its own window, none of it touching anyone else's view. Presenting: slide navigation, laser pointer, pen, highlighter, eraser and cursor, ink color and thickness, presenter view, private viewing, present latest, copy link, content and cameo layouts, and stop presenting. A live slide counter shows where you are, and keys follow your role, so taking control re-lights the deck.

Eighteen bundled profiles, three each for Mini, Stream Deck, +, Neo, XL and + XL, laid out for their own grids. They can follow the meeting: meeting controls when you join, attendee or presenter tools when a deck goes up, and back again when it ends. Mute is on every layout, so changing profile never costs you it. Switching stays off until you turn it on, in any key's settings.

On a + or + XL the dials set ink color and thickness, move through the deck and run the new meeting timer, and the touch strip shows the current and next slide.

Joining a meeting now reaches the keys in about four seconds rather than ten, and two decks change together. Keys no longer go grey during a meeting that is still running, and pressing a reaction while presenting can no longer advance the slides.

Action list icons are now plain white, as Elgato's guidelines ask.
```

1,456 characters.

The copy spans four minor versions rather than one, because the listing is
still on 1.5: every submission since was rejected, and the versions between
were built and tagged behind them. A reader coming from the published version
has never seen PowerPoint Live, the profiles, the dials or the touch strip, so
notes describing only the icon change would be accurate and useless.

The per-version notes below are kept as the record of what each one did, and
the numbers in this block come from them: 25 actions is 38 today against 13 in
1.5, the profile count is the 18 files in `profiles/`, and the joining time is
the 1.9.8 measurement.

### Version 1.9.8 — submitted, rejected

One thing, and it is the thing people notice: the deck used to take about ten
seconds to catch up when you joined a meeting.

Two separate waits, both of them fixed sleeps standing in for a signal nobody
had gone looking for. A meeting window opening raises an event, but Teams builds
that window's accessibility tree only once something asks for it, so the single
look that event triggered arrived before there was anything to find — and the
next look was fifteen seconds away. And each deck's profile change was followed
by a sleep long enough to cover the worst case, so a second deck sat three and a
half seconds behind the first, or nine seconds on the first meeting after the
plugin restarted.

Both now wait for the thing itself rather than for a timer. Joining is measured
at about 4.3 seconds end to end, most of which is Teams building its own tree,
and both decks change together. Leaving a meeting hands the decks back almost
at once, where it used to take three and a half seconds a deck.

Nothing about this is configurable and nothing about it changed what the keys
do, which is why the copy below says none of it.

```
Your deck keeps up with the meeting now.

Joining a meeting used to take about ten seconds to reach the keys, and if you use two Stream Decks the second one lagged several seconds behind the first. Both now change as the meeting starts, and hand themselves back the moment you leave.

Profile switching is still off until you turn it on, in any key's settings.
```

360 characters.

### Version 1.9.7 — submitted, rejected
No new actions and no profile changed, so by the 1.9.5 test this looks like a
release with nothing to advertise. It is the opposite. Two of the things the
listing already promises were not actually true, and now are.

Pressing a reaction while presenting through PowerPoint Live could advance the
deck — for everyone watching, if you were the one presenting. Closing the
reactions flyout posts a click at a spot picked to be inert, and the slide
surface was excluded by asking the accessibility tree where it was. Opening a
flyout removes the slide-show subtree from that tree, so at the one moment the
exclusion was needed it found nothing and the click landed on the slide.
Measured: the deck moved from slide 5 to 6. The plugin no longer posts that
click at all while a deck is up; the flyout is closed by asking the menu to
collapse itself, which has no side effect.

Separately, the keys could go grey during a meeting that was still running, and
stay that way. Teams builds its accessibility tree only while something is using
it and takes it down again afterwards; the plugin woke it once per window and
never again, so when it went back to sleep the meeting was lost for good.

The rest is speed. A reaction press now returns in about a quarter of the time,
the state behind every key is read roughly ten times faster, and sitting outside
a meeting costs about a twentieth of what it did.

```
Reactions no longer move your slides.

If you pressed a reaction while presenting through PowerPoint Live, the plugin could advance your deck — for everyone watching. It does not any more.

Two other fixes worth knowing about. The keys could go grey in the middle of a meeting that was still running, and stay grey until you restarted; that is fixed. And a reaction that worked once and then did nothing for the rest of the meeting now works every time.

Everything is quicker as well: reactions land about four times faster, the keys follow what you do in Teams about ten times faster, and the plugin is far lighter when you are not in a meeting at all.
```

654 characters.

### Version 1.9.6 — submitted, rejected

The first release since 1.9.4 with anything a user can see, so it carries 1.9.5
with it. 1.9.5 was tagged and built but deliberately not submitted: nothing in it
was user-visible.

What changed is small and worth saying plainly. Profile switching existed in
1.9.4 and almost nobody could find it, because the setting only appeared in the
PowerPoint Live keys' settings — so anyone who had placed a mute key and nothing
else had no way to discover the feature existed. It is the same setting, still
off until you turn it on, now visible from nearly every key in the plugin.

Deliberately not changed: it stays **off by default**. Moving someone's deck
between profiles without being asked is delightful once and infuriating
afterwards, and an update should not start doing it to people who never opted in.

```
Profile switching is easier to find.

The plugin can move your deck between its three layouts as a meeting goes — Teams Meeting when you join, PowerPoint Live when a deck goes up, and back to your own profile when you leave. That setting used to appear only in the PowerPoint Live keys' settings, so if you had placed a mute key and nothing else, you would never have known it was there. It now appears on nearly every key in the plugin.

It is still off until you switch it on, and it still hands your deck back when you turn it off or leave a meeting.

Also includes the 1.9.5 build, which had no user-visible changes.
```

620 characters.

### Version 1.9.5 — tagged and built, deliberately not submitted

Nothing in it is user-visible. The action list is identical to 1.9.4 (38 before,
38 after, same UUIDs), no profile changed, and the one new capability —
[Direct mode](../docs/direct-mode.md) — is off by default and cannot be turned on
from the plugin at all: it requires the user to open a local debugging port on
Teams themselves, which the plugin never does.

So there is nothing here for a listing to advertise, and two reasons not to:
submitting asks a reviewer to re-review a build with no change they can see, and
the only way to describe the feature honestly involves the words "local
debugging port", which do not belong in consumer listing copy for something
almost no one should switch on.

Fold it into the next submission that does carry user-visible change. The
internal audience for Direct mode is served by the repo doc instead.

### Version 1.9.4 — submitted, rejected

Submitted after 1.8.3 was live, so these describe only what changed on top of it.
Everything about PowerPoint Live and the meeting keys is in the notes below,
which is what people will already have.

1.9.0 through 1.9.3 were tagged and built on GitHub but never submitted here, so
their changes are folded into these notes rather than split across five entries.

The last paragraph is not decoration. The two 15-key PowerPoint Live layouts
changed, and Stream Deck cannot update a profile in place — anyone who already
has them keeps the old copy alongside the new one, and will want to know which
is which.

```
Every Stream Deck now has its own layouts.

Mini, Stream Deck, +, Neo, XL and + XL each get three profiles built for their own grid: meeting controls when you join, attendee or presenter tools when a deck goes up, and back again when it ends. Mute is on every one of them, so being moved onto a presentation layout never costs you it.

Slide navigation is laid out the same way everywhere: previous, the slide counter, then next, side by side on the bottom row, where your hand finds them without looking. On the wider decks the meeting keys stay put across all three layouts, so mute never moves out from under the finger reaching for it.

The dials on a + and a + XL set ink thickness and color for whichever drawing tool you have picked, move through the deck, and run the meeting timer. The touch strip shows the slide you are presenting and the one coming next, and the slide counter key can show the current slide above its count.

Slide pictures are off until you switch them on, per control. They are copied from the Teams window straight to your Stream Deck and go nowhere else: nothing is uploaded, saved to disk, or written to any log.

If you already use the 15-key PowerPoint Live profiles, the redesigned ones arrive named "r2" and are used automatically. The originals stay in your profile list until you delete them.
```

1,332 characters.

### Version 1.9.3 — tagged and built, never submitted

Folded into the 1.9.4 notes above.

### Version 1.9.2 — tagged and built, never submitted

Folded into the 1.9.3 notes above.

### Version 1.9.1 — tagged and built, never submitted

Folded into the 1.9.3 notes above.

### Version 1.8.3 — submitted, rejected

Described only what changed on top of 1.8.2.

```
Matches the icon shown on this page.

The plugin icon inside Stream Deck was still the one from before PowerPoint Live, so this page and the installed plugin showed different marks. Both are now drawn from the same source and cannot drift apart again.

The plugin's own description, which Stream Deck shows and search engines index, now mentions PowerPoint Live instead of describing a meetings-only plugin.

No keys changed, and nothing about how the plugin works changed.
```

473 characters.

### Version 1.8.2 — submitted, rejected on the action-list icons

This is the GitHub release rewritten for
someone who has the plugin installed but has never read a commit.

```
PowerPoint Live control, and profiles that follow the meeting.

POWERPOINT LIVE
Twenty new keys for a shared deck, and they follow whichever role you are in.

Watching someone present: move through the slides at your own pace without touching anyone else's view, jump back to the presenter whenever you want, open grid view, switch to high contrast, pop the deck into its own window, or take control of it.

Presenting: previous and next, laser pointer, pen, highlighter, eraser and cursor, presenter view, private viewing, present the latest saved version, copy a link to the deck, change layout, and stop sharing. A live slide counter sits on its own key, and the ink keys show the color you picked in Teams.

Take control mid-meeting and the deck re-lights itself for presenting.

PROFILES THAT FOLLOW THE MEETING
Three bundled profiles move the deck for you: meeting controls when you join, attendee or presenter tools the moment a deck goes up, back to meeting controls when it ends, and back to your own profile when you leave. Nothing to press.

Turn it on with "Follow the meeting between profiles" on any PowerPoint Live key. 15-key Stream Decks.

The thirteen meeting keys are unchanged.

REQUIREMENTS
Windows 10 or later, Stream Deck 7.1 or later, and the Microsoft Teams desktop app. Windows only.
```

1,310 characters, within the 1,500 limit. It covers only what is new to
someone upgrading: the thirteen meeting keys have not changed since the
published version, so there are no fixes to report to a Marketplace user.

### First-release notes — reference only

Used for the original publication. Kept because a listing that is ever recreated
from scratch needs this shape rather than a changelog.

```
First release.

Control Microsoft Teams meetings and PowerPoint Live from your Stream Deck, with every key showing the live state of the call.

MEETINGS
Mute, camera, raise hand, five reactions (like, love, applause, laugh, wow), background blur, screen share, chat, people, and leave.

POWERPOINT LIVE
Watching a deck: move through slides at your own pace, jump back in sync with the presenter, grid view, high contrast, pop out, and take control.

Presenting: laser pointer, pen, highlighter, eraser, cursor, presenter view, private view, present the latest version, copy link, layout, and stop sharing, with a live slide counter on the key.

Keys follow your role, so an attendee never sees presenter tools.

LIVE STATE
Keys mirror Teams rather than guessing. A muted microphone shows the muted icon before you press anything, and a change you make in Teams itself reaches the keys in about a third of a second. Every key dims when no meeting is running, so there is nothing to press by mistake.

PROFILES
Three bundled profiles can move the deck on their own as a meeting goes, and back to your own profile when you leave. 15-key decks.

STAYS OUT OF YOUR WAY
Teams never needs to be in focus and is never pulled to the front. Nothing is typed into the app you are using, and no global hotkeys are reserved.

REQUIREMENTS
Windows 10 or later, Stream Deck 7.1 or later, and the Microsoft Teams desktop app. Windows only.

Not affiliated with or endorsed by Microsoft.
```

1,449 characters, within the 1,500 limit. It describes the plugin as it stands
rather than what changed, because a first-time reader has no previous build to
compare against.

For the changelog behind these notes, see the matching GitHub release:
https://github.com/danswett/streamdeck-teams-control/releases
---

## Publishing a new version

There are two separate publishes, and only the first is automated.

**1. GitHub — automated.** `.github/workflows/release.yml` runs on any `v*`
tag. It builds through `package.yml`, the same path every PR takes. That runs
every test suite, builds both helpers, smoke-tests them, validates and packages
the `.streamDeckPlugin`, then opens it on a Mac to verify it. The workflow then
checks the tag against the manifest version and attaches the package to the
GitHub release. If the manifest declares macOS, the release fails unless the
Mac helper is signed and notarized.

```bash
# 1. bump "Version" in com.bad-duck.teamscontrol.sdPlugin/manifest.json
#    Stream Deck wants four parts, for example 1.5.0.0
# 2. commit it
git tag -a v1.5.0 -m "v1.5.0" && git push origin v1.5.0
```

The tag check is the point of that step: a `v1.5.0` tag on a manifest still
saying `1.4.0.0` fails the run instead of shipping a build whose release notes
describe something else. Re-running a tag that already exists is possible
through the workflow's `workflow_dispatch` input.

**2. Marketplace — manual.** Elgato has no public API or CLI for submission;
`@elgato/cli` stops at `pack`. Uploading is done by hand in
[Maker Console](https://maker.elgato.com):

1. **Products** → the product → **Versions** → **Create version**.
2. Upload the `.streamDeckPlugin` attached to the stable `v*` GitHub release,
   so what ships is the artifact CI built rather than a local rebuild. **Never
   the rolling `macos-test` prerelease.** Its package has the same file name,
   declares macOS as well as Windows, and is numbered above the stable release
   of the same version, so Maker Console accepts it as an update. That is how
   1.11.0.17, then a Mac-only test build, was published in place of 1.11.0.
3. Paste the release notes.
4. Tick **Automatically publish after being approved** unless the release has
   to land on a particular date — if it does, leave it unticked and press
   **Release** in the **Versions** tab once approved.

Review takes **4–10 business days** in busy periods, so a version is not live
the day it is submitted. Only the most recent *approved* version is offered to
users, and metadata and media are versioned separately from the product file —
changing the description or the gallery does not require a new version, and a
new version does not refresh them.

Media and copy changes go through the **Details** and **Media** tabs. The name
and monetization cannot be changed in Maker Console at all; those need an email
to maker@elgato.com.

---

## Before submitting

- [x] A Maker Console account exists and the organization name matches the
      manifest `Author` field — Bad Duck Software, set in 1.5.0.
- [x] The name cleared review at first publication, so the trademark question
      below is settled in practice. It is kept for the reasoning, not as an
      open decision.
- [ ] `npm run test` passes and CI is green on the commit being shipped.
- [ ] The `.streamDeckPlugin` uploaded is the one the release workflow built.
- [ ] It is the stable `v*` release's package, not `macos-test`'s: its manifest
      declares Windows only, its version ends in `.0`, it contains
      `bin/sidecar/TeamsBridge.exe` and no `TeamsBridge.app`, and its version
      is above the one the listing is on.
- [ ] The **Details** tab carries the description from this file. A new
      version does not refresh it.
- [ ] The **Media** tab carries all seven gallery items, not the original three.

Media and copy are versioned separately from the product file, so the two
uploads below are independent: a new version does not refresh the description or
the gallery, and changing those does not require a new version.

### Trademark

"Teams" is Microsoft's trademark, and Elgato's guidelines say a product name
must not infringe one. Naming a plugin after the application it controls is
normal and is nominative use. The name cleared review at first publication,
which settles it in practice, but the reasoning is kept because a name can only
be changed after creation by emailing maker@elgato.com — so a future rename is
expensive and worth avoiding. The description states plainly that
the plugin is not affiliated with or endorsed by Microsoft, no Microsoft logo or
proprietary artwork is bundled, and the icons come from Microsoft's MIT-licensed
Fluent sets.

If Elgato ever asks for a change, it has to go through maker@elgato.com; the
name cannot be edited in Maker Console.
