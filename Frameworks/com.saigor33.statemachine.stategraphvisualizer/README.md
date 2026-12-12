# StateGraphVisualizer

An editor tool that analyzes states and transitions and generates Graphviz code for drawing
state diagrams. Roslyn (`Microsoft.CodeAnalysis.CSharp`) is used for source code analysis.

## Requirements

- Unity 2020.3 or newer.
- `com.saigor33.statemachine` 2.0.0.
- `org.nuget.microsoft.codeanalysis.csharp` 4.3.1 from the Unity NuGet registry.

## Installation

Add the package and the NuGet registry to `Packages/manifest.json`:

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

The package declares its dependencies on `com.saigor33.statemachine` and
`org.nuget.microsoft.codeanalysis.csharp`, so the package manager resolves them automatically.

To pin a version, add a revision after the path:

```text
https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine.stategraphvisualizer#v2.0.0
```

## Usage

1. Open **Tools > StateMachine > Visualization**.
2. Select the base state, base transition and base transition with context types.
3. Select the source code directory.
4. Click **Generate**.

The tool produces two Graphviz texts: a state graph and a state graph with transitions.
Use an online editor to render them:

- https://www.devtoolsdaily.com/graphviz
- https://graph.flyte.org

![EditorWindow](https://habrastorage.org/r/w1560/webt/ce/k2/yr/cek2yr59xmwpguqifkcey165wdm.png)

<div align="center">
    <img src="https://habrastorage.org/r/w780/webt/zf/0v/vr/zf0vvr2737crndo2w61umklhgoo.png" width="45%" />
    <img src="https://habrastorage.org/r/w780/webt/i1/cq/wz/i1cqwz4mmzhytfiucsznegaoeak.png" width="45%" />
</div>

## License

MIT. See [LICENSE.md](LICENSE.md).
