# StateMachine

Two Unity packages for explicit and predictable state flow: a runtime finite state machine
and an editor analyzer that builds a graph from the real FSM code.

| Package | Role | What it does |
| --- | --- | --- |
| **StateMachine** | Runtime FSM | Typed states and transitions, context-aware transitions, deterministic lifecycle callbacks, session restore, no `UnityEngine` dependency |
| **StateGraphVisualizer** | Editor analyzer | Reads the FSM with Roslyn, builds the actual state graph and generates Graphviz code |

## Why this repository exists

State flow often starts with a couple of bool flags and grows into a network of nested `if`
statements. It becomes hard to tell which transitions are possible, which callbacks run first
and what state the player will return to after restarting the game.

This repository solves both sides of the problem:

- **StateMachine** replaces flags with named states and typed transitions.
- **StateGraphVisualizer** closes the gap between code and diagrams: it analyzes the actual FSM
  instead of relying on a manually drawn scheme that quickly goes out of date.

The result is state logic that is easier to read, test and discuss.

## How the packages work together

1. Define states and transitions with **StateMachine**.
2. The machine runs transitions synchronously and guarantees the callback order.
3. Open **Tools > StateMachine > Visualization** and select the base state and transition types.
4. **StateGraphVisualizer** analyzes the source code and produces Graphviz code for the real graph.
5. Render the result in any Graphviz editor.

![EditorWindow](https://habrastorage.org/r/w1560/webt/ce/k2/yr/cek2yr59xmwpguqifkcey165wdm.png)

<div align="center">
    <img src="https://habrastorage.org/r/w780/webt/zf/0v/vr/zf0vvr2737crndo2w61umklhgoo.png" width="45%" />
    <img src="https://habrastorage.org/r/w780/webt/i1/cq/wz/i1cqwz4mmzhytfiucsznegaoeak.png" width="45%" />
</div>

## StateMachine

Runtime package with no dependency on `UnityEngine`:

- **Explicit states** — every state is a class with `OnEnter` / `OnExit`.
- **Typed transitions** — transitions return the next state; context-aware transitions are supported.
- **Deterministic order** — `OnExit` → `Execute` → `OnEnter` → `OnAfterTransitionFinished` → `onTransitionFinished`.
- **Safe restore** — the initial state is entered without a transition, so session restore does not replay stale work.
- **Testable logic** — the runtime assembly can be used outside Unity.

```csharp
using saigor33.StateMachine;

abstract class State : BaseState<State> { }
abstract class Transition : BaseTransition<State> { }

class StateMachine : BaseStateMachine<State>
{
    public StateMachine(State initialState) : base(initialState) { }
}

class IdleState : State
{
    public void Start() => Leave(new StartTransition());
}

class StartTransition : Transition
{
    protected override ExecuteResult Execute() =>
        new ExecuteResult { nextState = new WorkState() };
}

var stateMachine = new StateMachine(new IdleState());
stateMachine.GetTypedState<IdleState>().Start();
```

## StateGraphVisualizer

Editor package for understanding and documenting state flow:

- Analyzes the actual C# with Roslyn.
- Finds states and transitions derived from the selected base types.
- Generates Graphviz code for a graph with and without transitions.
- Opens from **Tools > StateMachine > Visualization**.
- Keeps the diagram in sync with the implementation.

## Repository layout

- `Frameworks/com.saigor33.statemachine` — runtime finite state machine.
- `Frameworks/com.saigor33.statemachine.stategraphvisualizer` — editor analyzer.
- `Demo` — Unity project that shows both packages in use.

## Installation

Add both packages to `Packages/manifest.json`:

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

`StateGraphVisualizer` also needs `org.nuget.microsoft.codeanalysis.csharp` from the Unity
NuGet registry. See its documentation for the full setup.

## Documentation

| Package | English | Русский |
| --- | --- | --- |
| StateMachine | [README](Frameworks/com.saigor33.statemachine/README.md) | [README.ru](Frameworks/com.saigor33.statemachine/README.ru.md) |
| StateGraphVisualizer | [README](Frameworks/com.saigor33.statemachine.stategraphvisualizer/README.md) | [README.ru](Frameworks/com.saigor33.statemachine.stategraphvisualizer/README.ru.md) |

## Requirements

- Unity 2020.3 or newer.
- `StateGraphVisualizer` requires the Unity NuGet registry for Roslyn.

## License

MIT. See [LICENSE](LICENSE).
