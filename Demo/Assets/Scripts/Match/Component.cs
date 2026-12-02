namespace Match
{
    class Component
    {
        public Component(IGameplayProgression gameplayProgression, IMatchMaker matchMaker, Data.Config config)
        {
            var statesContext = new Logic.StatesContext(gameplayProgression, matchMaker, config);
            var stateMachine = new Logic.StateMachine(new Logic.LockedState(statesContext));

            // The initial state is entered without a transition, so OnAfterTransitionFinished is not invoked.
            // Such operations must be started manually through the project-specific offline handler.
            if (stateMachine.currentState is Logic.IOfflineHandlerState offlineHandlerState)
            {
                offlineHandlerState.HandleOffline();
            }
        }
    }
}