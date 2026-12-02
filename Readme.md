# Table of contents
* [Frameworks](#Frameworks)
* [StateMachine](#StateMachine)
* [StateGraphVisualizer](#StateGraphVisualizer)
* [Demo](#Demo)
<br><br>

<a name="Frameworks"></a>
# Frameworks
Unity packages live in the `Frameworks` folder. Folder names match the package names from `package.json`:

- `Frameworks/com.saigor33.frameworks.statemachine` — finite state machine implementation.
- `Frameworks/com.saigor33.frameworks.statemachine.stategraphvisualizer` — editor tool that builds a graph of states and transitions.

Assemblies:
- `saigor33.Frameworks.StateMachine`
- `saigor33.Frameworks.StateMachine.StateGraphVisualizer`

<a name="StateMachine"></a>
# StateMachine
State - describes the state of the module, what the module is doing at this moment, and what actions can be performed in this state.<br>
Transition - performs the logic of the transition between states.

```cs
class State : BaseState
{
    class Transition : BaseTransition
    {
        protected override ExecuteResult Execute()
        {
            // Transitions logic
            return new ExecuteResult { nextState = new State() }; // Determinate next state logic 
        }
    }

    protected override void OnEnter()
    {
        // Subscribtions
    }
    protected override void OnExit()
    {
        // Unsubscribtions
    }

    public void ExternalInteraction()
    {
        // Other logic
        
        Leave(new Transition());
    }
}
```

Get started with StateMachine:
```cs
    abstract class BaseState : Frameworks.StateMachine.BaseState<BaseState> { }
    
    abstract class BaseTransition<TContext> : Frameworks.StateMachine.BaseTransition<BaseState, TContext> { }
    abstract class BaseTransition : Frameworks.StateMachine.BaseTransition<BaseState> { }

    
    class StateMachine : Frameworks.StateMachine.BaseStateMachine<BaseState>
    {
        public StateMachine(BaseState initialState) : base(initialState) { }
    }
    
    public Component(/* dependencies */)
    {
        var statesContext = new Logic.StatesContext(/* dependencies */);
        var initialState = new Logic.ExampleState(statesContext);
        var stateMachine = new Logic.StateMachine(initialState);
        
        stateMachine.GetTypedState<Logic.ExampleState>().ExternalInteraction();
    }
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

```cs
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

```cs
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

```cs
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

### Initialization and restoring state between sessions

The initial state is entered without a transition, so `OnAfterTransitionFinished` is **not** called for it. This is intentional: the state machine must be restored between player sessions to the state it had when the session ended, but the work of that state may no longer be valid. For example, a restored `SearchingState` should not blindly call `StartSearch()` again: the request from the previous session may already have a result.

Such operations must be started manually through a project-specific offline handler. In the Demo project `IOfflineHandlerState` is declared in the `Match` feature, not in the package: different projects may need different arguments for `HandleOffline`.

```cs
var stateMachine = new Logic.StateMachine(initialState);

if (stateMachine.currentState is Logic.IOfflineHandlerState offlineHandlerState)
{
    offlineHandlerState.HandleOffline();
}
```

`SearchingState` implements this interface. In the Demo it contains a TODO to check the request result from the player's previous session. The interface is project-level, so define it in the feature that creates the state machine and adjust its signature to the project's needs.

<a name="StateGraphVisualizer"></a>
# StateGraphVisualizer 

StateGraphVisualizer package contains state graph detection logic.<br>
Microsoft.CodeAnalysis libraries (or Roslyn) are used for detection.

<div align="center">

![EditorWindow](https://habrastorage.org/r/w1560/webt/ce/k2/yr/cek2yr59xmwpguqifkcey165wdm.png)

</div>

Run on top panel Tools/StateMachine/Visualization.<br>
Select BaseState, BaseTransition and BaseTransition with context for determinate StateGraph.

The logic generates the `Graphviz` code for drawing diagrams.<br>
Use online editors for drawing `Graphviz` code. For examples:
- https://www.devtoolsdaily.com/graphviz
- https://graph.flyte.org

<div align="center">
    <img src="https://habrastorage.org/r/w780/webt/zf/0v/vr/zf0vvr2737crndo2w61umklhgoo.png" width="45%" />
    <img src="https://habrastorage.org/r/w780/webt/i1/cq/wz/i1cqwz4mmzhytfiucsznegaoeak.png" width="45%" />
</div>

<a name="Demo"></a>
# Demo
Demo folder - Unity project with examples.
In the project:
- Connected OpenUPM with Roslyn libraries (Microsoft.CodeAnalysis.CSharp library name in the Unity Package Manager).
- Connected the StateMachine package from `Frameworks/com.saigor33.frameworks.statemachine`.
- Connected the StateGraphVisualizer package from `Frameworks/com.saigor33.frameworks.statemachine.stategraphvisualizer`.
- `Match` feature with state machine created (see `/Demo/Assets/Scripts/Match/`).

Used Unity 6000.3.3f1 version.
