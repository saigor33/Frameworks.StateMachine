namespace Match.Logic
{
    abstract class BaseTransition<TContext> : saigor33.StateMachine.BaseTransition<BaseState, TContext> { }
    abstract class BaseTransition : saigor33.StateMachine.BaseTransition<BaseState> { }
}