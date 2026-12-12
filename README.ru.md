# StateMachine

Конечный автомат для Unity с синхронными переходами.

## Документация

| Пакет | English | Русский |
| --- | --- | --- |
| StateMachine | [README](Frameworks/com.saigor33.statemachine/README.md) | [README.ru](Frameworks/com.saigor33.statemachine/README.ru.md) |
| StateGraphVisualizer | [README](Frameworks/com.saigor33.statemachine.stategraphvisualizer/README.md) | [README.ru](Frameworks/com.saigor33.statemachine.stategraphvisualizer/README.ru.md) |

## Установка

Добавьте пакеты в `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.saigor33.statemachine": "https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine",
    "com.saigor33.statemachine.stategraphvisualizer": "https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine.stategraphvisualizer"
  }
}
```

Чтобы зафиксировать версию, добавьте ревизию после пути:

```text
https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine#v2.0.0
```

Пакету StateGraphVisualizer также нужен
`org.nuget.microsoft.codeanalysis.csharp` из реестра Unity NuGet.
Полная настройка описана в его документации.

## Расположение пакетов

- `Frameworks/com.saigor33.statemachine` — реализация конечного автомата.
- `Frameworks/com.saigor33.statemachine.stategraphvisualizer` — инструмент редактора для построения графа состояний и переходов.

## Demo

`Demo` — проект Unity с примерами использования.

## Лицензия

MIT. См. [LICENSE](LICENSE).
