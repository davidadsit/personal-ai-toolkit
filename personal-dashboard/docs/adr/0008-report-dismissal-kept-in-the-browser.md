# 0008. A report's dismissal is kept in the browser

Status: Accepted, 2026-12-07

## Context

Some workspaces get a periodic report, such as a weekly review a scheduled job writes as Markdown. Opening it in its own window is easy to miss and hard to find again. People want it on the dashboard: a bell that pulses until they deal with it, a dialog to read it, and a way to snooze or dismiss it until the next report.

Dismissal is state. It could live in the browser, or in a workspace file written through the server.

## Decision

We render the newest report from a folder declared in `dashboard.json` into the page, behind a bell and a modal dialog, and keep the dismissal in the browser's local storage, keyed by the report's file name.

## Consequences

- Easier: the page stays static (ADR 0004), works when opened from disk, and the server needs no new request. A new report has a new name, so the bell returns on its own.
- Harder: dismissing in one browser doesn't dismiss in another, and clearing site data brings the bell back.

## Confirmation

Acceptance checks 27 and 28 in the spec cover choosing the report, the empty cases, the folder check and the Markdown rendering. The browser behaviour is in spec section 6.9.
