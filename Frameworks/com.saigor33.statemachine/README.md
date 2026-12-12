# StateMachine

A finite state machine with synchronous transitions. A state describes what the module is
doing at the moment, and a transition performs the logic of moving to the next state.

## Requirements

- Unity 2020.3 or newer.
- No additional packages.

## Installation

Add the package to `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.saigor33.statemachine": "https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine"
  }
}
```

To pin a version, add a revision after the path:

```text
https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine#v2.0.0
```

You can also use **Window > Package Manager > + > Add package from git URL...** with the same URL.

## Quick start

```csharp
using saigor33.StateMachine;

// Project-level base types.
abstract class State : BaseState<State> { }
abstract class Transition<TContext> : BaseTransition<State, TContext> { }
abstract class Transition : BaseTransition<State> { }

class StateMachine : BaseStateMachine<State>
{
    public StateMachine(State initialState) : base(initialState) { }
}
```

```csharp
class IdleState : State
{
    protected override void OnEnter() { /* subscriptions */ }
    protected override void OnExit() { /* unsubscriptions */ }

    public void Start() => Leave(new StartTransition());
}

class StartTransition : Transition
{
    protected override ExecuteResult Execute() =>
        new ExecuteResult
        {
            nextState = new WorkState(),
            onTransitionFinished = () => ui.ShowWorkScreen()
        };
}
```

```csharp
var stateMachine = new StateMachine(new IdleState());
stateMachine.GetTypedState<IdleState>().Start();
```

## Transition lifecycle and callbacks

A transition is synchronous. The state machine performs these steps in order:

1. `OnExit` of the current state.
2. `Execute` of the transition. It returns `nextState` and an optional completion callback.
3. `OnEnter` of the next state.
4. `OnAfterTransitionFinished` of the next state (phases `WaitInvokeAfterTransitionFinished` → `AfterTransitionFinishedInvoking`).
5. `onTransitionFinished` callback of the executed transition.

### `OnAfterTransitionFinished`

It is needed to start state-specific work that must already be running when the outside world is notified about the new state. For example, `SearchingState` starts a match search here.

```csharp
partial class SearchingState : BaseState
{
    readonly IMatchMaker.ISearchHandler _searchHandler;

    protected override void OnEnter()
    {
        _searchHandler.onSearchFinished += OnSearchFinished;
    }

    protected override void OnExit()
    {
        _searchHandler.onSearchFinished -= OnSearchFinished;
    }

    protected override void OnAfterTransitionFinished()
    {
        _searchHandler.StartSearch();
    }

    public void CancelSearch()
    {
        _searchHandler.CancelSearch();
    }
}
```

`Leave` is forbidden inside `OnAfterTransitionFinished`. If the transition must be followed by another one synchronously, decide it in `Execute` and return the proper `nextState`. `Leave` is allowed only in the active phase (`WaitLeave`); it is also forbidden in `OnEnter` and `OnExit`.

### `onTransitionFinished`

It notifies external code that the transition is complete. After this callback the new state is fully initialized, so listeners can safely interact with it — for example, call `CancelSearch()`.

```csharp
protected override ExecuteResult Execute()
{
    return new ExecuteResult
    {
        nextState = new SearchingState(_statesContext, searchHandler),
        onTransitionFinished = () => matchUi.ShowSearchScreen()
    };
}
```

For a transition with context the callback receives the same context:

```csharp
class FinishMatchTransition : BaseTransition<FinishMatchTransition.Context>
{
    protected override ExecuteResult Execute(Context context)
    {
        return new ExecuteResult
        {
            nextState = new WaitStartSearchState(_statesContext),
            onTransitionFinished = finishedContext => matchUi.ShowResult(finishedContext.isPlayerWon)
        };
    }
}
```

### Why the order matters

`OnAfterTransitionFinished` runs before `onTransitionFinished` on purpose. If the world were notified first, a listener could cancel the search before `StartSearch()` was called. The cancellation would be lost and the search would start afterwards anyway. The same rule applies to any operation launched in `OnAfterTransitionFinished`: a listener of `onTransitionFinished` may rely on it already being in progress.

Both callbacks are synchronous and exceptions from them are not caught: a failure is a bug in the state or transition code.

## Initialization and restoring state between sessions

The initial state is entered without a transition, so `OnAfterTransitionFinished` is **not** called for it. This is intentional: the state machine must be restored between player sessions to the state it had when the session ended, but the work of that state may no longer be valid. For example, a restored `SearchingState` should not blindly call `StartSearch()` again: the request from the previous session may already have a result.

Such operations must be started manually through a project-specific offline handler. In the Demo project `IOfflineHandlerState` is declared in the `Match` feature, not in the package: different projects may need different arguments for `HandleOffline`.

```csharp
var stateMachine = new Logic.StateMachine(initialState);

if (stateMachine.currentState is Logic.IOfflineHandlerState offlineHandlerState)
{
    offlineHandlerState.HandleOffline();
}
```

`SearchingState` implements this interface. In the Demo it contains a TODO to check the request result from the player's previous session. The interface is project-level, so define it in the feature that creates the state machine and adjust its signature to the project's needs.

## Rules

- `Leave` is allowed only from the active state (for example, from an event handler or a public state method). It throws in any other state.
- **Do not** call `Leave` from `OnEnter`, `OnExit`, `OnAfterTransitionFinished`, a state constructor, or after the machine is disposed.
- If another transition is needed immediately, decide it in `Execute` and return the proper `nextState`.
- **Do not** reuse a state instance after leaving it: create a new state for every transition.
- During initialization do not rely on `OnAfterTransitionFinished`: call the project offline handler for the restored state.
- Always return a non-null `nextState` from `Execute`.
- Subscribe to external events in `OnEnter` and unsubscribe in `OnExit`.
- Do not call `Leave` from background threads: the machine is not thread-safe.
- Keep a reference to the machine and call `Dispose` when it is no longer needed.
- Do not catch and hide exceptions from transition and state code.

## License

MIT. See [LICENSE.md](LICENSE.md).
