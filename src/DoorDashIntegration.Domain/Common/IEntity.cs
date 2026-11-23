using System;

namespace DoorDashIntegration.Domain.Common
{
    public interface IEntity<TStateType> : IEntity
    {
        TStateType GetState();

        void LoadState(TStateType state);
    }

    public interface IEntity
    {
        Identifier Id { get; }
    }

    public abstract class Entity(Identifier id) : IEntity, IEquatable<Entity>
    {
        public Identifier Id { get; protected set; } = id;

        public bool Equals(Entity? other)
        {
            if (ReferenceEquals(null, other)) return false;
            if (ReferenceEquals(this, other)) return true;
            return Equals(Id, other.Id);
        }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (ReferenceEquals(this, obj)) return true;
            if (obj.GetType() != this.GetType()) return false;
            return Equals((Entity) obj);
        }
        
        public override int GetHashCode() => Id.GetHashCode();
    }

    public abstract class EntityState(Identifier entityId)
    {
        public Identifier EntityId { get; set; } = entityId;
    }
}
