# StateMachine

A finite state machine for Unity with synchronous transitions.

## Documentation

| Package | English | Русский |
| --- | --- | --- |
| StateMachine | [README](Frameworks/com.saigor33.statemachine/README.md) | [README.ru](Frameworks/com.saigor33.statemachine/README.ru.md) |
| StateGraphVisualizer | [README](Frameworks/com.saigor33.statemachine.stategraphvisualizer/README.md) | [README.ru](Frameworks/com.saigor33.statemachine.stategraphvisualizer/README.ru.md) |

## Installation

Add the packages to `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.saigor33.statemachine": "https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine",
    "com.saigor33.statemachine.stategraphvisualizer": "https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine.stategraphvisualizer"
  }
}
```

To pin a version, add a revision after the path:

```text
https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine#v2.0.0
```

The StateGraphVisualizer package also needs
`org.nuget.microsoft.codeanalysis.csharp` from the Unity NuGet registry.
See its documentation for the full setup.

## Package locations

- `Frameworks/com.saigor33.statemachine` — finite state machine implementation.
- `Frameworks/com.saigor33.statemachine.stategraphvisualizer` — editor tool that builds a graph of states and transitions.

## Demo

`Demo` is a Unity project with usage examples.

## License

MIT. See [LICENSE](LICENSE).
