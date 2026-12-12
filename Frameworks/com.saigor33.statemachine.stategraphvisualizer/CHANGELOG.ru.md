# История изменений

Все значимые изменения пакета документируются в этом файле.

Формат основан на [Keep a Changelog](https://keepachangelog.com/ru/1.1.0/),
проект следует [семантическому версионированию](https://semver.org/lang/ru/).

## [2.0.0] - 2026-12-12

### Изменено

- **Критическое изменение:** пространство имён `Frameworks.StateMachine.StateGraphVisualizer` переименовано в `saigor33.StateMachine.StateGraphVisualizer`.
- **Критическое изменение:** UPM-пакет `com.saigor33.frameworks.statemachine.stategraphvisualizer` переименован в `com.saigor33.statemachine.stategraphvisualizer`.
- **Критическое изменение:** assembly definition `saigor33.Frameworks.StateMachine.StateGraphVisualizer` переименован в `saigor33.StateMachine.StateGraphVisualizer`.
- Зависимость от `com.saigor33.statemachine` обновлена до `2.0.0`.

## [1.0.0] - 2026-01-20

### Добавлено

- Анализ состояний и переходов на основе Roslyn.
- Генерация кода Graphviz для графа состояний с переходами и без них.
- Окно редактора `Tools/StateMachine/Visualization`.
- Документация пакета.

[2.0.0]: https://github.com/saigor33/Frameworks.StateMachine/releases/tag/v2.0.0
[1.0.0]: https://github.com/saigor33/Frameworks.StateMachine/releases/tag/v1.0.0
