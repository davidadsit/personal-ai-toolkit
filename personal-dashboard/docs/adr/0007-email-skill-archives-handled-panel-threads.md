# 0007. The email skill archives panel threads that no longer need the user

Status: Accepted, 2026-12-02

## Context

The Emails to address panel lists inbox threads that need the user. A thread leaves the panel only when the user replies, it leaves the inbox, or it is older than 7 days. Users often deal with a thread somewhere else: they accept a calendar invite, act on a notice in another app, or decide a notification needs nothing. The panel then keeps showing it, and its "why" goes stale, so people stop trusting the panel.

Until now the skill's only change to Gmail was archiving the threads the user picked on the page. It never sends email, and this decision keeps that. Clearing stale threads by hand means clicking Archive for mail that needs nothing.

## Decision

We move email handling into its own `/email` skill, which `/dashboard` follows and which people can also run on its own. When it refreshes the panel, it removes the INBOX label from threads that were on the previous panel and no longer need the user. It never archives a thread that was not on the panel.

## Consequences

- Easier: the panel stays current without the user archiving handled mail, including in the scheduled refresh.
- Harder: Claude's judgment now changes Gmail without asking each time, including in unattended runs. A wrong call hides a thread from the inbox. It stays in All Mail, and the skill reports every thread it archives, with its reason, so the user can move it back.

## Confirmation

The `/email` skill limits archiving to threads listed in the previous `dashboard/emails.json` and to the archive queue. The scheduled refresh's allowed Gmail tools stay search, get thread and remove label. Review checks that no skill gains another Gmail write tool.
