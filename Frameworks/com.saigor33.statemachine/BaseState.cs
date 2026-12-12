using System;

namespace Frameworks.StateMachine
{
    public abstract class BaseState<TState> where TState : BaseState<TState>
    {
        enum InternalState
        {
            WaitEnter,
            Entering,
            WaitInvokeAfterTransitionFinished,
            AfterTransitionFinishedInvoking,
            WaitLeave,
            Leaving,
            Leaved
        }

        internal event Action<BaseTransition<TState>> onLeaveRequested;

        InternalState _currentInternalState;

        protected BaseState()
        {
            _currentInternalState = InternalState.WaitEnter;
        }

        internal void OnEnterInternal(bool isInitialization)
        {
            ChangeInternalState(targetState: InternalState.WaitEnter, newState: InternalState.Entering);

            OnEnter();

            ChangeInternalState(
                targetState: InternalState.Entering,
                // The initial state has no transition, so OnAfterTransitionFinished must not be invoked.
                // Operations for a restored state must be started manually by the project.
                newState: isInitialization
                    ? InternalState.WaitLeave
                    : InternalState.WaitInvokeAfterTransitionFinished
            );
        }

        internal void OnExitInternal()
        {
            ChangeInternalState(targetState: InternalState.WaitLeave, newState: InternalState.Leaving);

            OnExit();

            ChangeInternalState(targetState: InternalState.Leaving, newState: InternalState.Leaved);
        }

        protected abstract void OnEnter();
        protected abstract void OnExit();

        protected virtual void OnAfterTransitionFinished() { }

        internal void OnAfterTransitionFinishedInternal()
        {
            ChangeInternalState(
                targetState: InternalState.WaitInvokeAfterTransitionFinished,
                newState: InternalState.AfterTransitionFinishedInvoking
            );

            OnAfterTransitionFinished();

            ChangeInternalState(
                targetState: InternalState.AfterTransitionFinishedInvoking,
                newState: InternalState.WaitLeave
            );
        }

        protected void Leave(BaseTransition<TState> transition)
        {
            if (_currentInternalState != InternalState.WaitLeave)
            {
                throw new Exception(
                    $"StateMachine.State \"{GetType().FullName}\": Leave is not allowed in internal state \"{_currentInternalState}\"")
                {
                    Data =
                    {
                        { "CurrentState", _currentInternalState },
                        { "Transition", transition.GetType().FullName }
                    }
                };
            }

            onLeaveRequested.Invoke(transition);
        }

        protected void Leave<TContext>(BaseTransition<TState, TContext> transition, TContext context)
        {
            Leave(new TransitionWithContextWrapper<TState, TContext>(transition, context));
        }

        void ChangeInternalState(InternalState targetState, InternalState newState)
        {
            if (_currentInternalState != targetState)
            {
                throw new Exception($"StateMachine.State \"{GetType().FullName}\": Invalid internal state")
                {
                    Data =
                    {
                        { "CurrentState", _currentInternalState },
                        { "TargetState", targetState },
                        { "NewState", newState }
                    }
                };
            }

            _currentInternalState = newState;
        }
    }
}