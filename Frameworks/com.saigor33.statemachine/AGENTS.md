# AGENTS.md — Frameworks.StateMachine

Пакет с реализацией конечного автомата (FSM) без зависимостей от Unity.
Расположен в `Frameworks/com.saigor33.frameworks.statemachine`.

## Файлы пакета

- `BaseState.cs` — базовое состояние, lifecycle и запрос перехода через `Leave`.
- `BaseTransition.cs` — базовый переход (`Execute`) и результат с `nextState`.
- `BaseStateMachine.cs` — машина: хранит текущее состояние, выполняет переходы, `Dispose`.
- `TransitionWithContextWrapper.cs` — адаптер перехода с контекстом.

## Как устроена работа

1. Наследуйте `BaseState<TState>`, `BaseTransition<TState>` и, при необходимости,
   `BaseTransition<TState, TContext>`; `TState` — общий базовый класс состояний.
2. Машина наследуется от `BaseStateMachine<TState>` и создаётся с начальным состоянием.
3. Переход запускается только из активного состояния вызовом
   `Leave(new SomeTransition(...))` или `Leave(transition, context)`.
4. Машина синхронно выполняет переход:
   `OnExit` текущего состояния → `Execute` перехода → вход в `nextState` (`OnEnter`) →
   `OnAfterTransitionFinished` (фазы `WaitInvokeAfterTransitionFinished` →
   `AfterTransitionFinishedInvoking`) → `onTransitionFinished`.
5. Переход возвращает **новый** экземпляр состояния в `ExecuteResult.nextState`.

## Назначение callbacks

`OnAfterTransitionFinished` нужен состоянию, чтобы запустить свою операцию после входа
и до уведомления внешнего мира. Например, `SearchingState` запускает поиск матча.

`onTransitionFinished` уведомляет внешний мир о завершении перехода. После него новое
состояние полностью готово, и слушатели могут с ним взаимодействовать — например,
отменить поиск.

`OnAfterTransitionFinished` обязан выполняться **до** `onTransitionFinished`. Иначе
слушатель может отменить операцию до её запуска: отмена потеряется, а операция всё равно
стартует. Это же правило действует для любой операции, запускаемой в
`OnAfterTransitionFinished`.

Оба callback синхронные, исключения из них не перехватываются.

## Инициализация и восстановление между сессиями

Начальное состояние входит без перехода, поэтому `OnAfterTransitionFinished` для него
не вызывается. Это сделано намеренно: машина восстанавливает состояние, в котором игрок
завершил прошлую сессию, но работа этого состояния может быть уже неактуальна. Например,
восстановленному `SearchingState` не нужно заново вызывать `StartSearch`: результат
запроса из прошлой сессии уже может быть получен.

Такие операции должны запускаться вручную через `HandleOffline` у текущего состояния.
`IOfflineHandlerState` — пример подхода уровня проекта, а не часть пакета: в разных
проектах у метода могут быть разные аргументы, поэтому интерфейс определяется под
потребности проекта.

```csharp
if (stateMachine.currentState is IOfflineHandlerState offlineHandlerState)
{
    offlineHandlerState.HandleOffline();
}
```

## Обязательные правила

- `Leave` разрешён только из активного состояния (например, из обработчика события или
  публичного метода состояния). В любом другом состоянии будет выброшено исключение.
- **Запрещено** вызывать `Leave` из `OnEnter`, `OnExit`, `OnAfterTransitionFinished`,
  конструктора состояния и после `Dispose` машины.
- Если после перехода нужен сразу ещё один, решение принимается в `Execute`:
  верните нужный `nextState`. Не пытайтесь вызвать `Leave` из
  `OnAfterTransitionFinished`.
- **Запрещено** повторно использовать экземпляр состояния после выхода из него:
  создавайте новое состояние для каждого перехода.
- При инициализации не рассчитывайте на `OnAfterTransitionFinished`: вызывайте
  `HandleOffline` у восстановленного состояния, если оно реализует проектный интерфейс.
- В `Execute` обязательно возвращайте непустой `nextState`.
- Подписки на внешние события оформляйте в `OnEnter`, отписки — в `OnExit`.
- Не вызывайте `Leave` из фоновых потоков: машина не потокобезопасна.
- Храните ссылку на машину и вызывайте `Dispose`, когда она больше не нужна;
  после `Dispose` обращаться к `currentState` нельзя.
- Не перехватывайте и не «прячьте» исключения из пользовательского кода переходов и
  состояний — падение означает баг, который нужно исправлять.

## Пример

```csharp
class IdleState : BaseState
{
    protected override void OnEnter() { /* подписки */ }
    protected override void OnExit() { /* отписки */ }

    public void Start() => Leave(new StartTransition());
}

class StartTransition : BaseTransition
{
    protected override ExecuteResult Execute() =>
        new ExecuteResult
        {
            nextState = new WorkState(),
            onTransitionFinished = () => ui.ShowWorkScreen()
        };
}

class WorkState : BaseState
{
    protected override void OnEnter() { /* подписки */ }
    protected override void OnExit() { /* отписки */ }

    protected override void OnAfterTransitionFinished()
    {
        // Запуск операции до уведомления внешнего мира.
    }
}
```
