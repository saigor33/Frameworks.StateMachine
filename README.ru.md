# StateMachine

Два пакета для Unity с явным и предсказуемым потоком состояний: runtime-машина состояний
и анализатор редактора, который строит граф по реальному коду FSM.

| Пакет | Роль | Что делает |
| --- | --- | --- |
| **StateMachine** | Runtime FSM | Типизированные состояния и переходы, переходы с контекстом, детерминированный lifecycle, восстановление между сессиями, без зависимости от `UnityEngine` |
| **StateGraphVisualizer** | Анализатор для Editor | Разбирает FSM через Roslyn, строит фактический граф состояний и генерирует код Graphviz |

## Зачем этот репозиторий

Поток состояний часто начинается с пары bool-флагов и вырастает в сеть вложенных `if`.
Становится сложно понять, какие переходы возможны, какие callbacks выполняются первыми и в
какое состояние игрок вернётся после перезапуска игры.

Репозиторий решает обе стороны задачи:

- **StateMachine** заменяет флаги именованными состояниями и типизированными переходами.
- **StateGraphVisualizer** убирает разрыв между кодом и схемой: он анализирует реальную FSM,
  а не полагается на нарисованную вручную схему, которая быстро устаревает.

В результате логику состояний проще читать, тестировать и обсуждать.

## Как пакеты работают вместе

1. Опишите состояния и переходы с помощью **StateMachine**.
2. Машина выполняет переходы синхронно и гарантирует порядок callbacks.
3. Откройте **Tools > StateMachine > Visualization** и выберите базовые типы состояний и переходов.
4. **StateGraphVisualizer** проанализирует исходный код и сформирует Graphviz-код реального графа.
5. Отрисуйте результат в любом редакторе Graphviz.

![EditorWindow](https://habrastorage.org/r/w1560/webt/ce/k2/yr/cek2yr59xmwpguqifkcey165wdm.png)

<div align="center">
    <img src="https://habrastorage.org/r/w780/webt/zf/0v/vr/zf0vvr2737crndo2w61umklhgoo.png" width="45%" />
    <img src="https://habrastorage.org/r/w780/webt/i1/cq/wz/i1cqwz4mmzhytfiucsznegaoeak.png" width="45%" />
</div>

## StateMachine

Runtime-пакет без зависимости от `UnityEngine`:

- **Явные состояния** — каждое состояние это класс с `OnEnter` / `OnExit`.
- **Типизированные переходы** — переход возвращает следующее состояние; поддерживается контекст.
- **Детерминированный порядок** — `OnExit` → `Execute` → `OnEnter` → `OnAfterTransitionFinished` → `onTransitionFinished`.
- **Безопасное восстановление** — начальное состояние входит без перехода, поэтому сессия не запускает устаревшую работу заново.
- **Тестируемая логика** — runtime-сборку можно использовать вне Unity.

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

Editor-пакет для понимания и документирования потока состояний:

- Анализирует реальный C# через Roslyn.
- Находит состояния и переходы, унаследованные от выбранных базовых типов.
- Генерирует Graphviz-код для графа с переходами и без них.
- Открывается через **Tools > StateMachine > Visualization**.
- Держит схему синхронной с реализацией.

## Состав репозитория

- `Frameworks/com.saigor33.statemachine` — runtime-машина состояний.
- `Frameworks/com.saigor33.statemachine.stategraphvisualizer` — анализатор для редактора.
- `Demo` — проект Unity, показывающий оба пакета в работе.

## Установка

Добавьте оба пакета в `Packages/manifest.json`:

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

Для `StateGraphVisualizer` также нужен `org.nuget.microsoft.codeanalysis.csharp` из реестра
Unity NuGet. Полная настройка описана в его документации.

## Документация

| Пакет | English | Русский |
| --- | --- | --- |
| StateMachine | [README](Frameworks/com.saigor33.statemachine/README.md) | [README.ru](Frameworks/com.saigor33.statemachine/README.ru.md) |
| StateGraphVisualizer | [README](Frameworks/com.saigor33.statemachine.stategraphvisualizer/README.md) | [README.ru](Frameworks/com.saigor33.statemachine.stategraphvisualizer/README.ru.md) |

## Требования

- Unity 2020.3 или новее.
- Для `StateGraphVisualizer` нужен реестр Unity NuGet для Roslyn.

## Лицензия

MIT. См. [LICENSE](LICENSE).
