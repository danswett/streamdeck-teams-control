import XCTest
@testable import TeamsBridgeCore

/**
 * #66: a meeting started from the pre-join screen raises nothing, so the helper
 * has to be looking when it appears rather than up to fifteen seconds later.
 */
final class PollScheduleTests: XCTestCase {
    private let now = Date(timeIntervalSince1970: 1_000)
    private let schedule = PollSchedule(meeting: 0.7)

    func testLooksSoonWhileThePreJoinScreenIsUp() {
        XCTAssertEqual(schedule.next(inMeeting: false, confirmingEnd: false, preJoinSeenAt: now, now: now), 2)
    }

    func testKeepsLookingBrieflyAfterThePreJoinScreenGoes() {
        // Pressing Join takes the screen away a moment before the toolbar appears.
        let seen = now.addingTimeInterval(-10)
        XCTAssertEqual(schedule.next(inMeeting: false, confirmingEnd: false, preJoinSeenAt: seen, now: now), 2)
    }

    func testFallsBackToTheIdlePaceOnceTheGraceRunsOut() {
        let seen = now.addingTimeInterval(-20)
        XCTAssertEqual(schedule.next(inMeeting: false, confirmingEnd: false, preJoinSeenAt: seen, now: now), 15)
        XCTAssertEqual(schedule.next(inMeeting: false, confirmingEnd: false, preJoinSeenAt: nil, now: now), 15)
    }

    func testAMeetingAndAReCheckKeepTheirOwnPace() {
        XCTAssertEqual(schedule.next(inMeeting: true, confirmingEnd: false, preJoinSeenAt: now, now: now), 0.7)
        XCTAssertEqual(schedule.next(inMeeting: true, confirmingEnd: true, preJoinSeenAt: now, now: now), 0.5)
    }

    func testThePreJoinMarkerDefaultsToTheJoinButtonAndCanBeChangedOrTurnedOff() {
        XCTAssertEqual(Defaults.config().preJoinAutomationId, "prejoin-join-button")
        XCTAssertEqual(
            Defaults.overlay(Defaults.config(), json: #"{"preJoinAutomationId": "join-x"}"#).preJoinAutomationId,
            "join-x"
        )
        XCTAssertEqual(Defaults.overlay(Defaults.config(), json: #"{"preJoinAutomationId": ""}"#).preJoinAutomationId, "")
        XCTAssertEqual(
            Defaults.overlay(Defaults.config(), json: #"{"controls": {}}"#).preJoinAutomationId,
            "prejoin-join-button"
        )
    }
}
