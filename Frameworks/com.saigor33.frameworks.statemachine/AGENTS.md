# AGENTS.md — Frameworks.StateMachine

Пакет с реализацией конечного автомата (FSM) без зависимостей от Unity.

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
   `OnAfterTransitionFinished` → `onTransitionFinished`.
5. Переход возвращает **новый** экземпляр состояния в `ExecuteResult.nextState`.

## Обязательные правила

- `Leave` разрешён только из активного состояния (например, из обработчика события или
  публичного метода состояния). В любом другом состоянии будет выброшено исключение.
- **Запрещено** вызывать `Leave` из `OnEnter`, `OnExit`, конструктора состояния и после
  `Dispose` машины — это программная ошибка, а не штатная ситуация.
- **Запрещено** повторно использовать экземпляр состояния после выхода из него:
  создавайте новое состояние для каждого перехода.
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
        new ExecuteResult { nextState = new WorkState() };
}
```
