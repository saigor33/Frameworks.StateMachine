# StateMachine

Конечный автомат с синхронными переходами. Состояние описывает, чем модуль занят в данный
момент, а переход выполняет логику перехода в следующее состояние.

## Требования

- Unity 2020.3 или новее.
- Дополнительные пакеты не нужны.

## Установка

Добавьте пакет в `Packages/manifest.json`:

```json
{
  "dependencies": {
    "com.saigor33.statemachine": "https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine"
  }
}
```

Чтобы зафиксировать версию, добавьте ревизию после пути:

```text
https://github.com/saigor33/Frameworks.StateMachine.git?path=Frameworks/com.saigor33.statemachine#v2.0.0
```

Также можно использовать **Window > Package Manager > + > Add package from git URL...** с тем же URL.

## Быстрый старт

```csharp
using saigor33.StateMachine;

// Базовые типы уровня проекта.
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
    protected override void OnEnter() { /* подписки */ }
    protected override void OnExit() { /* отписки */ }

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

## Lifecycle перехода и callbacks

Переход синхронный. Машина выполняет шаги в таком порядке:

1. `OnExit` текущего состояния.
2. `Execute` перехода. Он возвращает `nextState` и необязательный callback завершения.
3. `OnEnter` следующего состояния.
4. `OnAfterTransitionFinished` следующего состояния (фазы `WaitInvokeAfterTransitionFinished` → `AfterTransitionFinishedInvoking`).
5. `onTransitionFinished` callback выполненного перехода.

### `OnAfterTransitionFinished`

Нужен, чтобы запустить работу состояния, которая должна уже идти к моменту уведомления внешнего мира о новом состоянии. Например, `SearchingState` запускает здесь поиск матча.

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

`Leave` запрещён внутри `OnAfterTransitionFinished`. Если после перехода сразу нужен ещё один, решение принимается в `Execute`: верните нужный `nextState`. `Leave` разрешён только в активной фазе (`WaitLeave`); он также запрещён в `OnEnter` и `OnExit`.

### `onTransitionFinished`

Уведомляет внешний код о завершении перехода. После этого callback новое состояние полностью инициализировано, и слушатели могут с ним взаимодействовать — например, вызвать `CancelSearch()`.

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

Для перехода с контекстом callback получает тот же контекст:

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

### Почему важен порядок

`OnAfterTransitionFinished` выполняется до `onTransitionFinished` намеренно. Если сначала уведомить внешний мир, слушатель может отменить поиск до вызова `StartSearch()`. Отмена потеряется, а поиск всё равно стартует. Это же правило действует для любой операции, запускаемой в `OnAfterTransitionFinished`: слушатель `onTransitionFinished` может рассчитывать, что она уже выполняется.

Оба callback синхронные, исключения из них не перехватываются: падение означает баг в коде состояния или перехода.

## Инициализация и восстановление между сессиями

Начальное состояние входит без перехода, поэтому `OnAfterTransitionFinished` для него **не** вызывается. Это сделано намеренно: машина восстанавливает состояние, в котором игрок завершил прошлую сессию, но работа этого состояния может быть уже неактуальна. Например, восстановленному `SearchingState` не нужно заново вызывать `StartSearch()`: результат запроса из прошлой сессии уже может быть получен.

Такие операции должны запускаться вручную через проектный offline handler. В Demo `IOfflineHandlerState` объявлен в фиче `Match`, а не в пакете: разным проектам могут быть нужны разные аргументы `HandleOffline`.

```csharp
var stateMachine = new Logic.StateMachine(initialState);

if (stateMachine.currentState is Logic.IOfflineHandlerState offlineHandlerState)
{
    offlineHandlerState.HandleOffline();
}
```

`SearchingState` реализует этот интерфейс. В Demo есть TODO — проверить результат запроса из прошлой сессии игрока. Интерфейс проектный, поэтому определяйте его в фиче, которая создаёт машину, и подгоняйте сигнатуру под нужды проекта.

## Правила

- `Leave` разрешён только из активного состояния (например, из обработчика события или публичного метода состояния). В любом другом состоянии будет выброшено исключение.
- **Запрещено** вызывать `Leave` из `OnEnter`, `OnExit`, `OnAfterTransitionFinished`, конструктора состояния и после `Dispose` машины.
- Если после перехода нужен сразу ещё один, решение принимается в `Execute`: верните нужный `nextState`.
- **Запрещено** повторно использовать экземпляр состояния после выхода из него: создавайте новое состояние для каждого перехода.
- При инициализации не рассчитывайте на `OnAfterTransitionFinished`: вызывайте проектный offline handler у восстановленного состояния.
- В `Execute` обязательно возвращайте непустой `nextState`.
- Подписки на внешние события оформляйте в `OnEnter`, отписки — в `OnExit`.
- Не вызывайте `Leave` из фоновых потоков: машина не потокобезопасна.
- Храните ссылку на машину и вызывайте `Dispose`, когда она больше не нужна.
- Не перехватывайте и не «прячьте» исключения из пользовательского кода переходов и состояний.

## Лицензия

MIT. См. [LICENSE.md](LICENSE.md).
