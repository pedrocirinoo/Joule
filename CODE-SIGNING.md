# Code signing policy

Free code signing provided by [SignPath.io](https://about.signpath.io/), certificate by [SignPath Foundation](https://signpath.org/).

> **Status:** the application to the SignPath Foundation has not been approved yet. Until it is, Joule releases are **not signed**. This page describes how signing will work once it is.

## What gets signed

Only files built from this repository: `Joule.exe` and the installer `JouleApp-win-Setup.exe`.
Files that come from other projects are not signed with this certificate. Velopack's `Update.exe` and its launcher, for example, are third-party code (MIT, [velopack/velopack](https://github.com/velopack/velopack)).

## How a signed release is built

1. The release is built by GitHub Actions from this public repository (`.github/workflows/`), never on a personal computer.
2. Before the first signed release, the GitHub build is compared with a local build of the same commit, to check that both come from the same code.
3. Each signing request is approved by hand, one release at a time.

## Roles

Joule is maintained by one person, who holds all three roles:

| Role | Who |
|---|---|
| Committer and reviewer | [@DillanCidral](https://github.com/DillanCidral) |
| Approver of each signing request | [@DillanCidral](https://github.com/DillanCidral) |

Code from other people only enters through pull requests reviewed by the maintainer. Multi-factor authentication must be enabled on the GitHub and SignPath accounts used for releases.

## Privacy

Joule does not send any data anywhere. The only network access is the updater, which checks this repository's GitHub Releases when the app starts (from version 0.2.4; before that, once an hour). From version 0.2.4 it can be turned off in Settings (**Check for updates automatically**); updates are then checked only when you ask, in About. Details: [SECURITY.md](SECURITY.md#privacy).
