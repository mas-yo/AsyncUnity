using AsyncUnity.Core;
using AsyncUnity.Sample.Entities;

namespace AsyncUnity.Sample.Events
{
    public record AttackHitEvent : GameEvent
    {
        public GameEntity<FieldObjectComponent> Attacker;
        public GameEntity<FieldObjectComponent> Target;

    }
}