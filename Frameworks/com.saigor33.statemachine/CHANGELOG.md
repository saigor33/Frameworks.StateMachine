# Changelog

All notable changes to this package are documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).

## [2.0.0] - 2026-12-12

### Changed

- **Breaking:** renamed namespace from `Frameworks.StateMachine` to `saigor33.StateMachine`.
- **Breaking:** renamed the UPM package from `com.saigor33.frameworks.statemachine` to `com.saigor33.statemachine`.
- **Breaking:** renamed the assembly definition from `saigor33.Frameworks.StateMachine` to `saigor33.StateMachine`.

## [1.0.0] - 2026-01-10

### Added

- Finite state machine with a current state, synchronous transitions and `Dispose`.
- State lifecycle: `OnEnter`, `OnExit` and `OnAfterTransitionFinished`.
- Transition callbacks: `onTransitionFinished` and context-aware transitions.
- Initialization rules for restoring state between sessions.
- Package documentation and a Demo project.

[2.0.0]: https://github.com/saigor33/Frameworks.StateMachine/releases/tag/v2.0.0
[1.0.0]: https://github.com/saigor33/Frameworks.StateMachine/releases/tag/v1.0.0
