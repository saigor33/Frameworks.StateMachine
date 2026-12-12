# StateGraphVisualizer

Инструмент редактора, который анализирует состояния и переходы и генерирует код Graphviz
для отрисовки диаграмм состояний. Для анализа исходного кода используется Roslyn
(`Microsoft.CodeAnalysis.CSharp`).

## Требования

- Unity 2020.3 или новее.
- `com.saigor33.statemachine` 2.0.0.
- `org.nuget.microsoft.codeanalysis.csharp` 4.3.1 из реестра Unity NuGet.

## Установка

Добавьте пакет и реестр NuGet в `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.saigor33.statemachine.stategraphvisualizer": "https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine.stategraphvisualizer"
  },
  "scopedRegistries": [
    {
      "name": "Unity NuGet",
      "url": "https://unitynuget-registry.openupm.com",
      "scopes": [
        "org.nuget"
      ]
    }
  ]
}
```

Пакет объявляет зависимости от `com.saigor33.statemachine` и
`org.nuget.microsoft.codeanalysis.csharp`, поэтому package manager разрешит их автоматически.

Чтобы зафиксировать версию, добавьте ревизию после пути:

```text
https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine.stategraphvisualizer#v2.0.0
```

## Использование

1. Откройте **Tools > StateMachine > Visualization**.
2. Выберите базовые типы состояния, перехода и перехода с контекстом.
3. Выберите каталог с исходным кодом.
4. Нажмите **Generate**.

Инструмент формирует два текста Graphviz: граф состояний и граф состояний с переходами.
Для отрисовки используйте онлайн-редакторы:

- https://www.devtoolsdaily.com/graphviz
- https://graph.flyte.org

![EditorWindow](https://habrastorage.org/r/w1560/webt/ce/k2/yr/cek2yr59xmwpguqifkcey165wdm.png)

<div align="center">
    <img src="https://habrastorage.org/r/w780/webt/zf/0v/vr/zf0vvr2737crndo2w61umklhgoo.png" width="45%" />
    <img src="https://habrastorage.org/r/w780/webt/i1/cq/wz/i1cqwz4mmzhytfiucsznegaoeak.png" width="45%" />
</div>

## Лицензия

MIT. См. [LICENSE.md](LICENSE.md).
