# История изменений

Все значимые изменения пакета документируются в этом файле.

Формат основан на [Keep a Changelog](https://keepachangelog.com/ru/1.1.0/),
проект следует [семантическому версионированию](https://semver.org/lang/ru/).

## [2.0.0] - 2026-12-12

### Изменено

- **Критическое изменение:** пространство имён `Frameworks.StateMachine` переименовано в `saigor33.StateMachine`.
- **Критическое изменение:** UPM-пакет `com.saigor33.frameworks.statemachine` переименован в `com.saigor33.statemachine`.
- **Критическое изменение:** assembly definition `saigor33.Frameworks.StateMachine` переименован в `saigor33.StateMachine`.

## [1.0.0] - 2026-01-10

### Добавлено

- Конечный автомат с текущим состоянием, синхронными переходами и `Dispose`.
- Lifecycle состояний: `OnEnter`, `OnExit` и `OnAfterTransitionFinished`.
- Callback завершения перехода `onTransitionFinished` и переходы с контекстом.
- Правила инициализации и восстановления состояния между сессиями.
- Документация пакета и Demo-проект.

[2.0.0]: https://github.com/saigor33/Frameworks.StateMachine/releases/tag/v2.0.0
[1.0.0]: https://github.com/saigor33/Frameworks.StateMachine/releases/tag/v1.0.0
