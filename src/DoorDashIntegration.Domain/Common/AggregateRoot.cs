namespace DoorDashIntegration.Domain.Common
{
    public abstract class AggregateRoot<TStateType>(Identifier id) : Entity(id), IEntity<TStateType>
        where TStateType : EntityState
    {
        protected abstract TStateType BuildState();

        public TStateType GetState()
        {
            var state = BuildState();
            state.EntityId = Id;
            return state;
        }
        protected abstract void OnLoadState(TStateType state);
        public void LoadState(TStateType state)
        {
            OnLoadState(state);
        }
    }
}