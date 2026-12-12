# AGENTS.md

Guidance for AI agents working in this repository.

## Layout

- UPM packages live in `Frameworks/`; folder names match the package names in `package.json`.
- `Frameworks/com.saigor33.statemachine` — runtime finite state machine. FSM-specific rules are in its `AGENTS.md`.
- `Frameworks/com.saigor33.statemachine.stategraphvisualizer` — editor tool that builds state graphs.
- `Demo/` — Unity project with usage examples.
- Root `README.md` / `README.ru.md` are short indexes; package docs live in each package.
- Each package has `README.md` / `README.ru.md` and `CHANGELOG.md` / `CHANGELOG.ru.md`.

## Constraints

- Minimum Unity version: **2020.3** (C# 8 support is not guaranteed).
- The StateMachine runtime assembly must not reference `UnityEngine`.
- Public API names are frozen (camelCase). Renaming requires a major version and a CHANGELOG entry.
- Do not edit `.meta` files by hand in a Unity project; keep the existing GUID when moving files.

## Workflow

- One logical change per commit.
- User-visible changes go to `CHANGELOG.md` and `CHANGELOG.ru.md` of the affected package.
- Bump `version` in `package.json` following SemVer and update dependent versions in
  `Demo/Packages/packages-lock.json`.
- Tag releases as `vX.Y.Z`.
- Keep English and Russian documentation in sync.
