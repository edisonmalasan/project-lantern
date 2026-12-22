# Project Lantern

"Project Lantern" is an internal code name. The public name is not chosen: Lanternbound and Tetherlight are both taken on Steam.

A 2D action game in Unity for Windows on Steam, playable alone or with up to three invited friends. One player's own game acts as the server.

- **Design:** `docs/design.md` is the approved design. Do not change a decision in it without asking the user.
- **Words:** `GLOSSARY.md` defines the project's terms. Use them in code, issues and docs.
- **Research:** `docs/research/`.

The user is the only developer and is new to Unity. Explain steps in plain English.

## Unity

- The Unity project lives in `game/`.
- Editor version: Unity 6.7 LTS (`6000.7.1f1`).
- Control Unity with the official `unity` command-line tool. `unity skill show` prints its guide.
- The development PC has 8 GB of memory. Never run more than one Unity Editor at a time, and never start one while another agent is using it.
- Online play is part of every feature from the start. Never build a single-player version to convert later.

## Agent skills

### Issue tracker

Issues and specs live in GitHub Issues for `edisonmalasan/game-research`. See `docs/agents/issue-tracker.md`.

### Triage labels

The five default labels are used unchanged. See `docs/agents/triage-labels.md`.

### Domain docs

Single-context: one `GLOSSARY.md` and `docs/adr/` at the repo root. See `docs/agents/domain.md`.
